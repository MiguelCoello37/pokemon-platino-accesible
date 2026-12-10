using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Steps in a row in the same direction.</summary>
internal readonly record struct Stretch(Heading Heading, int Steps);

/// <summary>
/// The shortest walking way from a tile to the nearest of some ends (glossary: way). Among the ways
/// with the fewest steps, the one with the fewest stretches; among those, the first move by move in
/// the order of <see cref="Heading"/> (ST-43, criterion 3).
/// </summary>
internal static class WayFinder
{
    /// <summary>
    /// `ends` gives, by tile, the headings in which the last step may enter it. The last step is taken
    /// whatever the tile's terrain or what stands on it; every other step has to pass `canStep`, asked with
    /// the tile left and the heading. Null when no end can be walked to; empty when `start` is an end.
    /// </summary>
    public static IReadOnlyList<Stretch>? Find(Tile start, IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> ends, Func<Tile, Heading, bool> canStep)
    {
        if (ends.ContainsKey(start))
        {
            return Array.Empty<Stretch>();
        }

        // The ways of one length, in the order that breaks their ties; each longer layer keeps that order.
        var layer = new List<Walk> { new(start, null, 0, null) };
        var reached = new HashSet<Tile> { start };
        while (layer.Count > 0)
        {
            var longer = new List<Walk>();
            var index = new Dictionary<(Tile, Heading), int>();
            Walk? best = null;
            foreach (var walk in layer)
            {
                foreach (var heading in Headings.All)
                {
                    var tile = walk.Tile.Step(heading);
                    var turns = walk.Heading == heading ? walk.Stretches : walk.Stretches + 1;
                    if (ends.TryGetValue(tile, out var entries) && entries.Contains(heading))
                    {
                        if (best is null || turns < best.Stretches)
                        {
                            best = new Walk(tile, heading, turns, walk);
                        }
                    }
                    else if (!reached.Contains(tile) && canStep(walk.Tile, heading))
                    {
                        // Arriving the same way, only the one with fewer stretches can end up shorter to say.
                        var next = new Walk(tile, heading, turns, walk);
                        if (!index.TryGetValue((tile, heading), out var at))
                        {
                            index[(tile, heading)] = longer.Count;
                            longer.Add(next);
                        }
                        else if (turns < longer[at].Stretches)
                        {
                            longer[at] = next;
                        }
                    }
                }
            }

            if (best is not null)
            {
                return StretchesOf(best);
            }

            // A way replaced in its place takes the order of the one that now holds it.
            layer = longer.OrderBy(walk => walk.Before!.Order).ThenBy(walk => walk.Heading).ToList();
            for (var order = 0; order < layer.Count; order++)
            {
                layer[order].Order = order;
                reached.Add(layer[order].Tile);
            }
        }

        return null;
    }

    private static IReadOnlyList<Stretch> StretchesOf(Walk end)
    {
        var stretches = new List<Stretch>();
        for (var walk = end; walk.Heading is { } heading; walk = walk.Before!)
        {
            if (stretches.Count > 0 && stretches[0].Heading == heading)
            {
                stretches[0] = new Stretch(heading, stretches[0].Steps + 1);
            }
            else
            {
                stretches.Insert(0, new Stretch(heading, 1));
            }
        }

        return stretches;
    }

    private sealed class Walk
    {
        public Walk(Tile tile, Heading? heading, int stretches, Walk? before)
        {
            Tile = tile;
            Heading = heading;
            Stretches = stretches;
            Before = before;
        }

        public Tile Tile { get; }

        public Heading? Heading { get; }

        public int Stretches { get; }

        public Walk? Before { get; }

        public int Order { get; set; }
    }
}
