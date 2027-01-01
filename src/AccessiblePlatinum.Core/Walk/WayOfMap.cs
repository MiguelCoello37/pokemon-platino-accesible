using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The way from the player to a point of interest of the view's map: where it can end, and what, on
/// top of the terrain, it can't step on.
/// </summary>
internal sealed class WayOfMap
{
    private readonly IRom _rom;
    private readonly int _landDataFile;
    private readonly MapsWithRules _maps;

    public WayOfMap(IRom rom, int landDataFile, MapsWithRules maps)
    {
        _maps = maps;
        _rom = rom;
        _landDataFile = landDataFile;
    }

    /// <summary>The way from where the player is; see the other overload.</summary>
    public bool TryFind(OverworldView view, IPointOfInterest point, out FoundWay way) =>
        TryFind(view, view.Player, point, new LandCells(), out way);

    /// <summary>The direction the warp on a tile is pushed out of; false when the terrain can't be read.</summary>
    public bool TryReadWarpPush(OverworldView view, Tile tile, LandCells cells, out Heading? push)
    {
        var terrain = Terrain.Of(view, _rom, _landDataFile, cells);
        push = terrain?.WarpPush(tile);
        return terrain is { Unreadable: false };
    }

    /// <summary>
    /// Whether the character is sliding over ice, from the first frame of the push; never on a map without it. False when the
    /// memory or the cartridge can't be read.
    /// </summary>
    public bool TryReadSliding(OverworldView view, LandCells cells, out bool sliding)
    {
        sliding = false;
        if (_maps.Of<IMapWithIce>(view.Map) is null)
        {
            return true;
        }

        if (view.ReadMotion() is not { } motion || view.ReadPlayerObject() is not { } player
            || Terrain.Of(view, _rom, _landDataFile, cells) is not { } terrain)
        {
            return false;
        }

        // The game forces nothing until the second tile, and the first frame is told only by the location, still behind.
        sliding = motion.Moving
            && (motion.Forced || (terrain.IsIce(player.Tile) && (motion.UnderWay || view.Player != player.Tile)));
        return !terrain.Unreadable;
    }

    /// <summary>False when the map's memory, the saved game or the cartridge can't be read.</summary>
    public bool TryFind(OverworldView view, Tile from, IPointOfInterest point, LandCells cells, out FoundWay way)
    {
        way = null!;
        if (view.ReadAvatarState() is not { } avatar
            || !TryReadWalkable(view, cells, avatar == AvatarState.OnBike, out var terrain, out var objects, out var blocked, out var obstacles)
            || !TryReadGround(new WayAsked(view, terrain, avatar == AvatarState.Surfing, objects, point.Key), out var ground)
            || ReadMissing(view.SavedGame, obstacles.Values) is not { } missing)
        {
            return false;
        }

        var start = ground.Start(from, PlayerOnBridge(objects), PlayerHeight(objects));
        var facing = MapObjects.Player(objects)?.Facing ?? 0;
        var ends = Ends(point, terrain);
        if (ends.ContainsKey(start.Tile) && ground.AtGoalsLevel(start))
        {
            way = new FoundWay(Array.Empty<Stretch>(), facing, Array.Empty<MessageId>());
            return !ground.Unreadable;
        }

        MoveKind? LastStep(Spot before, Heading heading) =>
            LastStepOf(ground, terrain, point.WalkEnd is WalkEnd.On or WalkEnd.Through, before, heading);

        IReadOnlyList<Stretch>? Search(Func<ObstacleMove, bool> removes) => _maps.Of<IMapWithIce>(view.Map) is { } ice
            ? SlideFinder.Find(
                new IceFloor(terrain, start.Tile, blocked.Concat(obstacles.Keys), Standing(view, objects).Where(ice.Breaks).Select(each => each.Tile)),
                ends,
                LastStep)
            : WayFinder.Find(start, ends, (before, heading) => MoveOf(ground, blocked, obstacles, removes, before, heading), LastStep);

        var stretches = Search(move => missing[move].Count == 0);
        IReadOnlyList<MessageId> lacking = Array.Empty<MessageId>();
        // Only to say what is missing: a way through what the player can't remove is never walked.
        if (stretches is null && missing.Values.Any(each => each.Count > 0))
        {
            lacking = (Search(_ => true) ?? Array.Empty<Stretch>())
                .SelectMany(stretch => ObstacleMove.Of(stretch.Kind) is { } move ? missing[move] : Array.Empty<MessageId>())
                .Distinct()
                .ToList();
        }

        way = new FoundWay(stretches, facing, lacking);
        return !ground.Unreadable;
    }

