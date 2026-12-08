namespace AccessiblePlatinum.Core;

/// <summary>A door of the map the player is on: where it is, and the map it leads to.</summary>
internal sealed class Door
{
    public Door(int x, int z, uint destination)
    {
        X = x;
        Z = z;
        Destination = destination;
    }

    public int X { get; }

    public int Z { get; }

    public uint Destination { get; }

    /// <summary>The steps the player walks to reach the door from a tile, never crossing diagonally.</summary>
    public int StepsFrom(int x, int z) => System.Math.Abs(X - x) + System.Math.Abs(Z - z);
}
