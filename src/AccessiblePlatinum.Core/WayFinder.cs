using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Steps in a row in the same direction; a jump down a ledge is one step of a stretch of its own (ST-44).</summary>
internal readonly record struct Stretch(Heading Heading, int Steps, bool Jump = false);

/// <summary>One move of a way: where it lands, and whether it jumps a ledge.</summary>
internal readonly record struct Move(Spot To, bool Jump);

/// <summary>
/// The shortest walking way from a tile to the nearest of some ends (glossary: way). Among the ways
/// with the fewest steps, the one with the fewest stretches; among those, the first move by move in
/// the order of <see cref="Heading"/> (ST-43, criterion 3).
/// </summary>
internal static class WayFinder
{
    /// <summary>
    /// `ends` gives, by tile, the headings in which the last step may enter it. The last step is taken
    /// whatever the tile's terrain or what stands on it, if `canEnd` lets it leave the spot before; every other
    /// step is the one `step` takes from a spot in a heading, or none. Null when no end can be walked to; empty when `start` is an end.
    /// </summary>
    public static IReadOnlyList<Stretch>? Find(
        Spot start,
        IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> ends,
        Func<Spot, Heading, Move?> step,
        Func<Spot, Heading, bool> canEnd)
    {
        if (ends.ContainsKey(start.Tile))
        {
            return Array.Empty<Stretch>();
        }

        // The ways of one length, in the order that breaks their ties; each longer layer keeps that order.
        var layer = new List<Walk> { new(start, null, false, 0, null) };
        var reached = new HashSet<Spot> { start };
        while (layer.Count > 0)
        {
            var longer = new List<Walk>();
            var index = new Dictionary<(Spot, Heading, bool), int>();
            Walk? best = null;
            foreach (var walk in layer)
            {
                foreach (var heading in Headings.All)
                {
                    var tile = walk.Spot.Tile.Step(heading);
                    if (ends.TryGetValue(tile, out var entries) && entries.Contains(heading) && canEnd(walk.Spot, heading))
                    {
                        var turns = TurnsOf(walk, heading, jump: false);
                        if (best is null || turns < best.Stretches)
                        {
                            best = new Walk(new Spot(tile, walk.Spot.OnBridge), heading, false, turns, walk);
                        }
                    }
                    else if (step(walk.Spot, heading) is { } move && !reached.Contains(move.To))
                    {
                        var turns = TurnsOf(walk, heading, move.Jump);
                        var next = new Walk(move.To, heading, move.Jump, turns, walk);
                        if (move.Jump && ends.TryGetValue(move.To.Tile, out var landings) && landings.Contains(heading))
                        {
                            if (best is null || turns < best.Stretches)
                            {
                                best = next;
                            }
                        }
                        else if (!index.TryGetValue((move.To, heading, move.Jump), out var at))
                        {
                            // Arriving the same way, only the one with fewer stretches can end up shorter to say.
                            index[(move.To, heading, move.Jump)] = longer.Count;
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
                reached.Add(layer[order].Spot);
            }
        }

        return null;
    }

    // A move in the heading of the one before stays in its stretch, unless either one jumps: a jump is always its own.
    private static int TurnsOf(Walk walk, Heading heading, bool jump) =>
        walk.Heading == heading && !walk.Jump && !jump ? walk.Stretches : walk.Stretches + 1;

    private static IReadOnlyList<Stretch> StretchesOf(Walk end)
    {
        var stretches = new List<Stretch>();
        for (var walk = end; walk.Heading is { } heading; walk = walk.Before!)
        {
            if (!walk.Jump && stretches.Count > 0 && stretches[0].Heading == heading && !stretches[0].Jump)
            {
                stretches[0] = new Stretch(heading, stretches[0].Steps + 1);
            }
            else
            {
                stretches.Insert(0, new Stretch(heading, 1, walk.Jump));
            }
        }

        return stretches;
    }

    private sealed class Walk
    {
        public Walk(Spot spot, Heading? heading, bool jump, int stretches, Walk? before)
        {
            Spot = spot;
            Heading = heading;
            Jump = jump;
            Stretches = stretches;
            Before = before;
        }

        public Spot Spot { get; }

        public Heading? Heading { get; }

        public bool Jump { get; }

        public int Stretches { get; }

        public Walk? Before { get; }

        public int Order { get; set; }
    }
}
