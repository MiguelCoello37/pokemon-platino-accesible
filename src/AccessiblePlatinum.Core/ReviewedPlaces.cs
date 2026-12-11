using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The places whose names were reviewed one by one (plan core/st-19, D2): what a door leads to
/// seen from outside, and the rooms on the same floor. A
/// map is named by its number, as in pret/pokeplatinum's generated/map_headers.txt (commit 79f40c4).
/// </summary>
public static class ReviewedPlaces
{
    private const uint PoketchCompany1F = 8;
    private const uint JubilifeTv1F = 11;
    private const uint JubilifeTvGallery = 15;
    private const uint JubilifeTvGlobalRankingRoom = 16;
    private const uint JubilifeTvGroupRankingRoom = 17;
    private const uint JubilifeCitySouthHouse1F = 19;
    private const uint JubilifeCityCondominiums1F = 24;
    private const uint GlobalTerminal1F = 28;
    private const uint TrainersSchool = 29;
    private const uint JubilifeCitySouthwestHouse1F = 30;
    private const uint EternaForest = 203;
    private const uint RavagedPath = 254;
    private const uint FloaromaMeadow = 256;
    private const uint OreburghGate1F = 258;
    private const uint FullmoonIslandForest = 261;
    private const uint SendoffSpring = 267;
    private const uint LakeVerityLowWater = 311;
    private const uint LakeVerity = 312;
    private const uint VerityCavern = 313;
    private const uint LakeValorDrained = 314;
    private const uint LakeValor = 315;
    private const uint LakeAcuityLowWater = 317;
    private const uint LakeAcuity = 318;
    private const uint NewmoonIslandForest = 321;
    private const uint TwinleafTownRivalHouse1F = 412;
    private const uint TwinleafTownPlayerHouse1F = 414;
    private const uint TwinleafTownNortheastHouse = 416;
    private const uint TwinleafTownSouthwestHouse = 417;
    private const uint SandgemTownPokemonResearchLab = 422;
    private const uint SandgemTownCounterpartHouse1F = 423;
    private const uint SandgemTownHouse = 425;
    private const uint PokemonLeagueHallOfFame = 187;
    private const uint UnionRoom = 466;

