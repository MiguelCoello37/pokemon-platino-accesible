using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A made-up floor for the gym's scenarios, columns 0 to 25 and rows 0 to 43, everything else wall (decision 0003): it
/// gives every answer of the scenarios (plan core/st-78, section 5). It isn't the gym's. `H` is dry ground and `X` the
/// exit's mat, at 64; `5`, `4`, `m`, `2`, `1` and `L` are at 56, 40, 32, 24, 8 and 0, under water when it reaches them;
/// `w` is a walkway that floats.
/// </summary>
internal static class PastoriaGymFloor
{
    public static readonly IReadOnlyDictionary<char, int> Heights = new Dictionary<char, int>
    {
        ['H'] = 64,
        ['X'] = 64,
        ['5'] = 56,
        ['4'] = 40,
        ['m'] = 32,
        ['2'] = 24,
        ['1'] = 8,
        ['L'] = 0,
        ['w'] = 0,
    };

    /// <summary>The behaviour of the tiles the water covers (TILE_BEHAVIOR 0x59, traced).</summary>
    public const ushort UnderWaterAtItsHeight = 0x59;

    public static readonly IReadOnlyDictionary<char, ushort> Terrain = new Dictionary<char, ushort>
    {
        ['H'] = 0,
        ['w'] = 0,
        ['5'] = UnderWaterAtItsHeight,
        ['4'] = UnderWaterAtItsHeight,
        ['m'] = UnderWaterAtItsHeight,
        ['2'] = UnderWaterAtItsHeight,
        ['1'] = UnderWaterAtItsHeight,
        ['L'] = UnderWaterAtItsHeight,
    };

    public static readonly string Drawing = string.Join("\n", new[]
    {
        "##########################",
        "##########################",
        "##########################",
        "##########################",
        "#############H############",
        "###HHHHHwHHHHH############",
        "###H######################",
        "###H54m21LLLLLLLLLLLLLLLLL",
        "#########################L",
        "#############HHHHH#######L",
        "#############H###########L",
        "#############5###########L",
        "#############4###########L",
        "#######mmmwmmm#####HH####L",
        "#######m#####m######H####L",
        "#######m#####2######HH54#L",
        "#######m#####1######H##m#L",
        "#######m#####L######H##m21",
        "#######m#####L######H##m##",
        "#######m#####L######H##m##",
        "#######m#####L######H##m##",
        "#######4#####L######H##m##",
        "#######5#####L#####mwmmm##",
        "#######H#####L#####mH##m##",
        "######HHHH###LLLL##mwmmm##",
        "######H#########L###H##m##",
        "###mmmwmmmmmmm##L###H##m##",
        "###m##H######m##L###H##m##",
        "###m##H##LLLLwLLL###H##m##",
        "###m##H##1###m######H##m##",
        "###m##H##2###m######H##m##",
        "###m##H##m###m######H##m##",
        "###4##H##4###m######H#####",
        "###5##H##5###m######H#####",
        "###HHHHHHHHHHwHHHHHHH#####",
        "#############m############",
        "#############m############",
        "#############m############",
        "#############4############",
        "#############5############",
        "#############H############",
        "#############H############",
        "#############X############",
        "##########################",
    });
}
