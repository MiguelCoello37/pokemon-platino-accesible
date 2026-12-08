using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The tiles where a door can never be walked through, by map (plan core/st-19,
/// section 1, and D6): a door works only on a tile whose behaviour in the ROM's
/// land_data lets the player through. The doors of the decompilation (pret/pokeplatinum,
/// commit 79f40c4) on any other tile, and the tiles where its scripts move a door
/// not in use (SetWarpEventPos), listed for every map of the ROM.
/// </summary>
internal static class ClosedDoors
{
    private static readonly Dictionary<uint, (int X, int Z)[]> Tiles = new()
    {
        // Doors on a tile that lets no one through.
        [3] = new[] { (128, 736), (129, 736) }, // JUBILIFE_CITY
        [20] = new[] { (0, 0) }, // JUBILIFE_CITY_SOUTH_HOUSE_2F
        [25] = new[] { (0, 0) }, // JUBILIFE_CITY_CONDOMINIUMS_2F
        [51] = new[] { (1, 1) }, // OREBURGH_CITY_NORTHWEST_HOUSE_2F
        [55] = new[] { (1, 1) }, // OREBURGH_CITY_NORTH_HOUSE_2F
        [62] = new[] { (1, 1) }, // OREBURGH_CITY_EAST_HOUSE_2F
        [67] = new[] { (11, 0) }, // ETERNA_CITY_GYM
        [78] = new[] { (1, 1) }, // ETERNA_CITY_CONDOMINIUMS_3F
        [88] = new[] { (11, 7), (12, 7) }, // HEARTHOME_CITY_GYM_ENTRANCE_ROOM
        [91] = new[] { (1, 17), (3, 17), (5, 17) }, // HEARTHOME_CITY_GYM_LEADER_ROOM
        [150] = new[] { (832, 750), (832, 751) }, // SUNYSHORE_CITY
        [176] = new[] { (4, 15) }, // POKEMON_LEAGUE_ELEVATOR_TO_AARON_ROOM
        [177] = new[] { (8, 11) }, // POKEMON_LEAGUE_AARON_ROOM
        [178] = new[] { (4, 15) }, // POKEMON_LEAGUE_ELEVATOR_TO_BERTHA_ROOM
        [179] = new[] { (8, 11) }, // POKEMON_LEAGUE_BERTHA_ROOM
        [180] = new[] { (4, 15) }, // POKEMON_LEAGUE_ELEVATOR_TO_FLINT_ROOM
        [181] = new[] { (8, 11) }, // POKEMON_LEAGUE_FLINT_ROOM
        [182] = new[] { (4, 15) }, // POKEMON_LEAGUE_ELEVATOR_TO_LUCIAN_ROOM
        [183] = new[] { (8, 11) }, // POKEMON_LEAGUE_LUCIAN_ROOM
        [184] = new[] { (4, 23) }, // POKEMON_LEAGUE_ELEVATOR_TO_CHAMPION_ROOM
        [185] = new[] { (8, 18) }, // POKEMON_LEAGUE_CHAMPION_ROOM
        [186] = new[] { (5, 23) }, // POKEMON_LEAGUE_HALLWAY_TO_HALL_OF_FAME
        [187] = new[] { (8, 15) }, // POKEMON_LEAGUE_HALL_OF_FAME
        [251] = new[] { (24, 52), (25, 52) }, // PAL_PARK
        [305] = new[] { (41, 14) }, // GALACTIC_HQ_1F
        [315] = new[] { (51, 7), (51, 8) }, // LAKE_VALOR
        [318] = new[] { (11, 50), (12, 50) }, // LAKE_ACUITY
        [393] = new[] { (7, 7) }, // PAL_PARK_LOBBY
        [559] = new[] { (23, 34), (36, 62), (60, 62), (73, 34) }, // BATTLE_FRONTIER
        [573] = new[] { (31, 53) }, // DISTORTION_WORLD_1F

        // Where the scripts leave a door out of use.
        [33] = new[] { (59, 712) }, // CANALAVE_CITY
        [200] = new[] { (243, 650) }, // VALLEY_WINDWORKS_OUTSIDE
        [215] = new[] { (1, 5) }, // MT_CORONET_6F
        [217] = new[] { (17, 16) }, // MT_CORONET_1F_NORTH_ROOM_2
        [294] = new[] { (17, 1) }, // IRON_ISLAND_B3F
        [316] = new[] { (10, 29) }, // VALOR_CAVERN
        [334] = new[] { (80, 840), (81, 840) }, // VERITY_LAKEFRONT
        [336] = new[] { (713, 760), (713, 761) }, // VALOR_LAKEFRONT
        [340] = new[] { (305, 229), (306, 229) }, // ACUITY_LAKEFRONT
        [380] = new[] { (710, 670) }, // ROUTE_214
        [406] = new[] { (783, 339) }, // ROUTE_228
        [450] = new[] { (652, 336) }, // SURVIVAL_AREA
    };

    public static bool Contains(uint map, int x, int z)
    {
        if (!Tiles.TryGetValue(map, out var tiles))
        {
            return false;
        }

        foreach (var tile in tiles)
        {
            if (tile.X == x && tile.Z == z)
            {
                return true;
            }
        }

        return false;
    }
}
