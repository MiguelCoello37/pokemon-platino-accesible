using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The four floors of the Canalave Gym as they are now: their walls and their lifts.</summary>
internal sealed class GymFloors
{
    /// <summary>The tiles on each side of a floor.</summary>
    public const int Side = 32;

    /// <summary>The height from a floor to the next, in the game's units.</summary>
    public const int FloorHeight = 160;

    private readonly IReadOnlyList<bool> _walls;

    /// <param name="walls">Whether each tile is a wall: by floors, by rows, by columns.</param>
    public GymFloors(IReadOnlyList<bool> walls, LiftSet lifts)
    {
        _walls = walls;
        Lifts = lifts;
    }

    public LiftSet Lifts { get; }

    /// <summary>Whether a tile can't be stood on, past the floors and between them, neither.</summary>
    public bool IsWall(FloorTile place)
    {
        var (tile, height) = place;
        var floor = height / FloorHeight;
        var index = (((floor * Side) + tile.Z) * Side) + tile.X;
        return height % FloorHeight != 0 || height < 0 || tile.X < 0 || tile.X >= Side || tile.Z < 0 || tile.Z >= Side
            || index >= _walls.Count || _walls[index];
    }
}
