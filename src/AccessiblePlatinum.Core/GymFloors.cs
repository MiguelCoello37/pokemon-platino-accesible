using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>The four floors of the Canalave Gym as they are now: their walls, their lifts and where each lift is.</summary>
internal sealed class GymFloors
{
    /// <summary>The tiles on each side of a floor.</summary>
    public const int Side = 32;

    /// <summary>The height from a floor to the next, in the game's units.</summary>
    public const int FloorHeight = 160;

    private readonly IReadOnlyList<bool> _walls;
    private readonly IReadOnlyList<GymLift> _lifts;

    // By each of its ends, as no two lifts share one: the search asks it at every step.
    private readonly Dictionary<LiftEnd, GymLift> _liftOfEnd = new();

    /// <param name="walls">Whether each tile is a wall: by floors, by rows, by columns.</param>
    /// <param name="bits">Where each lift is: its bit set, at its end B.</param>
    public GymFloors(IReadOnlyList<bool> walls, IReadOnlyList<GymLift> lifts, uint bits)
    {
        _walls = walls;
        _lifts = lifts;
        Bits = bits;
        foreach (var lift in lifts)
        {
            _liftOfEnd[lift.A] = lift;
            _liftOfEnd[lift.B] = lift;
        }
    }

    public uint Bits { get; }

    /// <summary>Whether a tile can't be stood on, at the height of a floor; past the floors and between them, neither.</summary>
    public bool IsWall(Tile tile, int height)
    {
        var floor = height / FloorHeight;
        var index = (((floor * Side) + tile.Z) * Side) + tile.X;
        return height % FloorHeight != 0 || height < 0 || tile.X < 0 || tile.X >= Side || tile.Z < 0 || tile.Z >= Side
            || index >= _walls.Count || _walls[index];
    }

    /// <summary>The lift that rests on a tile with these bits; null when none does.</summary>
    public GymLift? LiftAt(LiftEnd place, uint bits) =>
        _liftOfEnd.TryGetValue(place, out var lift) && lift.EndOf(bits) == place ? lift : null;

    /// <summary>The lift that goes over a tile at a height; null when none does.</summary>
    public GymLift? LiftOver(Tile tile, int height) => Only(_lifts.Where(each => each.Crosses(tile, height)));

    /// <summary>The lift with someone on its line whose bit isn't the one it had; null when none is.</summary>
    public GymLift? LiftMoved(Tile tile, int height, uint before) =>
        Only(_lifts.Where(each => each.EndOf(before) != each.EndOf(Bits) && each.Crosses(tile, height)));

    private static GymLift? Only(IEnumerable<GymLift> found) => found.Cast<GymLift?>().FirstOrDefault();
}
