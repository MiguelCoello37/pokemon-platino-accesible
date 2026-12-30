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
    private const int FirstFloor = 0;

    private readonly IRom _rom;
    private readonly int _landDataFile;
    private readonly CanalaveGym _canalaveGym;

    public WayOfMap(IRom rom, int landDataFile, CanalaveGym canalaveGym)
    {
        _canalaveGym = canalaveGym;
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

    /// <summary>False when the map's memory, the saved game or the cartridge can't be read.</summary>
    public bool TryFind(OverworldView view, Tile from, IPointOfInterest point, LandCells cells, out FoundWay way)
    {
        way = null!;
        if (view.ReadAvatarState() is not { } avatar
            || !TryReadStanding(view, cells, avatar == AvatarState.OnBike, out var terrain, out var objects, out var blocked, out var obstacles)
            || !TryReadGround(view, avatar, terrain, objects, blocked, GoalHeight(point, objects), out var ground)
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

        IReadOnlyList<Stretch>? Search(Func<ObstacleMove, bool> removes) => WayFinder.Find(
            start,
            ends,
            (from, heading) => MoveOf(ground, blocked, obstacles, removes, from, heading),
            (from, heading) => LastStepOf(ground, terrain, point.WalkEnd is WalkEnd.On or WalkEnd.Through, from, heading));

        var stretches = Search(move => missing[move].Count == 0);
        IReadOnlyList<MessageId> lacking = Array.Empty<MessageId>();
        // Only to say what is missing: a way through what the player can't remove is never walked.
        if (stretches is null && missing.Values.Any(each => each.Count > 0))
        {
            lacking = (Search(_ => true) ?? Array.Empty<Stretch>())
                .Where(stretch => stretch.Kind is MoveKind.Cut or MoveKind.Break)
                .SelectMany(stretch => missing[ObstacleMove.Of(stretch.Kind)])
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
    /// The tiles that can be walked to from the player's, their own included, through the gym's bags and tyres but
    /// not through anyone standing, a door or an access. False when the map's memory or the cartridge can't be read.
    /// </summary>
    public bool TryReadFloor(OverworldView view, out IReadOnlyCollection<Tile> floor)
    {
        var walked = new HashSet<Tile> { view.Player };
        floor = walked;
        if (view.ReadAvatarState() is not { } avatar
            || Terrain.Of(view, _rom, _landDataFile, new LandCells(), avatar == AvatarState.OnBike) is not { } terrain
            || view.ReadMapObjects() is not { } objects
            || TilesShutBy(view, Standing(objects).Where(each => !VeilstoneGym.Stands(each))) is not { } shut
            || !TryReadGround(view, avatar, terrain, objects, shut, FirstFloor, out var ground))
        {
            return false;
        }

        var start = ground.Start(view.Player, PlayerOnBridge(objects), PlayerHeight(objects));
        walked.UnionWith(FloorWalk.From(ground, start, shut).Select(each => each.Tile));

        return !ground.Unreadable;
    }

    /// <summary>
    /// The Pastoria Gym's floor, for the search of its buttons. False when the map's memory or the cartridge can't be read.
    /// </summary>
    public bool TryReadPool(OverworldView view, out PoolFloor? pool)
    {
        pool = null;
        if (!TryReadStanding(view, new LandCells(), onBike: false, out var terrain, out var objects, out var shut, out var obstacles))
        {
            return false;
        }

        shut.UnionWith(obstacles.Keys);

        pool = new PoolFloor(level => PoolGround(terrain, level), PastoriaGym.ButtonsOf(view), PastoriaGym.Leader,
            shut, view.Player, PlayerOnBridge(objects), PlayerHeight(objects));
        return true;
    }

    private static IGround PoolGround(Terrain terrain, WaterLevel level) => new PastoriaGround(terrain, level);

    // What a way walks on and among: the terrain, the map objects, the tiles they shut and, apart from those, the obstacles
    // a move removes, by their tile.
    private bool TryReadStanding(OverworldView view, LandCells cells, bool onBike, out Terrain terrain,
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

    // The one place that picks a map's ground. The Canalave Gym's has its own walls, and nobody surfs indoors. A room of
    // Iron Island's cave with a lift minds the heights. That of a player who surfs, or can, goes over the water. In the
    // Pastoria Gym it minds the water's level, and shuts the buttons that would move it; false when what the ground needs
    // can't be read.
    private bool TryReadGround(OverworldView view, AvatarState avatar, Terrain terrain, IReadOnlyList<MapObjectRecord> objects,
        HashSet<Tile> shut, int goalHeight, out IGround ground)
    {
        ground = terrain;
        if (view.Map == CanalaveGym.Map)
        {
            if (!_canalaveGym.TryRead(view, out var floors))
            {
                return false;
            }

            ground = new CanalaveGround(terrain, floors, Standing(objects).Select(FloorTile.Of), goalHeight);
            return true;
        }

        // The rooms have no water.
        if (RoomLifts.Of(view.Map) is { } room)
        {
            if (!RoomLifts.TryReadBits(view, room, out var bits))
            {
                return false;
            }

            ground = new RoomLiftGround(terrain, room, bits);
            return true;
        }

        var surfing = avatar == AvatarState.Surfing;
        if (surfing || view.Map != PastoriaGym.Map)
        {
            if (SurfRule.Read(view.SavedGame) is not { } canSurf)
            {
                return false;
            }

            if (surfing || canSurf)
            {
                ground = new WaterGround(terrain, view.Map, canSurf);
            }

            return true;
        }

        if (!PastoriaGym.TryReadWater(view, out var water) || water is not { } level)
        {
            return false;
        }

        ground = PoolGround(terrain, level);
        shut.UnionWith(PastoriaGym.ButtonsThatMove(level));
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
        var from = new Spot(walker.Tile, walker.OnBridge, walker.Height, walker.OnWater, walker.Lifts);
        if (cleared is null && obstacles.TryGetValue(tile, out var obstacle))
        {
            // The game asks for the obstacle at the walker's height, so not from the water (plan core/st-45, D3).
            return removes(obstacle) && !from.OnWater && ground.Step(from, heading) is { OnWater: false }
                ? new Move(new Spot(from.Tile, from.OnBridge, from.Height, from.OnWater, from.Lifts, tile), obstacle.Kind)
                : null;
        }

        if (ground.Step(from, heading) is { } step)
        {
            var kind = from.OnWater == step.OnWater ? MoveKind.Step : step.OnWater ? MoveKind.Surf : MoveKind.Ashore;
            var onto = new FloorTile(from.Tile.Step(heading), from.Height);
            return new Move(step, kind, step.Lifts == from.Lifts ? null : onto.RideTo(new FloorTile(step.Tile, step.Height)));
        }

        return ground.Jump(from, heading) is { } landing && !blocked.Contains(landing.Tile) && !obstacles.ContainsKey(landing.Tile)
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

    // What stands on the map, and every door and access: a way goes through none but the one it goes to (D2, D5). In the
    // Canalave Gym who stands is in the way on their floor alone, which the gym's ground minds.
    // An obstacle that shares its tile with anything else that shuts it stays shut.
    private static HashSet<Tile>? Blocked(OverworldView view, IReadOnlyList<MapObjectRecord> objects, Dictionary<Tile, ObstacleMove> obstacles)
    {
        var standing = view.Map == CanalaveGym.Map ? Array.Empty<MapObjectRecord>() : Standing(objects).ToArray();
        if (TilesShutBy(view, standing.Where(each => ObstacleMove.Of(each) is null)) is not { } shut)
        {
            return null;
        }

        foreach (var each in standing)
        {
            if (ObstacleMove.Of(each) is { } obstacle && !shut.Contains(each.Tile))
            {
                obstacles[each.Tile] = obstacle;
            }
        }

        return shut;
    }

    // A person's own; the Canalave Gym's exit and statues are on its first floor.
    private static int GoalHeight(IPointOfInterest point, IReadOnlyList<MapObjectRecord> objects) =>
        point.Key.Kind == PointKind.Person
            ? objects.Where(each => each.InUse && each.LocalId == point.Key.Id).Select(each => each.Height).DefaultIfEmpty(FirstFloor).First()
            : FirstFloor;

    private static bool PlayerOnBridge(IReadOnlyList<MapObjectRecord> objects) =>
        objects.Any(each => each.InUse && each.LocalId == MapObjects.PlayerLocalId && each.OnBridge);

    private static int PlayerHeight(IReadOnlyList<MapObjectRecord> objects) => MapObjects.Player(objects)?.Height ?? 0;

    private static IEnumerable<MapObjectRecord> Standing(IReadOnlyList<MapObjectRecord> objects) => objects
        .Where(each => each.InUse && each.Solid && (!each.Hidden || VeilstoneGym.Stands(each)) && each.LocalId != MapObjects.PlayerLocalId);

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