    // Seen from outside: the map the door leads to.
    private static readonly Dictionary<uint, PlaceNameId> Destinations = new()
    {
        [TwinleafTownPlayerHouse1F] = PlaceNameId.YourHouse,
        [TwinleafTownRivalHouse1F] = PlaceNameId.RivalsHouse,
        [TwinleafTownNortheastHouse] = PlaceNameId.House,
        [TwinleafTownSouthwestHouse] = PlaceNameId.House,
        [SandgemTownPokemonResearchLab] = PlaceNameId.PokemonResearchLab,
        [SandgemTownCounterpartHouse1F] = PlaceNameId.AssistantsHouse,
        [SandgemTownHouse] = PlaceNameId.House,
        [JubilifeCityCondominiums1F] = PlaceNameId.JubilifeCondominiums,
        [GlobalTerminal1F] = PlaceNameId.GlobalTerminal,
        [JubilifeTv1F] = PlaceNameId.JubilifeTv,
        [JubilifeCitySouthHouse1F] = PlaceNameId.House,
        [JubilifeCitySouthwestHouse1F] = PlaceNameId.House,
        [PoketchCompany1F] = PlaceNameId.PoketchCompany,
        [TrainersSchool] = PlaceNameId.TrainersSchool,
        [LakeVerity] = PlaceNameId.LakeVerity,
        [LakeVerityLowWater] = PlaceNameId.LakeVerity,
        [VerityCavern] = PlaceNameId.VerityCavern,
        [RavagedPath] = PlaceNameId.RavagedPath,
        [OreburghGate1F] = PlaceNameId.OreburghGate,
        [EternaForest] = PlaceNameId.EternaForest,
        [FloaromaMeadow] = PlaceNameId.FloaromaMeadow,
        [LakeValor] = PlaceNameId.LakeValor,
        [LakeValorDrained] = PlaceNameId.LakeValor,
        [LakeAcuity] = PlaceNameId.LakeAcuity,
        [LakeAcuityLowWater] = PlaceNameId.LakeAcuity,
        [FullmoonIslandForest] = PlaceNameId.FullmoonIsland,
        [NewmoonIslandForest] = PlaceNameId.NewmoonIsland,
        [SendoffSpring] = PlaceNameId.SendoffSpring,

        // Beyond Jubilife City (ST-46), by map number with its name in generated/map_headers.txt.
        [31] = PlaceNameId.House, // UNUSED_JUBILIFE_CITY_HOUSE_3
        [32] = PlaceNameId.House, // UNUSED_JUBILIFE_CITY_HOUSE_4
        [35] = PlaceNameId.PokemonGym, // CANALAVE_CITY_GYM
        [38] = PlaceNameId.CanalaveLibrary, // CANALAVE_LIBRARY_1F
        [41] = PlaceNameId.House, // CANALAVE_CITY_SOUTHEAST_HOUSE
        [42] = PlaceNameId.House, // CANALAVE_CITY_EAST_HOUSE
        [43] = PlaceNameId.HarborInn, // CANALAVE_CITY_HARBOR_INN
        [44] = PlaceNameId.SailorEldritchsHouse, // CANALAVE_CITY_SAILOR_ELDRITCH_HOUSE
        [47] = PlaceNameId.PokemonGym, // OREBURGH_CITY_GYM
        [50] = PlaceNameId.House, // OREBURGH_CITY_NORTHWEST_HOUSE_1F
        [54] = PlaceNameId.House, // OREBURGH_CITY_NORTH_HOUSE_1F
        [58] = PlaceNameId.House, // OREBURGH_CITY_MIDDLE_HOUSE
        [59] = PlaceNameId.MiningMuseum, // MINING_MUSEUM
        [60] = PlaceNameId.House, // OREBURGH_CITY_WEST_HOUSE
        [61] = PlaceNameId.House, // OREBURGH_CITY_EAST_HOUSE_1F
        [64] = PlaceNameId.House, // OREBURGH_CITY_SOUTH_HOUSE
        [67] = PlaceNameId.PokemonGym, // ETERNA_CITY_GYM
        [71] = PlaceNameId.CycleShop, // CYCLE_SHOP
        [72] = PlaceNameId.GalacticBuilding, // TEAM_GALACTIC_ETERNA_BUILDING_1F
        [76] = PlaceNameId.EternaCondominiums, // ETERNA_CITY_CONDOMINIUMS_1F
        [81] = PlaceNameId.HerbShop, // ETERNA_CITY_HERB_SHOP
        [82] = PlaceNameId.House, // ETERNA_CITY_SOUTH_HOUSE
        [83] = PlaceNameId.House, // ETERNA_CITY_EAST_HOUSE
        [84] = PlaceNameId.UndergroundMansHouse, // ETERNA_CITY_UNDERGROUND_MAN_HOUSE
        [88] = PlaceNameId.PokemonGym, // HEARTHOME_CITY_GYM_ENTRANCE_ROOM
        [103] = PlaceNameId.House, // HEARTHOME_CITY_SOUTHEAST_HOUSE_1F
        [106] = PlaceNameId.PokemonFanClub, // HEARTHOME_CITY_POKEMON_FAN_CLUB
        [112] = PlaceNameId.House, // HEARTHOME_CITY_NORTHEAST_HOUSE_1F
        [115] = PlaceNameId.House, // HEARTHOME_CITY_NORTHWEST_HOUSE
        [116] = PlaceNameId.PoffinHouse, // POFFIN_HOUSE
        [117] = PlaceNameId.ContestHall, // CONTEST_HALL_LOBBY
        [119] = PlaceNameId.ForeignBuilding, // FOREIGN_BUILDING
        [122] = PlaceNameId.PokemonGym, // PASTORIA_CITY_GYM
        [127] = PlaceNameId.House, // PASTORIA_CITY_SOUTHWEST_HOUSE
        [128] = PlaceNameId.House, // PASTORIA_CITY_MIDDLE_HOUSE
        [129] = PlaceNameId.House, // PASTORIA_CITY_EAST_HOUSE
        [130] = PlaceNameId.House, // PASTORIA_CITY_NORTH_HOUSE
        [131] = PlaceNameId.House, // PASTORIA_CITY_NORTHEAST_HOUSE
        [133] = PlaceNameId.PokemonGym, // VEILSTONE_CITY_GYM
        [136] = PlaceNameId.GameCorner, // GAME_CORNER
        [137] = PlaceNameId.DepartmentStore, // VEILSTONE_STORE_1F
        [143] = PlaceNameId.GalacticWarehouse, // VEILSTONE_CITY_GALACTIC_WAREHOUSE
        [144] = PlaceNameId.PrizeExchange, // VEILSTONE_CITY_PRIZE_EXCHANGE
        [145] = PlaceNameId.House, // VEILSTONE_CITY_SOUTHEAST_HOUSE
        [146] = PlaceNameId.House, // VEILSTONE_CITY_NORTHWEST_HOUSE
        [147] = PlaceNameId.House, // VEILSTONE_CITY_NORTHEAST_HOUSE
        [148] = PlaceNameId.House, // VEILSTONE_CITY_SOUTHWEST_HOUSE
        [154] = PlaceNameId.PokemonGym, // SUNYSHORE_CITY_GYM_ROOM_1
        [157] = PlaceNameId.SunyshoreMarket, // SUNYSHORE_MARKET
        [158] = PlaceNameId.JuliasHouse, // SUNYSHORE_CITY_NORTHEAST_HOUSE
        [159] = PlaceNameId.House, // SUNYSHORE_CITY_WEST_HOUSE
        [160] = PlaceNameId.House, // SUNYSHORE_CITY_NORTHWEST_HOUSE
        [161] = PlaceNameId.House, // UNUSED_SUNYSHORE_CITY_HOUSE_1
        [162] = PlaceNameId.House, // UNUSED_SUNYSHORE_CITY_HOUSE_2
        [163] = PlaceNameId.House, // SUNYSHORE_CITY_EAST_HOUSE
        [167] = PlaceNameId.PokemonGym, // SNOWPOINT_CITY_GYM
        [170] = PlaceNameId.House, // SNOWPOINT_CITY_WEST_HOUSE
        [171] = PlaceNameId.House, // SNOWPOINT_CITY_EAST_HOUSE
        [192] = PlaceNameId.Building, // UNUSED_BATTLE_PARK_GATE_TO_FIGHT_AREA
        [194] = PlaceNameId.House, // FIGHT_AREA_MIDDLE_HOUSE
        [195] = PlaceNameId.House, // FIGHT_AREA_SOUTH_HOUSE
        [198] = PlaceNameId.OreburghMine, // OREBURGH_MINE_B1F
        [201] = PlaceNameId.ValleyWindworks, // VALLEY_WINDWORKS_BUILDING
        [205] = PlaceNameId.FuegoIronworks, // FUEGO_IRONWORKS_BUILDING
        [207] = PlaceNameId.MountCoronet, // MT_CORONET_1F_SOUTH
        [208] = PlaceNameId.MountCoronet, // MT_CORONET_2F
        [209] = PlaceNameId.MountCoronet, // MT_CORONET_3F
        [212] = PlaceNameId.MountCoronet, // MT_CORONET_4F_ROOMS_1_AND_2
        [213] = PlaceNameId.MountCoronet, // MT_CORONET_4F_ROOM_3
        [215] = PlaceNameId.MountCoronet, // MT_CORONET_6F
        [216] = PlaceNameId.MountCoronet, // MT_CORONET_1F_TUNNEL_ROOM
        [217] = PlaceNameId.MountCoronet, // MT_CORONET_1F_NORTH_ROOM_2
        [218] = PlaceNameId.MountCoronet, // MT_CORONET_1F_NORTH_ROOM_1
        [225] = PlaceNameId.SolaceonRuins, // SOLACEON_RUINS_MANIAC_TUNNEL_ROOM
        [226] = PlaceNameId.SolaceonRuins, // SOLACEON_RUINS_ROOM_1
        [244] = PlaceNameId.VictoryRoad, // VICTORY_ROAD_1F
        [249] = PlaceNameId.VictoryRoad, // VICTORY_ROAD_1F_ROOM_3
        [257] = PlaceNameId.House, // FLOAROMA_MEADOW_HOUSE
        [263] = PlaceNameId.StarkMountain, // STARK_MOUNTAIN_ROOM_1
        [268] = PlaceNameId.TurnbackCave, // TURNBACK_CAVE_ENTRANCE
        [278] = PlaceNameId.SnowpointTemple, // SNOWPOINT_TEMPLE_1F
        [284] = PlaceNameId.WaywardCave, // WAYWARD_CAVE_1F
        [286] = PlaceNameId.RuinManiacCave, // RUIN_MANIAC_CAVE_SHORT
        [289] = PlaceNameId.IronIsland, // IRON_ISLAND_1F
        [294] = PlaceNameId.IronIsland, // IRON_ISLAND_B3F
        [295] = PlaceNameId.OldChateau, // OLD_CHATEAU
        [305] = PlaceNameId.GalacticBuilding, // GALACTIC_HQ_1F
        [316] = PlaceNameId.ValorCavern, // VALOR_CAVERN
        [319] = PlaceNameId.AcuityCavern, // ACUITY_CAVERN
        [323] = PlaceNameId.ExchangeServiceCorner, // UNUSED_BATTLE_PARK_EXCHANGE_SERVICE_CORNER
        [326] = PlaceNameId.BattleTower, // BATTLE_TOWER
        [337] = PlaceNameId.SevenStarsRestaurant, // RESTAURANT
        [338] = PlaceNameId.House, // GRAND_LAKE_VALOR_LAKEFRONT_EAST_HOUSE
        [339] = PlaceNameId.House, // GRAND_LAKE_VALOR_LAKEFRONT_WEST_HOUSE
        [348] = PlaceNameId.House, // ROUTE_205_HOUSE
        [355] = PlaceNameId.BerryMastersHouse, // ROUTE_208_HOUSE
        [357] = PlaceNameId.LostTower, // ROUTE_209_LOST_TOWER_1F
        [364] = PlaceNameId.GrandmaWilmasHouse, // ROUTE_210_GRANDMA_WILMA_HOUSE
        [368] = PlaceNameId.PokemonMansion, // POKEMON_MANSION
        [372] = PlaceNameId.House, // ROUTE_212_HOUSE
        [375] = PlaceNameId.FootstepsHouse, // FOOTSTEP_HOUSE
        [376] = PlaceNameId.HotelGrandLake, // GRAND_LAKE_ROUTE_213_LOBBY
        [377] = PlaceNameId.House, // GRAND_LAKE_ROUTE_213_EAST_HOUSE
        [378] = PlaceNameId.House, // GRAND_LAKE_ROUTE_213_NORTHWEST_HOUSE
        [379] = PlaceNameId.House, // GRAND_LAKE_ROUTE_213_NORTHEAST_HOUSE
        [384] = PlaceNameId.SnowboundLodge, // ROUTE_216_HOUSE
        [386] = PlaceNameId.House, // ROUTE_217_WEST_HOUSE
        [387] = PlaceNameId.House, // ROUTE_217_NORTHEAST_HOUSE
        [394] = PlaceNameId.House, // ROUTE_221_HOUSE
        [396] = PlaceNameId.PikachuFanClub, // ROUTE_222_WEST_HOUSE
        [397] = PlaceNameId.SizeContest, // ROUTE_222_EAST_HOUSE
        [430] = PlaceNameId.FlowerShop, // FLOWER_SHOP
        [431] = PlaceNameId.House, // FLOAROMA_TOWN_SOUTHEAST_HOUSE
        [432] = PlaceNameId.House, // FLOAROMA_TOWN_MIDDLE_HOUSE
        [437] = PlaceNameId.DayCare, // POKEMON_DAY_CARE
        [438] = PlaceNameId.House, // SOLACEON_TOWN_NORTHEAST_HOUSE
        [439] = PlaceNameId.NewsPress, // SOLACEON_TOWN_POKEMON_NEWS_PRESS
        [440] = PlaceNameId.House, // SOLACEON_TOWN_NORTH_HOUSE
        [441] = PlaceNameId.House, // SOLACEON_TOWN_EAST_HOUSE
        [445] = PlaceNameId.House, // CELESTIC_TOWN_NORTH_HOUSE
        [446] = PlaceNameId.House, // CELESTIC_TOWN_NORTHWEST_HOUSE
        [447] = PlaceNameId.House, // CELESTIC_TOWN_NORTHEAST_HOUSE
        [448] = PlaceNameId.House, // CELESTIC_TOWN_SOUTHWEST_HOUSE
        [449] = PlaceNameId.Cave, // CELESTIC_TOWN_CAVE
        [454] = PlaceNameId.Battleground, // BATTLEGROUND
        [455] = PlaceNameId.House, // SURVIVAL_AREA_SOUTH_HOUSE
        [456] = PlaceNameId.House, // SURVIVAL_AREA_NORTH_HOUSE
        [461] = PlaceNameId.RibbonSyndicate, // RESORT_AREA_RIBBON_SYNDICATE_1F
        [464] = PlaceNameId.Villa, // VILLA
        [465] = PlaceNameId.House, // RESORT_AREA_HOUSE
        [491] = PlaceNameId.House, // CANALAVE_CITY_WEST_HOUSE
        [492] = PlaceNameId.CafeCabin, // CAFE
        [498] = PlaceNameId.House, // ROUTE_225_HOUSE
        [499] = PlaceNameId.House, // ROUTE_226_HOUSE
        [500] = PlaceNameId.House, // ROUTE_227_HOUSE
        [502] = PlaceNameId.House, // ROUTE_228_NORTH_HOUSE
        [503] = PlaceNameId.House, // ROUTE_228_SOUTH_HOUSE
        [512] = PlaceNameId.RuinManiacCave, // RUIN_MANIAC_CAVE_LONG
        [513] = PlaceNameId.ManiacTunnel, // MANIAC_TUNNEL
        [514] = PlaceNameId.House, // IRON_ISLAND_HOUSE
        [516] = PlaceNameId.VistaLighthouse, // VISTA_LIGHTHOUSE_ELEVATOR
        [562] = PlaceNameId.BattleFactory, // BATTLE_FACTORY
        [563] = PlaceNameId.BattleHall, // BATTLE_HALL
        [564] = PlaceNameId.BattleCastle, // BATTLE_CASTLE
        [565] = PlaceNameId.BattleArcade, // BATTLE_ARCADE
        [591] = PlaceNameId.RockPeakRuins, // ROUTE_228_ROCK_PEAK_RUINS
        [592] = PlaceNameId.RockPeakRuins, // ROCK_PEAK_RUINS
    };

