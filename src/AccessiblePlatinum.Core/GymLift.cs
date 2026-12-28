namespace AccessiblePlatinum.Core;

/// <summary>One end of a gym lift: its tile and the height of its floor.</summary>
internal readonly record struct LiftEnd(Tile Tile, int Height)
{
    /// <summary>The ride that goes from this end to the other.</summary>
    public Ride RideTo(LiftEnd other)
    {
        if (other.Height != Height)
        {
            return other.Height > Height ? Ride.LiftUp : Ride.LiftDown;
        }

        if (other.Tile.X != Tile.X)
        {
            return other.Tile.X > Tile.X ? Ride.PlatformRight : Ride.PlatformLeft;
        }

        return other.Tile.Z > Tile.Z ? Ride.PlatformDown : Ride.PlatformUp;
    }
}

/// <summary>A lift of the Canalave Gym (glossary: gym lift): its number, which is its bit in the saved game, and its ends.</summary>
internal readonly record struct GymLift(int Number, LiftEnd A, LiftEnd B)
{
    /// <summary>The bits of the lifts once this one has moved.</summary>
    public uint Moved(uint bits) => bits ^ (1u << Number);

    /// <summary>The end the lift rests at, or is going to, with these bits.</summary>
    public LiftEnd EndOf(uint bits) => IsAtB(bits) ? B : A;

    /// <summary>The end the lift isn't at with these bits.</summary>
    public LiftEnd OtherEnd(uint bits) => IsAtB(bits) ? A : B;

    /// <summary>Whether the lift goes over a tile at a height, its ends included.</summary>
    public bool Crosses(Tile tile, int height) =>
        IsBetween(tile.X, A.Tile.X, B.Tile.X) && IsBetween(tile.Z, A.Tile.Z, B.Tile.Z) && IsBetween(height, A.Height, B.Height);

    private bool IsAtB(uint bits) => (bits & (1u << Number)) != 0;

    private static bool IsBetween(int value, int one, int other) =>
        value >= System.Math.Min(one, other) && value <= System.Math.Max(one, other);
}
