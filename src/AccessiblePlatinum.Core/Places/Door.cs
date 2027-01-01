namespace AccessiblePlatinum.Core;

/// <summary>A door of the map the player is on: where it is, and the map it leads to.</summary>
internal sealed class Door
{
    public Door(Tile tile, uint destination)
    {
        Tile = tile;
        Destination = destination;
    }

    public Tile Tile { get; }

    public uint Destination { get; }
}
