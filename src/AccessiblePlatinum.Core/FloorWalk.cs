using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The part of a floor that can be walked from a spot. It marks spots and not tiles: a crossing walked over isn't walked
/// under.
/// </summary>
internal static class FloorWalk
{
    /// <summary>The spots walked, the start included.</summary>
    /// <param name="shut">The tiles nobody steps on.</param>
    /// <param name="walksOn">Whether a spot stepped to is walked on; every one, with none given.</param>
    public static IReadOnlyCollection<Spot> From(IGround ground, Spot start, ICollection<Tile> shut, Func<Spot, bool>? walksOn = null)
    {
        var walked = new HashSet<Spot> { start };
        var pending = new Queue<Spot>(walked);
        while (pending.Count > 0)
        {
            var from = pending.Dequeue();
            foreach (var heading in Headings.All)
            {
                if (!shut.Contains(from.Tile.Step(heading))
                    && ground.Step(from, heading) is { } next
                    && (walksOn?.Invoke(next) ?? true)
                    && walked.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }

        return walked;
    }
}
