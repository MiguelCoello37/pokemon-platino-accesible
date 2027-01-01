using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The way over a floor with ice: the one with the fewest pushes, a step being one; of those, the one over the fewest
/// tiles; of those, the first push by push in the order of <see cref="Heading"/> (ST-97, criterion 3).
/// </summary>
internal static class SlideFinder
{
    /// <summary>
    /// `ends` gives, by tile, the headings in which the last push may enter it, which is over one tile whatever is there,
    /// if `lastStep` gives the kind of move it is. Null when no end can be reached.
    /// </summary>
    public static IReadOnlyList<Stretch>? Find(
        IceFloor floor,
        IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> ends,
        Func<Spot, Heading, MoveKind?> lastStep)
    {
        var isLast = LastPushes(floor, ends, lastStep);

        // The ways of one number of pushes, in the order that breaks their ties: taken in that order, they give the next in it.
        var layer = new List<Way> { new(new IceState(IceFloor.Start, 0), 0, 0, null, null) };
        var found = new Dictionary<IceState, Way> { [layer[0].At] = layer[0] };
        while (layer.Count > 0)
        {
            var longer = new List<Way>();
            Way? best = null;
            foreach (var way in layer)
            {
                // One over fewer tiles came after it.
                if (found[way.At] != way)
                {
                    continue;
                }

                foreach (var heading in Headings.All)
                {
                    if (isLast[(way.At.Tile * Headings.All.Count) + (int)heading])
                    {
                        if (best is null || way.Tiles + 1 < best.Tiles)
                        {
                            best = way.Then(way.At, 1, heading);
                        }
                    }
                    else if (floor.Push(way.At, heading) is { } push
                        && (!found.TryGetValue(push.To, out var other) || (other.Pushes > way.Pushes && way.Tiles + push.Tiles < other.Tiles)))
                    {
                        var next = way.Then(push.To, push.Tiles, heading);
                        found[push.To] = next;
                        longer.Add(next);
                    }
                }
            }

            if (best is not null)
            {
                return StretchesOf(best, floor);
            }

            layer = longer;
        }

        return null;
    }

    // For each tile of the floor and each heading, whether a push there is the way's last.
    private static bool[] LastPushes(IceFloor floor, IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> ends, Func<Spot, Heading, MoveKind?> lastStep) =>
        (from tile in floor.Tiles
         from heading in Headings.All
         select ends.TryGetValue(tile.Step(heading), out var entries) && entries.Contains(heading)
            && lastStep(new Spot(tile, OnBridge: false), heading) is not null).ToArray();

    // Pushes of a kind in a row in the same heading are one stretch. The last one is a press or a step onto the end.
    private static IReadOnlyList<Stretch> StretchesOf(Way last, IceFloor floor)
    {
        var stretches = new List<Stretch>();
        for (var way = last; way.Heading is { } heading; way = way.Before!)
        {
            var onNextTile = way == last || floor.Tiles[way.At.Tile] == floor.Tiles[way.Before!.At.Tile].Step(heading);
            var kind = onNextTile ? MoveKind.Step : MoveKind.Slide;
            if (stretches.Count > 0 && stretches[0].Kind == kind && stretches[0].Heading == heading)
            {
                stretches[0] = stretches[0] with { Steps = stretches[0].Steps + 1 };
            }
            else
            {
                stretches.Insert(0, new Stretch(heading, 1, kind));
            }
        }

        return stretches;
    }

    private sealed class Way
    {
        public Way(IceState at, int pushes, int tiles, Heading? heading, Way? before)
        {
            At = at;
            Pushes = pushes;
            Tiles = tiles;
            Heading = heading;
            Before = before;
        }

        public IceState At { get; }

        public int Pushes { get; }

        public int Tiles { get; }

        public Heading? Heading { get; }

        public Way? Before { get; }

        public Way Then(IceState to, int tiles, Heading heading) => new(to, Pushes + 1, Tiles + tiles, heading, this);
    }
}
