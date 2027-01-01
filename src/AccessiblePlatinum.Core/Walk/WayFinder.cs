using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What a move of a way does. Only a plain step joins the stretch before it.</summary>
internal enum MoveKind
{
    Step,

    /// <summary>A jump down a ledge (ST-44).</summary>
    Jump,

    /// <summary>The step that leaves a surfing player on land (ST-83).</summary>
    Ashore,

    /// <summary>Starting to surf: the step that leaves the player on the water (ST-84).</summary>
    Surf,

    /// <summary>Cutting the tree in front, without leaving the tile (ST-45).</summary>
    Cut,

    /// <summary>Breaking the rock in front, without leaving the tile (ST-45).</summary>
    Break,

    /// <summary>A push over ice that leaves the character further than the next tile (ST-97).</summary>
    Slide,
}

/// <summary>Moves in a row in the same direction: steps, slides, each with its own push, or a single move of another kind. A ride is one of 0 steps, after those onto its lift.</summary>
internal readonly record struct Stretch(Heading Heading, int Steps, MoveKind Kind = MoveKind.Step, Ride? Ride = null);

/// <summary>One move of a way: where it leaves the walker, what it does, and the ride of the lift it steps onto.</summary>
internal readonly record struct Move(Spot To, MoveKind Kind, Ride? Ride = null);

/// <summary>
/// The shortest walking way from a tile to the nearest of some ends (glossary: way). Among the ways
/// with the fewest steps, the one with the fewest stretches; among those, the first move by move in
/// the order of <see cref="Heading"/> (ST-43, criterion 3).
/// </summary>
internal static class WayFinder
{
    /// <summary>
    /// `ends` gives, by tile, the headings in which the last step may enter it. The last step is taken
    /// whatever the tile's terrain or what stands on it, if `lastStep` gives the kind of move it is from the spot
    /// before; every other
    /// step is the one `step` takes from a spot in a heading, or none. Null when no end can be walked to.
    /// </summary>
    public static IReadOnlyList<Stretch>? Find(
        Spot start,
        IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> ends,
        Func<Spot, Heading, Move?> step,
        Func<Spot, Heading, MoveKind?> lastStep)
    {
        // The ways of one length, in the order that breaks their ties; each longer layer keeps that order.
        var layer = new List<Walk> { new(start, null, MoveKind.Step, null, 0, null) };
        var reached = new HashSet<Spot> { start };
        while (layer.Count > 0)
        {
            var longer = new List<Walk>();
            var index = new Dictionary<(Spot, Heading, MoveKind, Ride?), int>();
            Walk? best = null;
            foreach (var walk in layer)
            {
                foreach (var heading in Headings.All)
                {
                    var tile = walk.Spot.Tile.Step(heading);
                    if (ends.TryGetValue(tile, out var entries) && entries.Contains(heading) && lastStep(walk.Spot, heading) is { } kind)
                    {
                        var turns = TurnsOf(walk, heading, kind, null);
                        if (best is null || turns < best.Stretches)
                        {
                            best = new Walk(new Spot(tile, walk.Spot.OnBridge), heading, kind, null, turns, walk);
                        }
                    }
                    else if (step(walk.Spot, heading) is { } move && !reached.Contains(move.To))
                    {
                        var turns = TurnsOf(walk, heading, move.Kind, move.Ride);
                        var next = new Walk(move.To, heading, move.Kind, move.Ride, turns, walk);
                        if (move.Kind == MoveKind.Jump && ends.TryGetValue(move.To.Tile, out var landings) && landings.Contains(heading))
                        {
                            if (best is null || turns < best.Stretches)
                            {
                                best = next;
                            }
                        }
                        else if (!index.TryGetValue((move.To, heading, move.Kind, move.Ride), out var at))
                        {
                            // Arriving the same way, only the one with fewer stretches can end up shorter to say.
                            index[(move.To, heading, move.Kind, move.Ride)] = longer.Count;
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

    // A step in the heading of the one before stays in its stretch, unless a ride came between; any other move is always a
    // stretch of its own, and so is a ride.
    private static int TurnsOf(Walk walk, Heading heading, MoveKind kind, Ride? ride)
    {
        var joins = walk.Heading == heading && walk.Kind == MoveKind.Step && walk.Ride is null && kind == MoveKind.Step;
        return walk.Stretches + (joins ? 0 : 1) + (ride is null ? 0 : 1);
    }

    private static IReadOnlyList<Stretch> StretchesOf(Walk end)
    {
        var stretches = new List<Stretch>();
        for (var walk = end; walk.Heading is { } heading; walk = walk.Before!)
        {
            if (walk.Ride is { } ride)
            {
                stretches.Insert(0, new Stretch(heading, 0, Ride: ride));
            }

            if (walk.Kind == MoveKind.Step && stretches.Count > 0 && stretches[0] is { Kind: MoveKind.Step, Ride: null } && stretches[0].Heading == heading)
            {
                stretches[0] = new Stretch(heading, stretches[0].Steps + 1);
            }
            else
            {
                stretches.Insert(0, new Stretch(heading, 1, walk.Kind));
            }
        }

        return stretches;
    }

    private sealed class Walk
    {
        public Walk(Spot spot, Heading? heading, MoveKind kind, Ride? ride, int stretches, Walk? before)
        {
            Spot = spot;
            Heading = heading;
            Kind = kind;
            Ride = ride;
            Stretches = stretches;
            Before = before;
        }

        public Spot Spot { get; }

        public Heading? Heading { get; }

        public MoveKind Kind { get; }

        public Ride? Ride { get; }

        public int Stretches { get; }

        public Walk? Before { get; }

        public int Order { get; set; }
    }
}
