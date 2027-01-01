using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>How a walk to a point ends: standing on it, going through it, or next to it and facing it.</summary>
internal enum WalkEnd
{
    On,
    Through,
    Facing,

    // Next to it and facing it without pushing it: turning while still in motion would (ST-73).
    FacingFromRest,
}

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

    /// <summary>How a walk to it ends.</summary>
    WalkEnd WalkEnd { get; }

    /// <summary>The headings the last step of a way may take into one of its tiles: every one unless the point is examined from some sides only.</summary>
    IReadOnlyCollection<Heading> LastSteps(Tile tile);

    /// <summary>Its name alone, numbered when the map repeats it; null when what it needs can't be read.</summary>
    string? Name(SavedGame savedGame, string language);

    /// <summary>The whole sentence; null when what its name needs can't be read.</summary>
    string? Say(OverworldView view, string language);
}
