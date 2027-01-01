using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A bg event of the map: what the game triggers when the player presses A facing its tile from one of its sides
/// (pret/pokeplatinum, commit 79f40c4: include/struct_defs/events.h). A side is the heading the player faces, north `Up`.
/// </summary>
internal sealed record BgEvent(int Index, Tile Tile, int Type, IReadOnlyCollection<Heading> Sides)
{
    /// <summary>A hidden item: it takes A until picked up, so it isn't a furnishing (generated/bg_event_types.txt).</summary>
    public const int HiddenItem = 2;

    // generated/bg_event_dirs.txt: north, east, west, south, all, west and east, north and south.
    private static readonly Heading[][] Dirs =
    {
        new[] { Heading.Up },
        new[] { Heading.Right },
        new[] { Heading.Left },
        new[] { Heading.Down },
        new[] { Heading.Left, Heading.Right, Heading.Up, Heading.Down },
        new[] { Heading.Left, Heading.Right },
        new[] { Heading.Up, Heading.Down },
    };

    /// <summary>The sides a dir allows; none for a value the game doesn't use.</summary>
    public static IReadOnlyCollection<Heading> SidesOf(int dir) => dir < Dirs.Length ? Dirs[dir] : System.Array.Empty<Heading>();
}
