using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A direction a step takes on the map. In the order that breaks a tie between two ways of the same
/// length and the same stretches: sideways first, as J and L say the steps (plan core/st-43, D6).
/// </summary>
internal enum Heading
{
    Left,
    Right,
    Up,
    Down,
}

internal static class Headings
{
    public static readonly IReadOnlyList<Heading> All = new[] { Heading.Left, Heading.Right, Heading.Up, Heading.Down };

    public static Tile Step(this Tile tile, Heading heading) => heading switch
    {
        Heading.Left => new Tile(tile.X - 1, tile.Z),
        Heading.Right => new Tile(tile.X + 1, tile.Z),
        Heading.Up => new Tile(tile.X, tile.Z - 1),
        _ => new Tile(tile.X, tile.Z + 1),
    };

    public static Heading Opposite(this Heading heading) => heading switch
    {
        Heading.Left => Heading.Right,
        Heading.Right => Heading.Left,
        Heading.Up => Heading.Down,
        _ => Heading.Up,
    };
}