    // A room on the same floor: its name, and the way back from it.
    private static readonly Dictionary<uint, (PlaceNameId Name, DoorName WayBack)> Rooms = new()
    {
        [JubilifeTvGallery] = (PlaceNameId.Gallery, DoorName.Exit(PlaceNameId.JubilifeTv)),
        [JubilifeTvGroupRankingRoom] = (PlaceNameId.GroupRankingRoom, DoorName.Exit(PlaceNameId.JubilifeTv)),
        [JubilifeTvGlobalRankingRoom] = (PlaceNameId.GlobalRankingRoom, DoorName.Exit(PlaceNameId.JubilifeTv)),
        [UnionRoom] = (PlaceNameId.UnionRoom, DoorName.Exit(PlaceNameId.PokemonCenter)),
        [PokemonLeagueHallOfFame] = (PlaceNameId.HallOfFame, PlaceNameId.Door),
    };

    /// <summary>The reviewed name of what a door leads to, seen from outside; null when it has none.</summary>
    public static PlaceNameId? Of(uint destination) => Destinations.TryGetValue(destination, out var name) ? name : null;

    /// <summary>The name of a room on the same floor as the door that leads to it; null when the map isn't one.</summary>
    public static PlaceNameId? Room(uint map) => Rooms.TryGetValue(map, out var room) ? room.Name : null;

    /// <summary>The way back from a room on the same floor; null when the map isn't one.</summary>
    public static DoorName? WayBackFrom(uint map) => Rooms.TryGetValue(map, out var room) ? room.WayBack : null;
}
