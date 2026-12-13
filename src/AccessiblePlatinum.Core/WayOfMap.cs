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

    public WayOfMap(IRom rom, int landDataFile)
    {
        _rom = rom;
        _landDataFile = landDataFile;
    }

    /// <summary>The way from where the player is; see the other overload.</summary>
    public bool TryFind(OverworldView view, IPointOfInterest point, out IReadOnlyList<Stretch>? way) =>
        TryFind(view, view.Player, point, new Dictionary<int, ushort[]?>(), out way);

    /// <summary>The direction the warp on a tile is pushed out of; false when the terrain can't be read.</summary>
    public bool TryReadWarpPush(OverworldView view, Tile tile, Dictionary<int, ushort[]?> cells, out Heading? push)
    {
        var terrain = Terrain.Of(view, _rom, _landDataFile, cells);
        push = terrain?.WarpPush(tile);
        return terrain is { Unreadable: false };
    }

    /// <summary>
    /// False when the map's memory or the cartridge can't be read. Otherwise `way` is the stretches to say,
    /// empty where the player already is at its end, and null with no walking way.
    /// </summary>
    public bool TryFind(OverworldView view, Tile from, IPointOfInterest point, Dictionary<int, ushort[]?> cells, out IReadOnlyList<Stretch>? way)
    {
        way = null;
        if (Terrain.Of(view, _rom, _landDataFile, cells) is not { } terrain
            || view.ReadMapObjects() is not { } objects
            || Blocked(view, objects) is not { } blocked)
        {
            return false;
        }

        var onBridge = objects.Any(each => each.InUse && each.LocalId == MapObjects.PlayerLocalId && each.OnBridge);
        way = WayFinder.Find(
            new Spot(from, onBridge),
            Ends(point, terrain),
            (from, heading) => blocked.Contains(from.Tile.Step(heading)) ? null : terrain.Step(from, heading),
            (from, heading) => terrain.KeepsLevel(from, from.Tile.Step(heading)));
        return !terrain.Unreadable;
    }

    // The point's tiles, entered from any side; across a counter, also the counter next to it, entered towards it (D7).
    private static IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> Ends(IPointOfInterest point, Terrain terrain)
    {
        var ends = new Dictionary<Tile, IReadOnlyCollection<Heading>>();
        foreach (var tile in point.Tiles)
        {
            ends[tile] = Headings.All;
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
    private static HashSet<Tile>? Blocked(OverworldView view, IReadOnlyList<MapObjectRecord> objects)
    {
        if (view.ReadDoors() is not { } doors)
        {
            return null;
        }

        var standing = objects
            .Where(each => each.InUse && !each.Hidden && each.LocalId != MapObjects.PlayerLocalId)
            .Select(each => each.Tile);
        return new HashSet<Tile>(standing
            .Concat(doors.Select(door => door.Tile))
            .Concat(Connections.Of(view.Map).SelectMany(access => access.Tiles)));
    }
}
