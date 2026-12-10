using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What J, K and L go through on a map: a place, a connection or a person (glossary: point of
/// interest). Each one says where it is and how it is heard; the selection, the order and the
/// categories are the same for all of them.
/// </summary>
internal interface IPointOfInterest
{
    PointKey Key { get; }

    /// <summary>The tile of the point the player reaches first from where they stand.</summary>
    Tile NearestTile(Tile player);

    /// <summary>Every tile of the point, any of which a way to it can end on.</summary>
    IReadOnlyList<Tile> Tiles { get; }

    /// <summary>Whether it is also talked to from across a counter.</summary>
    bool ReachedAcrossCounter { get; }

    /// <summary>The whole sentence; null when what its name needs can't be read.</summary>
    string? Say(OverworldView view, string language);
}