    // What the player lacks for each kind of obstacle on the map; null when the saved game can't be read.
    private static IReadOnlyDictionary<ObstacleMove, IReadOnlyList<MessageId>>? ReadMissing(SavedGame save, IEnumerable<ObstacleMove> moves)
    {
        var missing = new Dictionary<ObstacleMove, IReadOnlyList<MessageId>>();
        foreach (var move in moves.Distinct())
        {
            if (move.ReadMissing(save) is not { } lacking)
            {
                return null;
            }

            missing[move] = lacking;
        }

        return missing;
    }

    /// <summary>
    /// The tiles that can be walked to from the player's, their own included, through the map objects `walkedThrough`
    /// takes but no other in the way, nor a door or an access. False when the map's memory or the cartridge can't be read.
    /// </summary>
    public bool TryReadFloor(OverworldView view, Func<MapObjectRecord, bool> walkedThrough, out IReadOnlyCollection<Tile> floor)
    {
        var walked = new HashSet<Tile> { view.Player };
        floor = walked;
        if (view.ReadAvatarState() is not { } avatar
            || Terrain.Of(view, _rom, _landDataFile, new LandCells(), avatar == AvatarState.OnBike) is not { } terrain
            || view.ReadMapObjects() is not { } objects
            || TilesShutBy(view, Standing(view, objects).Where(each => !walkedThrough(each))) is not { } shut
            || !TryReadGround(new WayAsked(view, terrain, avatar == AvatarState.Surfing, objects, Goal: null), out var ground))
        {
            return false;
        }

        var start = ground.Start(view.Player, PlayerOnBridge(objects), PlayerHeight(objects));
        walked.UnionWith(FloorWalk.From(ground, start, shut).Select(each => each.Tile));

        return !ground.Unreadable;
    }

    /// <summary>The map as everyone stands now, walked on foot. False when its memory or the cartridge can't be read.</summary>
    public bool TryReadStanding(OverworldView view, out StandingMap standing)
    {
        standing = null!;
        if (!TryReadWalkable(view, new LandCells(), onBike: false, out var terrain, out var objects, out var shut, out var obstacles))
        {
            return false;
        }

        shut.UnionWith(obstacles.Keys);
        standing = new StandingMap(terrain, shut, PlayerHeight(objects), PlayerOnBridge(objects));
        return true;
    }

    // What a way walks on and among: the terrain, the map objects, the tiles they shut and, apart from those, the obstacles
    // a move removes, by their tile.
    private bool TryReadWalkable(OverworldView view, LandCells cells, bool onBike, out Terrain terrain,
        out IReadOnlyList<MapObjectRecord> objects, out HashSet<Tile> blocked, out Dictionary<Tile, ObstacleMove> obstacles)
    {
        var read = Terrain.Of(view, _rom, _landDataFile, cells, onBike);
        var found = view.ReadMapObjects();
        obstacles = new Dictionary<Tile, ObstacleMove>();
        var shut = found is null ? null : Blocked(view, found, obstacles);
        terrain = read!;
        objects = found!;
        blocked = shut!;
        return read is not null && shut is not null;
    }

    // The map's own ground, where it has one for this way. On any other, that of a player who surfs, or can, goes over the
    // water. False when what the ground needs can't be read.
    private bool TryReadGround(WayAsked asked, out IGround ground)
    {
        ground = asked.Terrain;
        if (_maps.Of<IMapWithGround>(asked.View.Map) is { } map)
        {
            if (!map.TryReadGround(asked, out var own))
            {
                return false;
            }

            if (own is not null)
            {
                ground = own;
                return true;
            }
        }

        if (SurfRule.Read(asked.View.SavedGame) is not { } canSurf)
        {
            return false;
        }

        if (asked.Surfing || canSurf)
        {
            ground = new WaterGround(asked.Terrain, asked.View.Map, canSurf);
        }

        return true;
    }

