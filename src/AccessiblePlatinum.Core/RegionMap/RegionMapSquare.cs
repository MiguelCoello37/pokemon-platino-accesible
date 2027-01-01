namespace AccessiblePlatinum.Core;

/// <summary>The square of the region map under the cursor.</summary>
internal sealed class RegionMapSquare
{
    public RegionMapSquare(int column, int row, bool playerIsHere, bool hasName, ushort[]? name, FlyDestination? destination)
    {
        Column = column;
        Row = row;
        PlayerIsHere = playerIsHere;
        HasName = hasName;
        Name = name;
        Destination = destination;
    }

    public int Column { get; }

    public int Row { get; }

    public bool PlayerIsHere { get; }

    public bool HasName { get; }

    /// <summary>The game's characters; null when the square has a name that can't be read.</summary>
    public ushort[]? Name { get; }

    public FlyDestination? Destination { get; }

    public bool NameIsUnreadable => HasName && Name is null;

    public bool IsAt(RegionMapSquare other) => Column == other.Column && Row == other.Row;
}
