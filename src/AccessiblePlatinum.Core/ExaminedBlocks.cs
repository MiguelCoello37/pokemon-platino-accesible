using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Joins the tiles of a map's things into things, and numbers them (plan core/st-40, D3; core/st-82, D5).</summary>
internal static class ExaminedBlocks
{
    // The tiles of one row of `ExaminedEvents` are one thing; those of no row with the same name that touch are one
    // furnishing. Numbered among those with its name by their leftmost tile, then topmost; the key's id is the thing's
    // place in that order over the whole map.
    public static IReadOnlyList<ExaminedThing> Of(Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides, int? Row)> tiles)
    {
        var blocks = new List<(MessageId Name, List<Tile> Tiles)>();
        var taken = new HashSet<Tile>();
        var ordered = tiles.Keys.OrderBy(tile => tile.X).ThenBy(tile => tile.Z).ToList();
        foreach (var start in ordered)
        {
            if (!taken.Add(start))
            {
                continue;
            }

            var (name, _, row) = tiles[start];
            var block = new List<Tile> { start };
            if (row is not null)
            {
                block.AddRange(ordered.Where(tile => tiles[tile].Row == row && tiles[tile].Name == name && taken.Add(tile)));
            }

            for (var next = 0; row is null && next < block.Count; next++)
            {
                foreach (var heading in Headings.All)
                {
                    var neighbour = block[next].Step(heading);
                    if (tiles.TryGetValue(neighbour, out var other) && other.Name == name && other.Row is null && taken.Add(neighbour))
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
                return new ExaminedThing(new PointKey(PointKind.Examined, id), block.Name, number, sides);
            })
            .ToList();
    }
}
