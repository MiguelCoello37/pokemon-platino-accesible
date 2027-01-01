using System;
using System.Collections.Generic;
using static AccessiblePlatinum.Core.OutdoorMaps;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The accesses of each outdoor map to the next ones, in the order of their numbers: left to
/// right and, in one column, top to bottom (ST-25, criterion 3). Listed from the player's ROM
/// with the game's own rules for a step, keeping only those the player can reach from some door
/// of the outdoors (plan core/st-25, section 1, and D1): the game doesn't keep them in memory.
/// </summary>
public static class Connections
{
    private static readonly Dictionary<uint, Access[]> Maps = new()
    {
        [JubilifeCity] = new[] { Row(Route202, 170, 177, 800), Column(Route203, 192, 757, 760), Row(Route204South, 172, 175, 735), Row(Route204South, 182, 183, 735) },
        [OreburghCity] = new[] { Row(Route207, 297, 302, 735) },
        [EternaCity] = new[] { Column(Route205North, 287, 527, 536), Column(Route211West, 352, 531, 535) },
        [PastoriaCity] = new[] { Column(Route212South, 575, 844, 851) },
        [SunyshoreCity] = new[] { Row(Route223, 852, 861, 735) },
        [SnowpointCity] = new[] { Row(AcuityLakefront, 351, 351, 238) },
        [PokemonLeague] = new[] { Row(Route223, 841, 851, 608) },
        [FightArea] = new[] { Column(Route230, 672, 432, 437) },
        [ValleyWindworksOutside] = new[] { Column(Route205South, 223, 654, 657), Column(Route205South, 223, 662, 663) },
        [EternaForestOutside] = new[] { Row(Route205South, 214, 215, 576), Column(Route205North, 256, 532, 533) },
        [FuegoIronworksOutside] = new[]
        {
            Column(Route205South, 192, 587, 588), Column(Route205South, 192, 592, 592), Column(Route205South, 192, 604, 605),
            Row(FloaromaTown, 178, 183, 608),
        },
        [StarkMountainOutside] = new[] { Row(Route227, 740, 742, 256), Row(Route227, 746, 750, 256), Row(Route227, 756, 761, 256), Row(Route227, 765, 766, 256) },
        [FlowerParadise] = new[] { Row(SeabreakPath, 910, 912, 224) },
        [VerityLakefront] = new[] { Column(Route201, 96, 846, 847), Column(Route201, 96, 850, 850), Column(Route201, 96, 852, 855) },
        [ValorLakefront] = new[]
        {
            Row(Route213, 685, 715, 800), Row(Route213, 721, 721, 800), Row(Route214, 728, 731, 735),
            Column(Route222, 736, 769, 770), Column(Route222, 736, 773, 774), Column(Route222, 736, 777, 778), Column(Route222, 736, 787, 793),
        },
        [AcuityLakefront] = new[] { Row(SnowpointCity, 352, 352, 238), Row(Route217, 310, 311, 256) },
        [SpringPath] = new[] { Column(Route214, 735, 706, 707) },
        [Route201] = new[]
        {
            Column(VerityLakefront, 95, 846, 847), Column(VerityLakefront, 95, 850, 850), Column(VerityLakefront, 95, 852, 855),
            Row(TwinleafTown, 110, 113, 864), Column(SandgemTown, 160, 843, 847),
        },
        [Route202] = new[] { Row(JubilifeCity, 170, 177, 799), Row(SandgemTown, 184, 189, 832) },
        [Route203] = new[] { Column(JubilifeCity, 191, 757, 760) },
        [Route204South] = new[] { Row(JubilifeCity, 172, 175, 736), Row(JubilifeCity, 182, 183, 736) },
        [Route204North] = new[] { Row(FloaromaTown, 168, 168, 671), Row(FloaromaTown, 170, 172, 671) },
        [Route205South] = new[]
        {
            Column(ValleyWindworksOutside, 224, 654, 657), Column(ValleyWindworksOutside, 224, 662, 663),
            Row(EternaForestOutside, 214, 215, 575),
            Column(FuegoIronworksOutside, 191, 587, 588), Column(FuegoIronworksOutside, 191, 592, 592), Column(FuegoIronworksOutside, 191, 604, 605),
            Column(FloaromaTown, 191, 659, 662),
        },
        [Route205North] = new[] { Column(EternaCity, 288, 527, 536), Column(EternaForestOutside, 255, 532, 533) },
        [Route206] = new[] { Row(Route207, 302, 307, 704) },
        [Route207] = new[] { Row(OreburghCity, 297, 302, 736), Row(Route206, 302, 307, 703) },
        [Route209] = new[] { Row(SolaceonTown, 557, 563, 671) },
        [Route210South] = new[] { Row(Route210North, 563, 565, 543), Column(Route215, 576, 592, 603), Row(SolaceonTown, 557, 563, 640) },
        [Route210North] = new[] { Row(Route210South, 563, 565, 544), Column(CelesticTown, 479, 528, 532) },
        [Route211West] = new[] { Column(EternaCity, 351, 531, 535) },
        [Route211East] = new[] { Column(CelesticTown, 448, 526, 530) },
        [Route212North] = new[] { Row(Route212South, 456, 461, 832) },
        [Route212South] = new[] { Column(PastoriaCity, 576, 844, 851), Row(Route212North, 456, 461, 831) },
        [Route213] = new[] { Row(ValorLakefront, 685, 715, 799), Row(ValorLakefront, 721, 721, 799) },
        [Route214] = new[] { Row(ValorLakefront, 728, 731, 736), Column(SpringPath, 736, 706, 707) },
        [Route215] = new[] { Column(Route210South, 575, 592, 603) },
        [Route216] = new[] { Row(Route217, 304, 305, 383) },
        [Route217] = new[] { Row(AcuityLakefront, 310, 311, 255), Row(Route216, 304, 305, 384) },
        [Route219] = new[] { Row(SandgemTown, 180, 185, 863), Row(Route220, 168, 181, 896) },
        [Route221] = new[] { Column(Route220, 223, 903, 905), Column(Route220, 223, 908, 916), Column(Route220, 223, 921, 924) },
        [Route222] = new[] { Column(ValorLakefront, 735, 769, 770), Column(ValorLakefront, 735, 773, 774), Column(ValorLakefront, 735, 777, 778), Column(ValorLakefront, 735, 787, 793) },
        [Route224] = new[] { Row(SeabreakPath, 910, 912, 479) },
        [Route225] = new[] { Column(SurvivalArea, 640, 333, 337) },
        [Route227] = new[] { Row(StarkMountainOutside, 740, 742, 255), Row(StarkMountainOutside, 765, 766, 255), Row(Route226, 748, 757, 320) },
        [Route228] = new[] { Row(Route229, 784, 787, 416) },
        [Route229] = new[] { Row(Route228, 784, 787, 415), Row(ResortArea, 802, 804, 448), Column(Route230, 767, 436, 437) },
        [TwinleafTown] = new[] { Row(Route201, 110, 113, 863) },
        [SandgemTown] = new[] { Column(Route201, 159, 843, 847), Row(Route202, 184, 189, 831), Row(Route219, 180, 185, 864) },
        [FloaromaTown] = new[] { Row(FuegoIronworksOutside, 178, 183, 607), Row(Route204North, 168, 168, 672), Row(Route204North, 170, 172, 672), Column(Route205South, 192, 659, 662) },
        [SolaceonTown] = new[] { Row(Route209, 557, 563, 672), Row(Route210South, 557, 563, 639) },
        [CelesticTown] = new[] { Column(Route210North, 480, 528, 532), Column(Route211East, 447, 526, 530) },
        [SurvivalArea] = new[] { Column(Route225, 639, 333, 337), Column(Route226, 672, 323, 324), Column(Route226, 672, 337, 339) },
        [ResortArea] = new[] { Row(Route229, 802, 804, 447) },
        [Route220] = new[] { Row(Route219, 168, 181, 895), Column(Route221, 224, 903, 905), Column(Route221, 224, 908, 916), Column(Route221, 224, 921, 924) },
        [Route223] = new[] { Row(SunyshoreCity, 852, 861, 736), Row(PokemonLeague, 841, 851, 607) },
        [Route226] = new[] { Row(Route227, 748, 757, 319), Column(SurvivalArea, 671, 323, 324), Column(SurvivalArea, 671, 337, 339) },
        [Route230] = new[] { Column(FightArea, 671, 432, 437), Column(Route229, 768, 436, 437) },
        [SeabreakPath] = new[] { Row(FlowerParadise, 910, 912, 223), Row(Route224, 910, 912, 480) },
    };

    /// <summary>The maps that have connections.</summary>
    public static IEnumerable<uint> MapsWithAccesses => Maps.Keys;

    /// <summary>The accesses of a map, in the order of their numbers; none for a map with no connections.</summary>
    public static IReadOnlyList<Access> Of(uint map) => Maps.TryGetValue(map, out var accesses) ? accesses : Array.Empty<Access>();

    private static Access Row(uint destination, int firstX, int lastX, int z) => new(destination, new Tile(firstX, z), new Tile(lastX, z));

    private static Access Column(uint destination, int x, int firstZ, int lastZ) => new(destination, new Tile(x, firstZ), new Tile(x, lastZ));
}
