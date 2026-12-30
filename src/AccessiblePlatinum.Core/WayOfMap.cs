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
    public bool TryFind(OverworldView view, IPointOfInterest point, out IReadOnlyList<Stretch>? way) =>
        TryFind(view, view.Player, point, new LandCells(), out way);

    /// <summary>The direction the warp on a tile is pushed out of; false when the terrain can't be read.</summary>
    public bool TryReadWarpPush(OverworldView view, Tile tile, LandCells cells, out Heading? push)
    {
        var terrain = Terrain.Of(view, _rom, _landDataFile, cells);
        push = terrain?.WarpPush(tile);
        return terrain is { Unreadable: false };
    }

    /// <summary>
    /// False when the map's memory or the cartridge can't be read. Otherwise `way` is the stretches to say,
    /// empty where the player already is at its end, and null with no walking way.
    /// </summary>
    public bool TryFind(OverworldView view, Tile from, IPointOfInterest point, LandCells cells, out IReadOnlyList<Stretch>? way)
    {
        way = null;
        if (view.ReadAvatarState() is not { } avatar
            || !TryReadStanding(view, cells, avatar == AvatarState.OnBike, out var terrain, out var objects, out var blocked)
            || !TryReadGround(view, avatar, terrain, objects, blocked, GoalHeight(point, objects), out var ground))
        {
            return false;
        }

        var start = ground.Start(from, PlayerOnBridge(objects), PlayerHeight(objects));
        var ends = Ends(point, terrain);
        if (ends.ContainsKey(start.Tile) && ground.AtGoalsLevel(start))
        {
            way = Array.Empty<Stretch>();
            return !ground.Unreadable;
        }

        way = WayFinder.Find(
            start,
            ends,
            (from, heading) => MoveOf(ground, blocked, from, heading),
            (from, heading) => LastStepOf(ground, terrain, point.WalkEnd is WalkEnd.On or WalkEnd.Through, from, heading));
        return !ground.Unreadable;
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
        if (!TryReadStanding(view, new LandCells(), onBike: false, out var terrain, out var objects, out var shut))
        {
            return false;
        }

        pool = new PoolFloor(level => PoolGround(terrain, level), PastoriaGym.ButtonsOf(view), PastoriaGym.Leader,
            shut, view.Player, PlayerOnBridge(objects), PlayerHeight(objects));
        return true;
    }

    private static IGround PoolGround(Terrain terrain, WaterLevel level) => new PastoriaGround(terrain, level);

    // What a way walks on and among: the terrain, the map objects and the tiles they shut.
    private bool TryReadStanding(OverworldView view, LandCells cells, bool onBike, out Terrain terrain,
        out IReadOnlyList<MapObjectRecord> objects, out HashSet<Tile> blocked)
    {
        var read = Terrain.Of(view, _rom, _landDataFile, cells, onBike);
        var found = view.ReadMapObjects();
        var shut = found is null ? null : Blocked(view, found);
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
    private static Move? MoveOf(IGround ground, HashSet<Tile> blocked, Spot from, Heading heading)
    {
        if (blocked.Contains(from.Tile.Step(heading)))
        {
            return null;
        }

        if (ground.Step(from, heading) is { } step)
        {
            var kind = from.OnWater == step.OnWater ? MoveKind.Step : step.OnWater ? MoveKind.Surf : MoveKind.Ashore;
            var onto = new FloorTile(from.Tile.Step(heading), from.Height);
            return new Move(step, kind, step.Lifts == from.Lifts ? null : onto.RideTo(new FloorTile(step.Tile, step.Height)));
        }

        return ground.Jump(from, heading) is { } landing && !blocked.Contains(landing.Tile) ? new Move(landing, MoveKind.Jump) : null;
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
    private static HashSet<Tile>? Blocked(OverworldView view, IReadOnlyList<MapObjectRecord> objects) =>
        TilesShutBy(view, view.Map == CanalaveGym.Map ? Array.Empty<MapObjectRecord>() : Standing(objects));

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
