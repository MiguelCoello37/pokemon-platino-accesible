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
        // The ways of one number of pushes, in the order that breaks their ties.
        var layer = new List<Way> { new(new IceState(IceFloor.Start, 0), 0, null, null) };
        var reached = new HashSet<IceState> { layer[0].At };
        while (layer.Count > 0)
        {
            var longer = new Dictionary<IceState, Way>();
            Way? best = null;
            foreach (var way in layer)
            {
                var tile = floor.TileOf(way.At);
                foreach (var heading in Headings.All)
                {
                    if (ends.TryGetValue(tile.Step(heading), out var entries) && entries.Contains(heading)
                        && lastStep(new Spot(tile, OnBridge: false), heading) is not null)
                    {
                        if (best is null || way.Tiles + 1 < best.Tiles)
                        {
                            best = new Way(way.At, way.Tiles + 1, heading, way);
                        }
                    }
                    else if (floor.Push(way.At, heading) is { } push && !reached.Contains(push.To)
                        && (!longer.TryGetValue(push.To, out var other) || way.Tiles + push.Tiles < other.Tiles))
                    {
                        longer[push.To] = new Way(push.To, way.Tiles + push.Tiles, heading, way);
                    }
                }
            }

            if (best is not null)
            {
                return StretchesOf(best, floor);
            }

            layer = longer.Values.OrderBy(way => way.Before!.Order).ThenBy(way => way.Heading).ToList();
            for (var order = 0; order < layer.Count; order++)
            {
                layer[order].Order = order;
                reached.Add(layer[order].At);
            }
        }

        return null;
    }

    // Pushes of a kind in a row in the same heading are one stretch. The last one is a press or a step onto the end.
    private static IReadOnlyList<Stretch> StretchesOf(Way last, IceFloor floor)
    {
        var stretches = new List<Stretch>();
        for (var way = last; way.Heading is { } heading; way = way.Before!)
        {
            var onNextTile = way == last || floor.TileOf(way.At) == floor.TileOf(way.Before!.At).Step(heading);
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
        public Way(IceState at, int tiles, Heading? heading, Way? before)
        {
            At = at;
            Tiles = tiles;
            Heading = heading;
            Before = before;
        }

        public IceState At { get; }

        public int Tiles { get; }

        public Heading? Heading { get; }

        public Way? Before { get; }

        public int Order { get; set; }
    }
}
