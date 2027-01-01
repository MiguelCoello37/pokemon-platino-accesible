using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A made-up floor for the gym's scenarios, columns 0 to 25 and rows 0 to 30, everything else wall (decision 0003): it
/// gives every answer of the scenarios, each the only best one (plan core/st-74, section 5). It isn't the gym's.
/// </summary>
internal static class VeilstoneGymFloor
{
    private static readonly string[] Rows =
    {
        "##########################",
        "##########################",
        "##########################",
        "##########################",
        "##########################",
        "########.##..####.########",
        "#######.####.#############",
        "#######...............####",
        "#######.########.#.#####.#",
        "##..###..###.#####.#######",
        "##..####............##.###",
        "#.#..#.#.#..######....#.##",
        "###........#######.#....##",
        "##...##...####.###.#..#.##",
        "##......##########.#.##.##",
        "####..#########.#.##.##.##",
        "###..############.##..#.##",
        "###.......##########..#.##",
        "###..##...#####...##..#.##",
        "###..###.#######.####...##",
        "###......############.#.##",
        "###..##....#...######.#.##",
        "###..#####...###.####.#.##",
        "###..######..#.######.#.##",
        "#######..#####.######.#.##",
        "#####.############....#..#",
        "##.###########......###.##",
        "#######.####.##########.##",
        "########.#..########.#####",
        "#####.################.###",
        "##########################",
    };

    public static bool IsFloor(int x, int z) => z >= 0 && z < Rows.Length && x >= 0 && x < Rows[z].Length && Rows[z][x] == '.';

    /// <summary>The floor as DrawnMap takes it, with the character on a tile.</summary>
    public static string WithThePlayerAt(int x, int z) =>
        string.Join("\n", Rows.Select((row, at) => at == z ? row.Substring(0, x) + "@" + row.Substring(x + 1) : row));
}
