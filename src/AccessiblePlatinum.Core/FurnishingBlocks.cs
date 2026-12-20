using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Joins the tiles of a map's furnishings into furnishings, and numbers them (plan core/st-40, D3).</summary>
internal static class FurnishingBlocks
{
    // Tiles with the same name that touch are one furnishing (plan core/st-40, D3). Numbered among those with its name by
    // their leftmost tile, then topmost; the key's id is the furnishing's place in that order over the whole map.
    public static IReadOnlyList<Furnishing> Of(Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides)> tiles)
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
