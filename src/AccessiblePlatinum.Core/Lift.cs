namespace AccessiblePlatinum.Core;

/// <summary>
/// A lift the player rides by stepping on it (glossary: gym lift, room lift): its number, which is its bit among its map's,
/// and its ends.
/// </summary>
internal readonly record struct Lift(int Number, FloorTile A, FloorTile B)
{
    /// <summary>The bits of the lifts once this one has moved.</summary>
    public uint Moved(uint bits) => bits ^ (1u << Number);

    /// <summary>The end the lift rests at, or is going to, with these bits.</summary>
    public FloorTile EndOf(uint bits) => IsAtB(bits) ? B : A;

    /// <summary>The end the lift isn't at with these bits.</summary>
    public FloorTile OtherEnd(uint bits) => IsAtB(bits) ? A : B;

    /// <summary>Whether the lift goes over a place, its ends included.</summary>
    public bool Crosses(FloorTile place) =>
        IsBetween(place.Tile.X, A.Tile.X, B.Tile.X) && IsBetween(place.Tile.Z, A.Tile.Z, B.Tile.Z) && IsBetween(place.Height, A.Height, B.Height);

    private bool IsAtB(uint bits) => (bits & (1u << Number)) != 0;

    private static bool IsBetween(int value, int one, int other) =>
        value >= System.Math.Min(one, other) && value <= System.Math.Max(one, other);
}