    // The ground's step, or where that is none, its jump: onto a tile nobody stands on, as a step must (plan core/st-44, D2).
    // An obstacle the ground would let the walker step onto is first removed, a move that stays on the spot; the only move
    // after it is the step onto its tile (plan core/st-45, section 2).
    private static Move? MoveOf(IGround ground, HashSet<Tile> blocked, IReadOnlyDictionary<Tile, ObstacleMove> obstacles,
        Func<ObstacleMove, bool> removes, Spot walker, Heading heading)
    {
        var tile = walker.Tile.Step(heading);
        var cleared = walker.Cleared;
        if (blocked.Contains(tile) || (cleared is not null && cleared != tile))
        {
            return null;
        }

        // No ground is to carry over what the walker removed.
        var bare = walker with { Cleared = null };
        if (cleared is null && obstacles.TryGetValue(tile, out var obstacle))
        {
            // The game asks for the obstacle at the walker's height, so not from the water (plan core/st-45, D3).
            return removes(obstacle) && !bare.OnWater && ground.Step(bare, heading) is { OnWater: false }
                ? new Move(bare with { Cleared = tile }, obstacle.Kind)
                : null;
        }

        if (ground.Step(bare, heading) is { } step)
        {
            var kind = bare.OnWater == step.OnWater ? MoveKind.Step : step.OnWater ? MoveKind.Surf : MoveKind.Ashore;
            var onto = new FloorTile(tile, bare.Height);
            return new Move(step, kind, step.Lifts == bare.Lifts ? null : onto.RideTo(new FloorTile(step.Tile, step.Height)));
        }

        return ground.Jump(bare, heading) is { } landing && !blocked.Contains(landing.Tile) && !obstacles.ContainsKey(landing.Tile)
            ? new Move(landing, MoveKind.Jump)
            : null;
    }

    // The step onto the end. Between land and water it goes ashore or starts surfing, unless the point is faced: that is
    // only a press.
    private static MoveKind? LastStepOf(IGround ground, Terrain terrain, bool stepsOnto, Spot from, Heading heading)
    {
        if (!ground.CanEnd(from, heading))
        {
            return null;
        }

        if (!stepsOnto)
        {
            return MoveKind.Step;
        }

        if (terrain.StopsBike(from, heading))
        {
            return null;
        }

        var onWater = terrain.IsWater(from.Tile.Step(heading));
        if (from.OnWater)
        {
            return onWater ? MoveKind.Step : MoveKind.Ashore;
        }

        return onWater && ground is WaterGround water && water.CanStartSurfing(from, heading) ? MoveKind.Surf : MoveKind.Step;
    }

    // The point's tiles, entered from any side; across a counter, also the counter next to it, entered towards it (D7).
    private static IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> Ends(IPointOfInterest point, Terrain terrain)
    {
        var ends = new Dictionary<Tile, IReadOnlyCollection<Heading>>();
        foreach (var tile in point.Tiles)
        {
            ends[tile] = point.LastSteps(tile);
            if (!point.ReachedAcrossCounter)
            {
                continue;
            }

            foreach (var heading in Headings.All)
            {
                var counter = tile.Step(heading.Opposite());
                if (terrain.IsCounter(counter))
                {
                    ends[counter] = new[] { heading };
                }
            }
        }

        return ends;
    }

    // What stands on the map, and every door and access: a way goes through none but the one it goes to (D2, D5).
    // An obstacle that shares its tile with anything else that shuts it stays shut.
    private HashSet<Tile>? Blocked(OverworldView view, IReadOnlyList<MapObjectRecord> objects, Dictionary<Tile, ObstacleMove> obstacles)
    {
        var standing = Standing(view, objects).ToArray();
        if (TilesShutBy(view, standing.Where(each => ObstacleMove.Of(each.Script) is null)) is not { } shut)
        {
            return null;
        }

        foreach (var each in standing)
        {
            if (ObstacleMove.Of(each.Script) is { } obstacle && !shut.Contains(each.Tile))
            {
                obstacles[each.Tile] = obstacle;
            }
        }

        return shut;
    }

    private static bool PlayerOnBridge(IReadOnlyList<MapObjectRecord> objects) =>
        objects.Any(each => each.InUse && each.LocalId == MapObjects.PlayerLocalId && each.OnBridge);

    private static int PlayerHeight(IReadOnlyList<MapObjectRecord> objects) => MapObjects.Player(objects)?.Height ?? 0;

    private IEnumerable<MapObjectRecord> Standing(OverworldView view, IReadOnlyList<MapObjectRecord> objects) =>
        _maps.Of<IMapWithStanding>(view.Map)?.InTheWay(objects) ?? MapObjects.Standing(objects);

    private static HashSet<Tile>? TilesShutBy(OverworldView view, IEnumerable<MapObjectRecord> standing)
    {
        if (view.ReadDoors() is not { } doors)
        {
            return null;
        }

        return new HashSet<Tile>(standing
            .Select(each => each.Tile)
            .Concat(doors.Select(door => door.Tile))
            .Concat(Connections.Of(view.Map).SelectMany(access => access.Tiles)));
    }
}
