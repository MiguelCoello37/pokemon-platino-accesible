using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A gap through which the player walks into the next map (glossary: access): the map it
/// leads to, and its straight line of tiles, those of the other map that a step enters.
/// </summary>
public sealed class Access
{
    public Access(uint destination, Tile first, Tile last)
    {
        Destination = destination;
        First = first;
        Last = last;
    }

    public uint Destination { get; }

    /// <summary>The leftmost tile, or the top one in a column.</summary>
    public Tile First { get; }

    public Tile Last { get; }

    public IReadOnlyList<Tile> Tiles
    {
        get
        {
            var tiles = new List<Tile>();
            for (var x = First.X; x <= Last.X; x++)
            {
                for (var z = First.Z; z <= Last.Z; z++)
                {
                    tiles.Add(new Tile(x, z));
                }
            }

            return tiles;
        }
    }
}
