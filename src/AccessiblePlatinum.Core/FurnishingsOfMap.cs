using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The furnishings of the view's map, from the map's bg events in RAM and the behaviours of the map's tiles in the ROM's
/// land data (plan core/st-40, section 2). They never move or go, so the list is read once per map and kept until
/// `Forget`, which makes their numbers fixed and spares a scan of the ROM on every press and every step of a walk.
/// </summary>
internal sealed class FurnishingsOfMap
{
    private readonly IRom _rom;
    private readonly int _landDataFile;
    private uint _map;
    private IReadOnlyList<Furnishing>? _furnishings;

    public FurnishingsOfMap(IRom rom, int landDataFile)
    {
        _rom = rom;
        _landDataFile = landDataFile;
    }

    /// <summary>The map is another one: the next read looks again.</summary>
    public void Forget() => _furnishings = null;

    /// <summary>Null when the bg events, the matrix or the land can't be read.</summary>
    public IReadOnlyList<Furnishing>? Read(OverworldView view)
    {
        if (_furnishings is not null && _map == view.Map)
        {
            return _furnishings;
        }

        if (view.ReadBgEvents() is not { } events
            || Terrain.Of(view, _rom, _landDataFile, new LandCells()) is not { } terrain
            || terrain.TilesOf(view.Map, FurnishingKinds.Behaviours) is not { } found)
        {
            return null;
        }

        _map = view.Map;
        _furnishings = Join(SidesOf(view.Map, events, found));
        return _furnishings;
    }

    // Each tile of a furnishing, with what it is and the sides it is examined from. A is tried on the bg event of the
    // tile first, then on its behaviour: a bg event that is no furnishing takes its sides away, a furnishing's adds its
    // own; hidden items are left out (they aren't seen, and counting them would tell which trash can hides one).
    private static Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides)> SidesOf(
        uint map, IReadOnlyList<BgEvent> events, IReadOnlyList<(Tile Tile, int Behaviour)> found)
    {
        var tiles = new Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides)>();
        foreach (var (tile, behaviour) in found)
        {
            var kind = FurnishingKinds.Of(behaviour)!.Value;
            tiles[tile] = (kind.Name, new HashSet<Heading>(kind.Sides));
        }

        var shown = events.Where(each => each.Type != BgEvent.HiddenItem).ToList();
        foreach (var each in shown.Where(each => FurnishingEvents.NameOf(map, each.Index) is null))
        {
            if (tiles.TryGetValue(each.Tile, out var there))
            {
                there.Sides.ExceptWith(each.Sides);
            }
        }

        foreach (var each in shown)
        {
            if (FurnishingEvents.NameOf(map, each.Index) is { } name)
            {
                tiles[each.Tile] = tiles.TryGetValue(each.Tile, out var there) && there.Name == name
                    ? (name, new HashSet<Heading>(there.Sides.Concat(each.Sides)))
                    : (name, new HashSet<Heading>(each.Sides));
            }
        }

        return tiles.Where(each => each.Value.Sides.Count > 0).ToDictionary(each => each.Key, each => each.Value);
    }

    // Tiles with the same name that touch are one furnishing (plan core/st-40, D3). Numbered among those with its name by
    // their leftmost tile, then topmost; the key's id is the furnishing's place in that order over the whole map.
    private static IReadOnlyList<Furnishing> Join(Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides)> tiles)
    {
        var blocks = new List<(MessageId Name, List<Tile> Tiles)>();
        var taken = new HashSet<Tile>();
        foreach (var start in tiles.Keys.OrderBy(tile => tile.X).ThenBy(tile => tile.Z))
        {
            if (!taken.Add(start))
            {
                continue;
            }

            var name = tiles[start].Name;
            var block = new List<Tile> { start };
            for (var next = 0; next < block.Count; next++)
            {
                foreach (var heading in Headings.All)
                {
                    var neighbour = block[next].Step(heading);
                    if (tiles.TryGetValue(neighbour, out var other) && other.Name == name && taken.Add(neighbour))
                    {
                        block.Add(neighbour);
                    }
                }
            }

            blocks.Add((name, block));
        }

        // The starts came in leftmost-then-topmost order, so each block's first tile is its leftmost-topmost.
        var count = blocks.GroupBy(block => block.Name).ToDictionary(group => group.Key, group => group.Count());
        var seen = new Dictionary<MessageId, int>();
        return blocks
            .Select((block, id) =>
            {
                seen[block.Name] = (seen.TryGetValue(block.Name, out var before) ? before : 0) + 1;
                int? number = count[block.Name] > 1 ? seen[block.Name] : null;
                var sides = block.Tiles.ToDictionary(tile => tile, tile => (IReadOnlyCollection<Heading>)tiles[tile].Sides.ToList());
                return new Furnishing(new PointKey(PointKind.Furnishing, id), block.Name, number, sides);
            })
            .ToList();
    }
}
