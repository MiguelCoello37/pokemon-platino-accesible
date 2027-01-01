namespace AccessiblePlatinum.Core;

/// <summary>What the region map shows in a frame; the square is null while the game is still writing it.</summary>
internal sealed class RegionMapView
{
    public RegionMapView(bool isFly, RegionMapSquare? square)
    {
        IsFly = isFly;
        Square = square;
    }

    public bool IsFly { get; }

    public RegionMapSquare? Square { get; }
}
