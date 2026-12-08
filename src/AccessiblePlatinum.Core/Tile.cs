namespace AccessiblePlatinum.Core;

/// <summary>A tile of the map, as the game counts them: x grows to the right, z downwards.</summary>
internal readonly record struct Tile(int X, int Z)
{
    /// <summary>The steps the player walks from another tile to this one, never crossing diagonally.</summary>
    public int StepsFrom(Tile other) => System.Math.Abs(X - other.X) + System.Math.Abs(Z - other.Z);
}
