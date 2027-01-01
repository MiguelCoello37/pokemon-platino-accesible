using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A made-up floor for the gym's scenarios, columns 0 to 31, everything else wall (decision 0003): it gives every answer of
/// the scenarios (plan core/st-97, section 5). It isn't the gym's. `i` is ice and `u`, `l` and `r` ice that goes down
/// towards up, left and right; `.` is snow, `&lt;` a one-way tile and `X` the exit's mat.
/// </summary>
internal static class SnowpointGymFloor
{
    /// <summary>TILE_BEHAVIOR_ICE.</summary>
    public const ushort Ice = 0x20;

    private const int Low = 32;
    private const int High = 48;

    public static readonly IReadOnlyDictionary<char, ushort> Terrain = new Dictionary<char, ushort>
    {
        ['.'] = 0,
        ['i'] = Ice,
        ['u'] = Ice,
        ['l'] = Ice,
        ['r'] = Ice,
        ['<'] = 0x31,
    };

    public static readonly string Drawing = string.Join("\n", new[]
    {
        "################################",
        "################################",
        "################################",
        "################################",
        "####..#####.#####.##############",
        "####ii#####.#####i##############",
        "####.iiiiiii.####.##############",
        "#####i#####.i####i##############",
        "#.riiiiiiiiiii.##i##############",
        "#i#i#i#####ii####i##############",
        "#i#i#i#####.i####i###.##########",
        "#i#i#.riiiiiii.##i###i##########",
        "#i#i###i###ii####i###i##########",
        "#i#i###i###.i####i###i##########",
        "#i.i###.riiii.i.#i###i##########",
        "#iii#######ii##i#i###i##########",
        "#iii####.i.iiil.#i.##i##########",
        "#iii####i##ii####ii##i##########",
        "#iii####i##.i####ii##i##########",
        "#iii<ii..##ii####ii##i##########",
        "#iiii######.i####ii##i##########",
        "#iiii######ii####ii##i##########",
        "#...iiiiiii.iiiiii.##i##########",
        "###########.u####u###i##########",
        "###########ii####i###i##########",
        "###########..iiii.iii.##########",
        "###########.####################",
        "###########.####################",
        "###########X####################",
    });

    /// <summary>Whether a slide over this tile in a heading goes down (1), up (-1) or neither.</summary>
    public static int Falls(char tile, Heading heading) => (tile, heading) switch
    {
        ('u', Heading.Up) or ('l', Heading.Left) or ('r', Heading.Right) => 1,
        ('u', Heading.Down) or ('l', Heading.Right) or ('r', Heading.Left) => -1,
        _ => 0,
    };

    public static bool IsIce(char tile) => tile is 'i' or 'u' or 'l' or 'r';

    /// <summary>The heights of a drawing whose first character is at (x, z): the slopes, and the rest level at their foot.</summary>
    public static LandBdhc HeightsOf(string drawing, int x = 0, int z = 0)
    {
        var heights = new LandBdhc();
        var rows = drawing.Split('\n');
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                var (tileX, tileZ) = (x + column, z + row);
                _ = rows[row][column] switch
                {
                    '#' => heights,
                    'u' => heights.SlopeSouthwards(tileX, tileZ, Low, High),
                    'l' => heights.Slope(tileX, tileZ, Low, High),
                    'r' => heights.Slope(tileX, tileZ, High, Low),
                    _ => heights.Flat(tileX, tileZ, Low),
                };
            }
        }

        return heights;
    }
}
