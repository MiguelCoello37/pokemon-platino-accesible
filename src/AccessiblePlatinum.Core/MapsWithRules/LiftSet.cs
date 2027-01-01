using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>The lifts of a map as they are now: where each is, a bit each.</summary>
internal sealed class LiftSet
{
    private readonly IReadOnlyList<Lift> _lifts;

    // By each of its ends, as no two lifts share one: the search asks it at every step.
    private readonly Dictionary<FloorTile, Lift> _liftOfEnd = new();

    /// <param name="bits">Where each lift is: its bit set, at its end B.</param>
    public LiftSet(IReadOnlyList<Lift> lifts, uint bits)
    {
        _lifts = lifts;
        Bits = bits;
        foreach (var lift in lifts)
        {
            _liftOfEnd[lift.A] = lift;
            _liftOfEnd[lift.B] = lift;
        }
    }

    public uint Bits { get; }

    /// <summary>The lift that rests on a tile with these bits; null when none does.</summary>
    public Lift? LiftAt(FloorTile place, uint bits) =>
        _liftOfEnd.TryGetValue(place, out var lift) && lift.EndOf(bits) == place ? lift : null;

    /// <summary>The lift that goes over a place; null when none does.</summary>
    public Lift? LiftOver(FloorTile place) => Only(_lifts.Where(each => each.Crosses(place)));

    /// <summary>The lift with someone on its line whose bit isn't the one it had; null when none is.</summary>
    public Lift? LiftMoved(FloorTile someone, uint before) =>
        Only(_lifts.Where(each => each.EndOf(before) != each.EndOf(Bits) && each.Crosses(someone)));

    private static Lift? Only(IEnumerable<Lift> found) => found.Cast<Lift?>().FirstOrDefault();
}
