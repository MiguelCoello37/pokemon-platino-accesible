namespace AccessiblePlatinum.Core;

/// <summary>
/// What each map of the game is, and its floor, by its number: the game keeps
/// neither (plan core/st-19, D1). Made from the names and types of
/// pret/pokeplatinum's maps (commit 79f40c4: generated/map_headers.txt and each
/// res/field/maps/*/header.json), in the order of their numbers, then read by eye:
/// the entries marked "by hand" go against the map's type. A natural area is a
/// forest, lake, meadow or spring entered through a door. The floor comes from the
/// map's name (1F, 2F, B1F); a map without one in its name has none.
/// </summary>
public static class MapKinds
{
    private static readonly KnownMap Unknown = new(MapKind.None);

    private static readonly KnownMap[] Maps =
    {
        new KnownMap(MapKind.Outdoors), // 0 EVERYWHERE
        new KnownMap(MapKind.None), // 1 NOTHING
        new KnownMap(MapKind.None), // 2 UNDERGROUND
        new KnownMap(MapKind.Outdoors), // 3 JUBILIFE_CITY
        new KnownMap(MapKind.PokeMart), // 4 JUBILIFE_CITY_MART
        new KnownMap(MapKind.Building), // 5 UNUSED_JUBILIFE_CITY_HOUSE_1
        new KnownMap(MapKind.PokemonCenter, 1), // 6 JUBILIFE_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 7 JUBILIFE_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 8 POKETCH_CO_1F
        new KnownMap(MapKind.Building, 2), // 9 POKETCH_CO_2F
        new KnownMap(MapKind.Building, 3), // 10 POKETCH_CO_3F
        new KnownMap(MapKind.Building, 1), // 11 JUBILIFE_TV_1F
        new KnownMap(MapKind.Building, 2), // 12 JUBILIFE_TV_2F
        new KnownMap(MapKind.Building, 3), // 13 JUBILIFE_TV_3F
        new KnownMap(MapKind.Building, 4), // 14 JUBILIFE_TV_4F
        new KnownMap(MapKind.Building, 2), // 15 JUBILIFE_TV_2F_GALLERY
        new KnownMap(MapKind.Building, 3), // 16 JUBILIFE_TV_3F_GLOBAL_RANKING_ROOM
        new KnownMap(MapKind.Building, 3), // 17 JUBILIFE_TV_3F_GROUP_RANKING_ROOM
        new KnownMap(MapKind.Lift), // 18 JUBILIFE_TV_ELEVATOR
        new KnownMap(MapKind.Building, 1), // 19 JUBILIFE_CITY_SOUTH_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 20 JUBILIFE_CITY_SOUTH_HOUSE_2F
        new KnownMap(MapKind.Building, 3), // 21 UNUSED_JUBILIFE_CITY_SOUTH_HOUSE_3F
        new KnownMap(MapKind.Building, 4), // 22 UNUSED_JUBILIFE_CITY_SOUTH_HOUSE_4F
        new KnownMap(MapKind.Building), // 23 UNUSED_JUBILIFE_CITY_HOUSE_2
        new KnownMap(MapKind.Building, 1), // 24 JUBILIFE_CITY_CONDOMINIUMS_1F
        new KnownMap(MapKind.Building, 2), // 25 JUBILIFE_CITY_CONDOMINIUMS_2F
        new KnownMap(MapKind.Building, 3), // 26 UNUSED_JUBILIFE_CITY_CONDOMINIUMS_3F
        new KnownMap(MapKind.Building, 4), // 27 UNUSED_JUBILIFE_CITY_CONDOMINIUMS_4F
        new KnownMap(MapKind.Building, 1), // 28 GLOBAL_TERMINAL_1F
        new KnownMap(MapKind.Building), // 29 TRAINERS_SCHOOL
        new KnownMap(MapKind.Building, 1), // 30 JUBILIFE_CITY_SOUTHWEST_HOUSE_1F
        new KnownMap(MapKind.Building), // 31 UNUSED_JUBILIFE_CITY_HOUSE_3
        new KnownMap(MapKind.Building), // 32 UNUSED_JUBILIFE_CITY_HOUSE_4
        new KnownMap(MapKind.Outdoors), // 33 CANALAVE_CITY
        new KnownMap(MapKind.PokeMart), // 34 CANALAVE_CITY_MART
        new KnownMap(MapKind.Building), // 35 CANALAVE_CITY_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 36 CANALAVE_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 37 CANALAVE_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 38 CANALAVE_LIBRARY_1F
        new KnownMap(MapKind.Building, 2), // 39 CANALAVE_LIBRARY_2F
        new KnownMap(MapKind.Building, 3), // 40 CANALAVE_LIBRARY_3F
        new KnownMap(MapKind.Building), // 41 CANALAVE_CITY_SOUTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 42 CANALAVE_CITY_EAST_HOUSE
        new KnownMap(MapKind.Building), // 43 CANALAVE_CITY_HARBOR_INN
        new KnownMap(MapKind.Building), // 44 CANALAVE_CITY_SAILOR_ELDRITCH_HOUSE
        new KnownMap(MapKind.Outdoors), // 45 OREBURGH_CITY
        new KnownMap(MapKind.PokeMart), // 46 OREBURGH_CITY_MART
        new KnownMap(MapKind.Building), // 47 OREBURGH_CITY_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 48 OREBURGH_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 49 OREBURGH_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 50 OREBURGH_CITY_NORTHWEST_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 51 OREBURGH_CITY_NORTHWEST_HOUSE_2F
        new KnownMap(MapKind.Building, 3), // 52 UNUSED_OREBURGH_CITY_NORTHWEST_HOUSE_3F
        new KnownMap(MapKind.Building, 4), // 53 UNUSED_OREBURGH_CITY_NORTHWEST_HOUSE_4F
        new KnownMap(MapKind.Building, 1), // 54 OREBURGH_CITY_NORTH_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 55 OREBURGH_CITY_NORTH_HOUSE_2F
        new KnownMap(MapKind.Building, 3), // 56 UNUSED_OREBURGH_CITY_NORTH_HOUSE_3F
        new KnownMap(MapKind.Building, 4), // 57 UNUSED_OREBURGH_CITY_NORTH_HOUSE_4F
        new KnownMap(MapKind.Building), // 58 OREBURGH_CITY_MIDDLE_HOUSE
        new KnownMap(MapKind.Building), // 59 MINING_MUSEUM
        new KnownMap(MapKind.Building), // 60 OREBURGH_CITY_WEST_HOUSE
        new KnownMap(MapKind.Building, 1), // 61 OREBURGH_CITY_EAST_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 62 OREBURGH_CITY_EAST_HOUSE_2F
        new KnownMap(MapKind.Building, 3), // 63 UNUSED_OREBURGH_CITY_EAST_HOUSE_3F
        new KnownMap(MapKind.Building), // 64 OREBURGH_CITY_SOUTH_HOUSE
        new KnownMap(MapKind.Outdoors), // 65 ETERNA_CITY
        new KnownMap(MapKind.PokeMart), // 66 ETERNA_CITY_MART
        new KnownMap(MapKind.Building), // 67 ETERNA_CITY_GYM
        new KnownMap(MapKind.Building), // 68 ETERNA_CITY_DP_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 69 ETERNA_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 70 ETERNA_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building), // 71 CYCLE_SHOP
        new KnownMap(MapKind.Building, 1), // 72 TEAM_GALACTIC_ETERNA_BUILDING_1F
        new KnownMap(MapKind.Building, 2), // 73 TEAM_GALACTIC_ETERNA_BUILDING_2F
        new KnownMap(MapKind.Building, 3), // 74 TEAM_GALACTIC_ETERNA_BUILDING_3F
        new KnownMap(MapKind.Building, 4), // 75 TEAM_GALACTIC_ETERNA_BUILDING_4F
        new KnownMap(MapKind.Building, 1), // 76 ETERNA_CITY_CONDOMINIUMS_1F
        new KnownMap(MapKind.Building, 2), // 77 ETERNA_CITY_CONDOMINIUMS_2F
        new KnownMap(MapKind.Building, 3), // 78 ETERNA_CITY_CONDOMINIUMS_3F
        new KnownMap(MapKind.Building, 4), // 79 UNUSED_ETERNA_CITY_CONDOMINIUMS_4F
        new KnownMap(MapKind.Building), // 80 ROUTE_206_CYCLING_ROAD_NORTH_GATE
        new KnownMap(MapKind.Building), // 81 ETERNA_CITY_HERB_SHOP
        new KnownMap(MapKind.Building), // 82 ETERNA_CITY_SOUTH_HOUSE
        new KnownMap(MapKind.Building), // 83 ETERNA_CITY_EAST_HOUSE
        new KnownMap(MapKind.Building), // 84 ETERNA_CITY_UNDERGROUND_MAN_HOUSE
        new KnownMap(MapKind.Building), // 85 UNUSED_ETERNA_CITY_HOUSE
        new KnownMap(MapKind.Outdoors), // 86 HEARTHOME_CITY
        new KnownMap(MapKind.PokeMart), // 87 HEARTHOME_CITY_MART
        new KnownMap(MapKind.Building), // 88 HEARTHOME_CITY_GYM_ENTRANCE_ROOM
        new KnownMap(MapKind.Building), // 89 HEARTHOME_CITY_GYM_TRAINER_ROOM_1
        new KnownMap(MapKind.Building), // 90 HEARTHOME_CITY_GYM_TRAINER_ROOM_2
        new KnownMap(MapKind.Building), // 91 HEARTHOME_CITY_GYM_LEADER_ROOM
        new KnownMap(MapKind.Building), // 92 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_1
        new KnownMap(MapKind.Lift), // 93 HEARTHOME_CITY_DP_GYM_ELEVATOR_ROOM_1
        new KnownMap(MapKind.Building), // 94 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_2
        new KnownMap(MapKind.Lift), // 95 HEARTHOME_CITY_DP_GYM_ELEVATOR_ROOM_2
        new KnownMap(MapKind.Building), // 96 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_3
        new KnownMap(MapKind.Building), // 97 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_4
        new KnownMap(MapKind.Building), // 98 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_5
        new KnownMap(MapKind.Building), // 99 HEARTHOME_CITY_DP_GYM_TRAINER_ROOM_6
        new KnownMap(MapKind.Building), // 100 HEARTHOME_CITY_DP_GYM_LEADER_ROOM
        new KnownMap(MapKind.PokemonCenter, 1), // 101 HEARTHOME_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 102 HEARTHOME_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 103 HEARTHOME_CITY_SOUTHEAST_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 104 HEARTHOME_CITY_SOUTHEAST_HOUSE_2F
        new KnownMap(MapKind.Lift), // 105 HEARTHOME_CITY_SOUTHEAST_HOUSE_ELEVATOR
        new KnownMap(MapKind.Building), // 106 HEARTHOME_CITY_POKEMON_FAN_CLUB
        new KnownMap(MapKind.Building), // 107 HEARTHOME_CITY_WEST_GATE_TO_AMITY_SQUARE
        new KnownMap(MapKind.Building), // 108 HEARTHOME_CITY_EAST_GATE_TO_AMITY_SQUARE
        new KnownMap(MapKind.Building), // 109 ROUTE_208_GATE_TO_HEARTHOME_CITY
        new KnownMap(MapKind.Building), // 110 ROUTE_209_GATE_TO_HEARTHOME_CITY
        new KnownMap(MapKind.Building), // 111 ROUTE_212_GATE_TO_HEARTHOME_CITY
        new KnownMap(MapKind.Building, 1), // 112 HEARTHOME_CITY_NORTHEAST_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 113 HEARTHOME_CITY_NORTHEAST_HOUSE_2F
        new KnownMap(MapKind.Lift), // 114 HEARTHOME_CITY_NORTHEAST_HOUSE_ELEVATOR
        new KnownMap(MapKind.Building), // 115 HEARTHOME_CITY_NORTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 116 POFFIN_HOUSE
        new KnownMap(MapKind.Building), // 117 CONTEST_HALL_LOBBY
        new KnownMap(MapKind.Building), // 118 CONTEST_HALL_STAGE_ONGOING_CONTEST
        new KnownMap(MapKind.Building), // 119 FOREIGN_BUILDING
        new KnownMap(MapKind.Outdoors), // 120 PASTORIA_CITY
        new KnownMap(MapKind.PokeMart), // 121 PASTORIA_CITY_MART
        new KnownMap(MapKind.Building), // 122 PASTORIA_CITY_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 123 PASTORIA_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 124 PASTORIA_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 125 PASTORIA_CITY_OBSERVATORY_GATE_1F
        new KnownMap(MapKind.Building, 2), // 126 PASTORIA_CITY_OBSERVATORY_GATE_2F
        new KnownMap(MapKind.Building), // 127 PASTORIA_CITY_SOUTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 128 PASTORIA_CITY_MIDDLE_HOUSE
        new KnownMap(MapKind.Building), // 129 PASTORIA_CITY_EAST_HOUSE
        new KnownMap(MapKind.Building), // 130 PASTORIA_CITY_NORTH_HOUSE
        new KnownMap(MapKind.Building), // 131 PASTORIA_CITY_NORTHEAST_HOUSE
        new KnownMap(MapKind.Outdoors), // 132 VEILSTONE_CITY
        new KnownMap(MapKind.Building), // 133 VEILSTONE_CITY_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 134 VEILSTONE_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 135 VEILSTONE_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building), // 136 GAME_CORNER
        new KnownMap(MapKind.Building, 1), // 137 VEILSTONE_STORE_1F
        new KnownMap(MapKind.Building, 2), // 138 VEILSTONE_STORE_2F
        new KnownMap(MapKind.Building, 3), // 139 VEILSTONE_STORE_3F
        new KnownMap(MapKind.Building, 4), // 140 VEILSTONE_STORE_4F
        new KnownMap(MapKind.Building, 5), // 141 VEILSTONE_STORE_5F
        new KnownMap(MapKind.Lift), // 142 VEILSTONE_STORE_ELEVATOR
        new KnownMap(MapKind.Building, 1), // 143 VEILSTONE_CITY_GALACTIC_WAREHOUSE, floor by hand
        new KnownMap(MapKind.Building), // 144 VEILSTONE_CITY_PRIZE_EXCHANGE
        new KnownMap(MapKind.Building), // 145 VEILSTONE_CITY_SOUTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 146 VEILSTONE_CITY_NORTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 147 VEILSTONE_CITY_NORTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 148 VEILSTONE_CITY_SOUTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 149 ROUTE_215_GATE_TO_VEILSTONE_CITY
        new KnownMap(MapKind.Outdoors), // 150 SUNYSHORE_CITY
        new KnownMap(MapKind.PokemonCenter, 1), // 151 SUNYSHORE_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 152 SUNYSHORE_CITY_POKECENTER_2F
        new KnownMap(MapKind.PokeMart), // 153 SUNYSHORE_CITY_MART
        new KnownMap(MapKind.Building), // 154 SUNYSHORE_CITY_GYM_ROOM_1
        new KnownMap(MapKind.Building), // 155 SUNYSHORE_CITY_GYM_ROOM_2
        new KnownMap(MapKind.Building), // 156 SUNYSHORE_CITY_GYM_ROOM_3
        new KnownMap(MapKind.Building), // 157 SUNYSHORE_MARKET
        new KnownMap(MapKind.Building), // 158 SUNYSHORE_CITY_NORTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 159 SUNYSHORE_CITY_WEST_HOUSE
        new KnownMap(MapKind.Building), // 160 SUNYSHORE_CITY_NORTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 161 UNUSED_SUNYSHORE_CITY_HOUSE_1
        new KnownMap(MapKind.Building), // 162 UNUSED_SUNYSHORE_CITY_HOUSE_2
        new KnownMap(MapKind.Building), // 163 SUNYSHORE_CITY_EAST_HOUSE
        new KnownMap(MapKind.Building), // 164 VISTA_LIGHTHOUSE
        new KnownMap(MapKind.Outdoors), // 165 SNOWPOINT_CITY
        new KnownMap(MapKind.PokeMart), // 166 SNOWPOINT_CITY_MART
        new KnownMap(MapKind.Building), // 167 SNOWPOINT_CITY_GYM
        new KnownMap(MapKind.PokemonCenter, 1), // 168 SNOWPOINT_CITY_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 169 SNOWPOINT_CITY_POKECENTER_2F
        new KnownMap(MapKind.Building), // 170 SNOWPOINT_CITY_WEST_HOUSE
        new KnownMap(MapKind.Building), // 171 SNOWPOINT_CITY_EAST_HOUSE
        new KnownMap(MapKind.Outdoors), // 172 POKEMON_LEAGUE
        new KnownMap(MapKind.PokemonCenter, 1), // 173 POKEMON_LEAGUE_SOUTH_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 174 POKEMON_LEAGUE_SOUTH_POKECENTER_2F
        new KnownMap(MapKind.PokemonCenter, 1), // 175 POKEMON_LEAGUE_NORTH_POKECENTER_1F
        new KnownMap(MapKind.Lift), // 176 POKEMON_LEAGUE_ELEVATOR_TO_AARON_ROOM
        new KnownMap(MapKind.Building), // 177 POKEMON_LEAGUE_AARON_ROOM
        new KnownMap(MapKind.Lift), // 178 POKEMON_LEAGUE_ELEVATOR_TO_BERTHA_ROOM
        new KnownMap(MapKind.Building), // 179 POKEMON_LEAGUE_BERTHA_ROOM
        new KnownMap(MapKind.Lift), // 180 POKEMON_LEAGUE_ELEVATOR_TO_FLINT_ROOM
        new KnownMap(MapKind.Building), // 181 POKEMON_LEAGUE_FLINT_ROOM
        new KnownMap(MapKind.Lift), // 182 POKEMON_LEAGUE_ELEVATOR_TO_LUCIAN_ROOM
        new KnownMap(MapKind.Building), // 183 POKEMON_LEAGUE_LUCIAN_ROOM
        new KnownMap(MapKind.Lift), // 184 POKEMON_LEAGUE_ELEVATOR_TO_CHAMPION_ROOM
        new KnownMap(MapKind.Building), // 185 POKEMON_LEAGUE_CHAMPION_ROOM
        new KnownMap(MapKind.Building), // 186 POKEMON_LEAGUE_HALLWAY_TO_HALL_OF_FAME
        new KnownMap(MapKind.Building), // 187 POKEMON_LEAGUE_HALL_OF_FAME
        new KnownMap(MapKind.Outdoors), // 188 FIGHT_AREA
        new KnownMap(MapKind.PokemonCenter, 1), // 189 FIGHT_AREA_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 190 FIGHT_AREA_POKECENTER_2F
        new KnownMap(MapKind.PokeMart), // 191 FIGHT_AREA_MART
        new KnownMap(MapKind.Building), // 192 UNUSED_BATTLE_PARK_GATE_TO_FIGHT_AREA
        new KnownMap(MapKind.Building), // 193 ROUTE_225_GATE_TO_FIGHT_AREA
        new KnownMap(MapKind.Building), // 194 FIGHT_AREA_MIDDLE_HOUSE
        new KnownMap(MapKind.Building), // 195 FIGHT_AREA_SOUTH_HOUSE
        new KnownMap(MapKind.Building), // 196 UNUSED_FIGHT_AREA_HOUSE
        new KnownMap(MapKind.Cave), // 197 UNKNOWN_197
        new KnownMap(MapKind.Cave, -1), // 198 OREBURGH_MINE_B1F
        new KnownMap(MapKind.Cave, -2), // 199 OREBURGH_MINE_B2F
        new KnownMap(MapKind.Outdoors), // 200 VALLEY_WINDWORKS_OUTSIDE
        new KnownMap(MapKind.Building), // 201 VALLEY_WINDWORKS_BUILDING, by hand
        new KnownMap(MapKind.Outdoors), // 202 ETERNA_FOREST_OUTSIDE
        new KnownMap(MapKind.NaturalArea), // 203 ETERNA_FOREST
        new KnownMap(MapKind.Outdoors), // 204 FUEGO_IRONWORKS_OUTSIDE
        new KnownMap(MapKind.Building), // 205 FUEGO_IRONWORKS_BUILDING, by hand
        new KnownMap(MapKind.Cave), // 206 UNKNOWN_206
        new KnownMap(MapKind.Cave, 1), // 207 MT_CORONET_1F_SOUTH
        new KnownMap(MapKind.Cave, 2), // 208 MT_CORONET_2F
        new KnownMap(MapKind.Cave, 3), // 209 MT_CORONET_3F
        new KnownMap(MapKind.Outdoors), // 210 MT_CORONET_OUTSIDE_NORTH
        new KnownMap(MapKind.Outdoors), // 211 MT_CORONET_OUTSIDE_SOUTH
        new KnownMap(MapKind.Cave, 4), // 212 MT_CORONET_4F_ROOMS_1_AND_2
        new KnownMap(MapKind.Cave, 4), // 213 MT_CORONET_4F_ROOM_3
        new KnownMap(MapKind.Cave, 5), // 214 MT_CORONET_5F
        new KnownMap(MapKind.Cave, 6), // 215 MT_CORONET_6F
        new KnownMap(MapKind.Cave, 1), // 216 MT_CORONET_1F_TUNNEL_ROOM
        new KnownMap(MapKind.Cave, 1), // 217 MT_CORONET_1F_NORTH_ROOM_2
        new KnownMap(MapKind.Cave, 1), // 218 MT_CORONET_1F_NORTH_ROOM_1
        new KnownMap(MapKind.Cave, -1), // 219 MT_CORONET_B1F
        new KnownMap(MapKind.Outdoors), // 220 SPEAR_PILLAR
        new KnownMap(MapKind.Outdoors), // 221 SPEAR_PILLAR_DISTORTED
        new KnownMap(MapKind.Cave), // 222 UNKNOWN_222
        new KnownMap(MapKind.Building), // 223 PASTORIA_CITY_DP_GREAT_MARSH
        new KnownMap(MapKind.Cave), // 224 UNKNOWN_224
        new KnownMap(MapKind.Cave), // 225 SOLACEON_RUINS_MANIAC_TUNNEL_ROOM
        new KnownMap(MapKind.Cave), // 226 SOLACEON_RUINS_ROOM_1
        new KnownMap(MapKind.Cave), // 227 SOLACEON_RUINS_ROOM_2_NORTHEAST_DEAD_END
        new KnownMap(MapKind.Cave), // 228 SOLACEON_RUINS_ROOM_1_NORTHWEST_DEAD_END
        new KnownMap(MapKind.Cave), // 229 SOLACEON_RUINS_ROOM_2
        new KnownMap(MapKind.Cave), // 230 SOLACEON_RUINS_ROOM_1_SOUTHEAST_DEAD_END
        new KnownMap(MapKind.Cave), // 231 SOLACEON_RUINS_ROOM_3
        new KnownMap(MapKind.Cave), // 232 SOLACEON_RUINS_ROOM_2_SOUTHEAST_DEAD_END
        new KnownMap(MapKind.Cave), // 233 SOLACEON_RUINS_ROOM_6_SOUTHEAST_DEAD_END
        new KnownMap(MapKind.Cave), // 234 SOLACEON_RUINS_ROOM_5_SOUTHWEST_DEAD_END
        new KnownMap(MapKind.Cave), // 235 SOLACEON_RUINS_ROOM_3_NORTHWEST_DEAD_END
        new KnownMap(MapKind.Cave), // 236 SOLACEON_RUINS_ROOM_3_SOUTHWEST_DEAD_END
        new KnownMap(MapKind.Cave), // 237 SOLACEON_RUINS_ROOM_4
        new KnownMap(MapKind.Cave), // 238 SOLACEON_RUINS_ROOM_6
        new KnownMap(MapKind.Cave), // 239 SOLACEON_RUINS_ROOM_5
        new KnownMap(MapKind.Cave), // 240 SOLACEON_RUINS_ROOM_7
        new KnownMap(MapKind.Cave), // 241 SOLACEON_RUINS_ROOM_4_SOUTHEAST_DEAD_END
        new KnownMap(MapKind.Cave), // 242 SOLACEON_RUINS_ROOM_6_NORTHWEST_DEAD_END
        new KnownMap(MapKind.Cave), // 243 UNKNOWN_243
        new KnownMap(MapKind.Cave, 1), // 244 VICTORY_ROAD_1F
        new KnownMap(MapKind.Cave, 2), // 245 VICTORY_ROAD_2F
        new KnownMap(MapKind.Cave, -1), // 246 VICTORY_ROAD_B1F
        new KnownMap(MapKind.Cave, 1), // 247 VICTORY_ROAD_1F_ROOM_2
        new KnownMap(MapKind.Cave, 1), // 248 VICTORY_ROAD_1F_ROOM_1
        new KnownMap(MapKind.Cave, 1), // 249 VICTORY_ROAD_1F_ROOM_3
        new KnownMap(MapKind.Cave), // 250 UNKNOWN_250
        new KnownMap(MapKind.Outdoors), // 251 PAL_PARK
        new KnownMap(MapKind.Cave), // 252 UNKNOWN_252
        new KnownMap(MapKind.Outdoors), // 253 AMITY_SQUARE
        new KnownMap(MapKind.Cave), // 254 RAVAGED_PATH
        new KnownMap(MapKind.Cave), // 255 UNKNOWN_255
        new KnownMap(MapKind.NaturalArea), // 256 FLOAROMA_MEADOW
        new KnownMap(MapKind.Building), // 257 FLOAROMA_MEADOW_HOUSE
        new KnownMap(MapKind.Cave, 1), // 258 OREBURGH_GATE_1F
        new KnownMap(MapKind.Cave, -1), // 259 OREBURGH_GATE_B1F
        new KnownMap(MapKind.Outdoors), // 260 FULLMOON_ISLAND
        new KnownMap(MapKind.NaturalArea), // 261 FULLMOON_ISLAND_FOREST
        new KnownMap(MapKind.Outdoors), // 262 STARK_MOUNTAIN_OUTSIDE
        new KnownMap(MapKind.Cave), // 263 STARK_MOUNTAIN_ROOM_1
        new KnownMap(MapKind.Cave), // 264 STARK_MOUNTAIN_ROOM_2
        new KnownMap(MapKind.Cave), // 265 STARK_MOUNTAIN_ROOM_3
        new KnownMap(MapKind.Cave), // 266 UNKNOWN_266
        new KnownMap(MapKind.NaturalArea), // 267 SENDOFF_SPRING
        new KnownMap(MapKind.Cave), // 268 TURNBACK_CAVE_ENTRANCE
        new KnownMap(MapKind.Cave), // 269 TURNBACK_CAVE_PILLAR_ROOM
        new KnownMap(MapKind.Cave), // 270 TURNBACK_CAVE_GIRATINA_ROOM
        new KnownMap(MapKind.Cave), // 271 TURNBACK_CAVE_PILLAR_1_ROOM_1
        new KnownMap(MapKind.Cave), // 272 TURNBACK_CAVE_PILLAR_1_ROOM_2
        new KnownMap(MapKind.Cave), // 273 TURNBACK_CAVE_PILLAR_1_ROOM_3
        new KnownMap(MapKind.Outdoors), // 274 FLOWER_PARADISE
        new KnownMap(MapKind.Cave), // 275 UNKNOWN_275
        new KnownMap(MapKind.Cave), // 276 UNKNOWN_276
        new KnownMap(MapKind.Cave), // 277 UNKNOWN_277
        new KnownMap(MapKind.Building, 1), // 278 SNOWPOINT_TEMPLE_1F, by hand
        new KnownMap(MapKind.Building, -1), // 279 SNOWPOINT_TEMPLE_B1F, by hand
        new KnownMap(MapKind.Building, -2), // 280 SNOWPOINT_TEMPLE_B2F, by hand
        new KnownMap(MapKind.Building, -3), // 281 SNOWPOINT_TEMPLE_B3F, by hand
        new KnownMap(MapKind.Building, -4), // 282 SNOWPOINT_TEMPLE_B4F, by hand
        new KnownMap(MapKind.Building, -5), // 283 SNOWPOINT_TEMPLE_B5F, by hand
        new KnownMap(MapKind.Cave, 1), // 284 WAYWARD_CAVE_1F
        new KnownMap(MapKind.Cave, -1), // 285 WAYWARD_CAVE_B1F
        new KnownMap(MapKind.Cave), // 286 RUIN_MANIAC_CAVE_SHORT
        new KnownMap(MapKind.Outdoors), // 287 TROPHY_GARDEN
        new KnownMap(MapKind.Outdoors), // 288 IRON_ISLAND
        new KnownMap(MapKind.Cave, 1), // 289 IRON_ISLAND_1F
        new KnownMap(MapKind.Cave, -1), // 290 IRON_ISLAND_B1F_LEFT_ROOM
        new KnownMap(MapKind.Cave, -1), // 291 IRON_ISLAND_B1F_RIGHT_ROOM
        new KnownMap(MapKind.Cave, -2), // 292 IRON_ISLAND_B2F_RIGHT_ROOM
        new KnownMap(MapKind.Cave, -2), // 293 IRON_ISLAND_B2F_LEFT_ROOM
        new KnownMap(MapKind.Cave, -3), // 294 IRON_ISLAND_B3F
        new KnownMap(MapKind.Building), // 295 OLD_CHATEAU, by hand
        new KnownMap(MapKind.Building), // 296 OLD_CHATEAU_DINING_AREA, by hand
        new KnownMap(MapKind.Building), // 297 OLD_CHATEAU_SIDE_ROOMS, by hand
        new KnownMap(MapKind.Building), // 298 OLD_CHATEAU_CORRIDOR, by hand
        new KnownMap(MapKind.Building), // 299 OLD_CHATEAU_BACK_WEST_ROOM, by hand
        new KnownMap(MapKind.Building), // 300 OLD_CHATEAU_BACK_MIDDLE_WEST_ROOM, by hand
        new KnownMap(MapKind.Building), // 301 OLD_CHATEAU_BACK_MIDDLE_ROOM, by hand
        new KnownMap(MapKind.Building), // 302 OLD_CHATEAU_BACK_MIDDLE_EAST_ROOM, by hand
        new KnownMap(MapKind.Building), // 303 OLD_CHATEAU_BACK_EAST_ROOM, by hand
        new KnownMap(MapKind.Cave), // 304 UNKNOWN_304
        new KnownMap(MapKind.Building, 1), // 305 GALACTIC_HQ_1F
        new KnownMap(MapKind.Building, 2), // 306 GALACTIC_HQ_2F
        new KnownMap(MapKind.Building, 3), // 307 GALACTIC_HQ_3F
        new KnownMap(MapKind.Building, 4), // 308 GALACTIC_HQ_4F
        new KnownMap(MapKind.Building, -1), // 309 GALACTIC_HQ_B1F
        new KnownMap(MapKind.Building, -2), // 310 GALACTIC_HQ_B2F
        new KnownMap(MapKind.NaturalArea), // 311 LAKE_VERITY_LOW_WATER
        new KnownMap(MapKind.NaturalArea), // 312 LAKE_VERITY
        new KnownMap(MapKind.Cave), // 313 VERITY_CAVERN
        new KnownMap(MapKind.NaturalArea), // 314 LAKE_VALOR_DRAINED
        new KnownMap(MapKind.NaturalArea), // 315 LAKE_VALOR
        new KnownMap(MapKind.Cave), // 316 VALOR_CAVERN
        new KnownMap(MapKind.NaturalArea), // 317 LAKE_ACUITY_LOW_WATER
        new KnownMap(MapKind.NaturalArea), // 318 LAKE_ACUITY
        new KnownMap(MapKind.Cave), // 319 ACUITY_CAVERN
        new KnownMap(MapKind.Outdoors), // 320 NEWMOON_ISLAND, by hand
        new KnownMap(MapKind.NaturalArea), // 321 NEWMOON_ISLAND_FOREST
        new KnownMap(MapKind.Outdoors), // 322 UNUSED_BATTLE_PARK
        new KnownMap(MapKind.Building), // 323 UNUSED_BATTLE_PARK_EXCHANGE_SERVICE_CORNER
        new KnownMap(MapKind.Building), // 324 UNKNOWN_324
        new KnownMap(MapKind.Building), // 325 UNKNOWN_325
        new KnownMap(MapKind.Building), // 326 BATTLE_TOWER
        new KnownMap(MapKind.Lift), // 327 BATTLE_TOWER_ELEVATOR
        new KnownMap(MapKind.Building), // 328 BATTLE_TOWER_CORRIDOR
        new KnownMap(MapKind.Building), // 329 BATTLE_TOWER_CORRIDOR_MULTI
        new KnownMap(MapKind.Building), // 330 BATTLE_TOWER_BATTLE_ROOM
        new KnownMap(MapKind.Building), // 331 BATTLE_TOWER_MULTI_BATTLE_ROOM
        new KnownMap(MapKind.Building), // 332 COMMUNICATION_CLUB_COLOSSEUM_2P
        new KnownMap(MapKind.Building), // 333 COMMUNICATION_CLUB_COLOSSEUM_4P
        new KnownMap(MapKind.Outdoors), // 334 VERITY_LAKEFRONT
        new KnownMap(MapKind.Building), // 335 UNUSED_VERITY_LAKEFRONT_HOUSE
        new KnownMap(MapKind.Outdoors), // 336 VALOR_LAKEFRONT
        new KnownMap(MapKind.Building), // 337 RESTAURANT
        new KnownMap(MapKind.Building), // 338 GRAND_LAKE_VALOR_LAKEFRONT_EAST_HOUSE
        new KnownMap(MapKind.Building), // 339 GRAND_LAKE_VALOR_LAKEFRONT_WEST_HOUSE
        new KnownMap(MapKind.Outdoors), // 340 ACUITY_LAKEFRONT
        new KnownMap(MapKind.Outdoors), // 341 SPRING_PATH
        new KnownMap(MapKind.Outdoors), // 342 ROUTE_201
        new KnownMap(MapKind.Outdoors), // 343 ROUTE_202
        new KnownMap(MapKind.Outdoors), // 344 ROUTE_203
        new KnownMap(MapKind.Outdoors), // 345 ROUTE_204_SOUTH
        new KnownMap(MapKind.Outdoors), // 346 ROUTE_204_NORTH
        new KnownMap(MapKind.Outdoors), // 347 ROUTE_205_SOUTH
        new KnownMap(MapKind.Building), // 348 ROUTE_205_HOUSE
        new KnownMap(MapKind.Outdoors), // 349 ROUTE_205_NORTH
        new KnownMap(MapKind.Outdoors), // 350 ROUTE_206
        new KnownMap(MapKind.Building), // 351 ROUTE_206_CYCLING_ROAD_SOUTH_GATE
        new KnownMap(MapKind.Building), // 352 UNUSED_GATE_BETWEEN_ETERNA_CITY_ROUTE_206
        new KnownMap(MapKind.Outdoors), // 353 ROUTE_207
        new KnownMap(MapKind.Outdoors), // 354 ROUTE_208
        new KnownMap(MapKind.Building), // 355 ROUTE_208_HOUSE
        new KnownMap(MapKind.Outdoors), // 356 ROUTE_209
        new KnownMap(MapKind.Building, 1), // 357 ROUTE_209_LOST_TOWER_1F
        new KnownMap(MapKind.Building, 2), // 358 ROUTE_209_LOST_TOWER_2F
        new KnownMap(MapKind.Building, 3), // 359 ROUTE_209_LOST_TOWER_3F
        new KnownMap(MapKind.Building, 4), // 360 ROUTE_209_LOST_TOWER_4F
        new KnownMap(MapKind.Building, 5), // 361 ROUTE_209_LOST_TOWER_5F
        new KnownMap(MapKind.Outdoors), // 362 ROUTE_210_SOUTH
        new KnownMap(MapKind.Outdoors), // 363 ROUTE_210_NORTH
        new KnownMap(MapKind.Building), // 364 ROUTE_210_GRANDMA_WILMA_HOUSE
        new KnownMap(MapKind.Outdoors), // 365 ROUTE_211_WEST
        new KnownMap(MapKind.Outdoors), // 366 ROUTE_211_EAST
        new KnownMap(MapKind.Outdoors), // 367 ROUTE_212_NORTH
        new KnownMap(MapKind.Building), // 368 POKEMON_MANSION
        new KnownMap(MapKind.Building), // 369 POKEMON_MANSION_MAIDS_ROOM
        new KnownMap(MapKind.Building), // 370 POKEMON_MANSION_OFFICE
        new KnownMap(MapKind.Outdoors), // 371 ROUTE_212_SOUTH
        new KnownMap(MapKind.Building), // 372 ROUTE_212_HOUSE
        new KnownMap(MapKind.Outdoors), // 373 ROUTE_213
        new KnownMap(MapKind.Building), // 374 ROUTE_213_GATE_TO_PASTORIA_CITY
        new KnownMap(MapKind.Building), // 375 FOOTSTEP_HOUSE
        new KnownMap(MapKind.Building), // 376 GRAND_LAKE_ROUTE_213_LOBBY
        new KnownMap(MapKind.Building), // 377 GRAND_LAKE_ROUTE_213_EAST_HOUSE
        new KnownMap(MapKind.Building), // 378 GRAND_LAKE_ROUTE_213_NORTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 379 GRAND_LAKE_ROUTE_213_NORTHEAST_HOUSE
        new KnownMap(MapKind.Outdoors), // 380 ROUTE_214
        new KnownMap(MapKind.Building), // 381 ROUTE_214_GATE_TO_VEILSTONE_CITY
        new KnownMap(MapKind.Outdoors), // 382 ROUTE_215
        new KnownMap(MapKind.Outdoors), // 383 ROUTE_216
        new KnownMap(MapKind.Building), // 384 ROUTE_216_HOUSE
        new KnownMap(MapKind.Outdoors), // 385 ROUTE_217
        new KnownMap(MapKind.Building), // 386 ROUTE_217_WEST_HOUSE
        new KnownMap(MapKind.Building), // 387 ROUTE_217_NORTHEAST_HOUSE
        new KnownMap(MapKind.Outdoors), // 388 ROUTE_218
        new KnownMap(MapKind.Building), // 389 ROUTE_218_GATE_TO_JUBILIFE_CITY
        new KnownMap(MapKind.Building), // 390 ROUTE_218_GATE_TO_CANALAVE_CITY
        new KnownMap(MapKind.Outdoors), // 391 ROUTE_219
        new KnownMap(MapKind.Outdoors), // 392 ROUTE_221
        new KnownMap(MapKind.Building), // 393 PAL_PARK_LOBBY
        new KnownMap(MapKind.Building), // 394 ROUTE_221_HOUSE
        new KnownMap(MapKind.Outdoors), // 395 ROUTE_222
        new KnownMap(MapKind.Building), // 396 ROUTE_222_WEST_HOUSE
        new KnownMap(MapKind.Building), // 397 ROUTE_222_EAST_HOUSE
        new KnownMap(MapKind.Building), // 398 ROUTE_222_GATE_TO_SUNYSHORE_CITY
        new KnownMap(MapKind.Outdoors), // 399 ROUTE_224
        new KnownMap(MapKind.Outdoors), // 400 ROUTE_225
        new KnownMap(MapKind.Outdoors), // 401 UNKNOWN_401
        new KnownMap(MapKind.Outdoors), // 402 UNKNOWN_402
        new KnownMap(MapKind.Outdoors), // 403 ROUTE_227
        new KnownMap(MapKind.Outdoors), // 404 UNKNOWN_404
        new KnownMap(MapKind.Outdoors), // 405 UNKNOWN_405
        new KnownMap(MapKind.Outdoors), // 406 ROUTE_228
        new KnownMap(MapKind.Outdoors), // 407 ROUTE_229
        new KnownMap(MapKind.Outdoors), // 408 UNKNOWN_408
        new KnownMap(MapKind.Outdoors), // 409 UNKNOWN_409
        new KnownMap(MapKind.Building), // 410 RECORD_MIXING_ROOM
        new KnownMap(MapKind.Outdoors), // 411 TWINLEAF_TOWN
        new KnownMap(MapKind.Building, 1), // 412 TWINLEAF_TOWN_RIVAL_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 413 TWINLEAF_TOWN_RIVAL_HOUSE_2F
        new KnownMap(MapKind.Building, 1), // 414 TWINLEAF_TOWN_PLAYER_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 415 TWINLEAF_TOWN_PLAYER_HOUSE_2F
        new KnownMap(MapKind.Building), // 416 TWINLEAF_TOWN_NORTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 417 TWINLEAF_TOWN_SOUTHWEST_HOUSE
        new KnownMap(MapKind.Outdoors), // 418 SANDGEM_TOWN
        new KnownMap(MapKind.PokeMart), // 419 SANDGEM_TOWN_MART
        new KnownMap(MapKind.PokemonCenter, 1), // 420 SANDGEM_TOWN_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 421 SANDGEM_TOWN_POKECENTER_2F
        new KnownMap(MapKind.Building), // 422 SANDGEM_TOWN_POKEMON_RESEARCH_LAB
        new KnownMap(MapKind.Building, 1), // 423 SANDGEM_TOWN_COUNTERPART_HOUSE_1F
        new KnownMap(MapKind.Building, 2), // 424 SANDGEM_TOWN_COUNTERPART_HOUSE_2F
        new KnownMap(MapKind.Building), // 425 SANDGEM_TOWN_HOUSE
        new KnownMap(MapKind.Outdoors), // 426 FLOAROMA_TOWN
        new KnownMap(MapKind.PokeMart), // 427 FLOAROMA_TOWN_MART
        new KnownMap(MapKind.PokemonCenter, 1), // 428 FLOAROMA_TOWN_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 429 FLOAROMA_TOWN_POKECENTER_2F
        new KnownMap(MapKind.Building), // 430 FLOWER_SHOP
        new KnownMap(MapKind.Building), // 431 FLOAROMA_TOWN_SOUTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 432 FLOAROMA_TOWN_MIDDLE_HOUSE
        new KnownMap(MapKind.Outdoors), // 433 SOLACEON_TOWN
        new KnownMap(MapKind.PokeMart), // 434 SOLACEON_TOWN_MART
        new KnownMap(MapKind.PokemonCenter, 1), // 435 SOLACEON_TOWN_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 436 SOLACEON_TOWN_POKECENTER_2F
        new KnownMap(MapKind.Building), // 437 POKEMON_DAY_CARE
        new KnownMap(MapKind.Building), // 438 SOLACEON_TOWN_NORTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 439 SOLACEON_TOWN_POKEMON_NEWS_PRESS
        new KnownMap(MapKind.Building), // 440 SOLACEON_TOWN_NORTH_HOUSE
        new KnownMap(MapKind.Building), // 441 SOLACEON_TOWN_EAST_HOUSE
        new KnownMap(MapKind.Outdoors), // 442 CELESTIC_TOWN
        new KnownMap(MapKind.PokemonCenter, 1), // 443 CELESTIC_TOWN_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 444 CELESTIC_TOWN_POKECENTER_2F
        new KnownMap(MapKind.Building), // 445 CELESTIC_TOWN_NORTH_HOUSE
        new KnownMap(MapKind.Building), // 446 CELESTIC_TOWN_NORTHWEST_HOUSE
        new KnownMap(MapKind.Building), // 447 CELESTIC_TOWN_NORTHEAST_HOUSE
        new KnownMap(MapKind.Building), // 448 CELESTIC_TOWN_SOUTHWEST_HOUSE
        new KnownMap(MapKind.Cave), // 449 CELESTIC_TOWN_CAVE, by hand
        new KnownMap(MapKind.Outdoors), // 450 SURVIVAL_AREA
        new KnownMap(MapKind.PokeMart), // 451 SURVIVAL_AREA_MART
        new KnownMap(MapKind.PokemonCenter, 1), // 452 SURVIVAL_AREA_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 453 SURVIVAL_AREA_POKECENTER_2F
        new KnownMap(MapKind.Building), // 454 BATTLEGROUND
        new KnownMap(MapKind.Building), // 455 SURVIVAL_AREA_SOUTH_HOUSE
        new KnownMap(MapKind.Building), // 456 SURVIVAL_AREA_NORTH_HOUSE
        new KnownMap(MapKind.Outdoors), // 457 RESORT_AREA
        new KnownMap(MapKind.PokeMart), // 458 UNUSED_RESORT_AREA_MART
        new KnownMap(MapKind.PokemonCenter, 1), // 459 RESORT_AREA_POKECENTER_1F
        new KnownMap(MapKind.PokemonCenter, 2), // 460 RESORT_AREA_POKECENTER_2F
        new KnownMap(MapKind.Building, 1), // 461 RESORT_AREA_RIBBON_SYNDICATE_1F
        new KnownMap(MapKind.Building, 2), // 462 RESORT_AREA_RIBBON_SYNDICATE_2F
        new KnownMap(MapKind.Lift), // 463 RESORT_AREA_RIBBON_SYNDICATE_ELEVATOR
        new KnownMap(MapKind.Building), // 464 VILLA
        new KnownMap(MapKind.Building), // 465 RESORT_AREA_HOUSE
        new KnownMap(MapKind.Building), // 466 UNION_ROOM
        new KnownMap(MapKind.Outdoors), // 467 ROUTE_220
        new KnownMap(MapKind.Outdoors), // 468 ROUTE_223
        new KnownMap(MapKind.Outdoors), // 469 ROUTE_226
        new KnownMap(MapKind.Outdoors), // 470 UNKNOWN_470
        new KnownMap(MapKind.Outdoors), // 471 ROUTE_230
        new KnownMap(MapKind.Outdoors), // 472 SEABREAK_PATH
        new KnownMap(MapKind.Outdoors), // 473 UNKNOWN_473
        new KnownMap(MapKind.PokemonCenter, -1), // 474 JUBILIFE_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 475 CANALAVE_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 476 OREBURGH_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 477 ETERNA_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 478 HEARTHOME_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 479 PASTORIA_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 480 VEILSTONE_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 481 SUNYSHORE_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 482 SNOWPOINT_CITY_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 483 POKEMON_LEAGUE_SOUTH_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 484 FIGHT_AREA_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 485 SANDGEM_TOWN_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 486 FLOAROMA_TOWN_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 487 SOLACEON_TOWN_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 488 CELESTIC_TOWN_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 489 SURVIVAL_AREA_POKECENTER_B1F
        new KnownMap(MapKind.PokemonCenter, -1), // 490 RESORT_AREA_POKECENTER_B1F
        new KnownMap(MapKind.Building), // 491 CANALAVE_CITY_WEST_HOUSE
        new KnownMap(MapKind.Building), // 492 CAFE
        new KnownMap(MapKind.Building), // 493 BATTLE_TOWER_BATTLE_SALON
        new KnownMap(MapKind.Building), // 494 GALACTIC_HQ_CONTROL_ROOM
        new KnownMap(MapKind.PokemonCenter, 2), // 495 POKEMON_LEAGUE_NORTH_POKECENTER_2F
        new KnownMap(MapKind.PokemonCenter, -1), // 496 POKEMON_LEAGUE_NORTH_POKECENTER_B1F
        new KnownMap(MapKind.Building), // 497 GALACTIC_HQ_LABORATORY
        new KnownMap(MapKind.Building), // 498 ROUTE_225_HOUSE
        new KnownMap(MapKind.Building), // 499 ROUTE_226_HOUSE
        new KnownMap(MapKind.Building), // 500 ROUTE_227_HOUSE
        new KnownMap(MapKind.Building), // 501 ROUTE_228_GATE_TO_ROUTE_226
        new KnownMap(MapKind.Building), // 502 ROUTE_228_NORTH_HOUSE
        new KnownMap(MapKind.Building), // 503 ROUTE_228_SOUTH_HOUSE
        new KnownMap(MapKind.Outdoors), // 504 GREAT_MARSH_1
        new KnownMap(MapKind.Outdoors), // 505 GREAT_MARSH_2
        new KnownMap(MapKind.Outdoors), // 506 GREAT_MARSH_3
        new KnownMap(MapKind.Outdoors), // 507 GREAT_MARSH_4
        new KnownMap(MapKind.Outdoors), // 508 GREAT_MARSH_5
        new KnownMap(MapKind.Outdoors), // 509 GREAT_MARSH_6
        new KnownMap(MapKind.Outdoors), // 510 HALL_OF_ORIGIN
        new KnownMap(MapKind.Outdoors), // 511 UNKNOWN_511
        new KnownMap(MapKind.Cave), // 512 RUIN_MANIAC_CAVE_LONG
        new KnownMap(MapKind.Cave), // 513 MANIAC_TUNNEL
        new KnownMap(MapKind.Building), // 514 IRON_ISLAND_HOUSE
        new KnownMap(MapKind.Cave), // 515 SOLACEON_RUINS_ROOM_5_SOUTHEAST_DEADEND
        new KnownMap(MapKind.Lift), // 516 VISTA_LIGHTHOUSE_ELEVATOR
        new KnownMap(MapKind.Building, 2), // 517 JUBILIFE_CITY_SOUTHWEST_HOUSE_2F
        new KnownMap(MapKind.Cave), // 518 TURNBACK_CAVE_PILLAR_1_ROOM_4
        new KnownMap(MapKind.Cave), // 519 TURNBACK_CAVE_PILLAR_1_ROOM_5
        new KnownMap(MapKind.Cave), // 520 TURNBACK_CAVE_PILLAR_1_ROOM_6
        new KnownMap(MapKind.Cave), // 521 TURNBACK_CAVE_PILLAR_2_ROOM_1
        new KnownMap(MapKind.Cave), // 522 TURNBACK_CAVE_PILLAR_2_ROOM_2
        new KnownMap(MapKind.Cave), // 523 TURNBACK_CAVE_PILLAR_2_ROOM_3
        new KnownMap(MapKind.Cave), // 524 TURNBACK_CAVE_PILLAR_2_ROOM_4
        new KnownMap(MapKind.Cave), // 525 TURNBACK_CAVE_PILLAR_2_ROOM_5
        new KnownMap(MapKind.Cave), // 526 TURNBACK_CAVE_PILLAR_2_ROOM_6
        new KnownMap(MapKind.Cave), // 527 TURNBACK_CAVE_PILLAR_3_ROOM_1
        new KnownMap(MapKind.Cave), // 528 TURNBACK_CAVE_PILLAR_3_ROOM_2
        new KnownMap(MapKind.Cave), // 529 TURNBACK_CAVE_PILLAR_3_ROOM_3
        new KnownMap(MapKind.Cave), // 530 TURNBACK_CAVE_PILLAR_3_ROOM_4
        new KnownMap(MapKind.Cave), // 531 TURNBACK_CAVE_PILLAR_3_ROOM_5
        new KnownMap(MapKind.Cave), // 532 TURNBACK_CAVE_PILLAR_3_ROOM_6
        new KnownMap(MapKind.Cave), // 533 UNKNOWN_533
        new KnownMap(MapKind.Cave), // 534 UNKNOWN_534
        new KnownMap(MapKind.Cave), // 535 UNKNOWN_535
        new KnownMap(MapKind.Cave), // 536 UNKNOWN_536
        new KnownMap(MapKind.Cave), // 537 UNKNOWN_537
        new KnownMap(MapKind.Cave), // 538 UNKNOWN_538
        new KnownMap(MapKind.Cave), // 539 UNKNOWN_539
        new KnownMap(MapKind.Cave), // 540 UNKNOWN_540
        new KnownMap(MapKind.Cave), // 541 UNKNOWN_541
        new KnownMap(MapKind.Cave), // 542 UNKNOWN_542
        new KnownMap(MapKind.Cave), // 543 UNKNOWN_543
        new KnownMap(MapKind.Cave), // 544 UNKNOWN_544
        new KnownMap(MapKind.Cave), // 545 UNKNOWN_545
        new KnownMap(MapKind.Cave), // 546 UNKNOWN_546
        new KnownMap(MapKind.Cave), // 547 UNKNOWN_547
        new KnownMap(MapKind.Cave), // 548 UNKNOWN_548
        new KnownMap(MapKind.Cave), // 549 UNKNOWN_549
        new KnownMap(MapKind.Cave), // 550 UNKNOWN_550
        new KnownMap(MapKind.Cave), // 551 UNKNOWN_551
        new KnownMap(MapKind.Cave), // 552 UNKNOWN_552
        new KnownMap(MapKind.Cave), // 553 UNKNOWN_553
        new KnownMap(MapKind.Cave), // 554 UNKNOWN_554
        new KnownMap(MapKind.Cave), // 555 UNKNOWN_555
        new KnownMap(MapKind.Cave), // 556 UNKNOWN_556
        new KnownMap(MapKind.Cave), // 557 UNKNOWN_557
        new KnownMap(MapKind.Building), // 558 CONTEST_HALL_STAGE_NO_CONTEST
        new KnownMap(MapKind.Outdoors), // 559 BATTLE_FRONTIER
        new KnownMap(MapKind.Building), // 560 BATTLE_FRONTIER_GATE_TO_FIGHT_AREA
        new KnownMap(MapKind.Building), // 561 UNKNOWN_561
        new KnownMap(MapKind.Building), // 562 BATTLE_FACTORY
        new KnownMap(MapKind.Building), // 563 BATTLE_HALL
        new KnownMap(MapKind.Building), // 564 BATTLE_CASTLE
        new KnownMap(MapKind.Building), // 565 BATTLE_ARCADE
        new KnownMap(MapKind.Building, -1), // 566 VEILSTONE_STORE_B1F
        new KnownMap(MapKind.Building, 2), // 567 GLOBAL_TERMINAL_2F
        new KnownMap(MapKind.Building, 3), // 568 GLOBAL_TERMINAL_3F
        new KnownMap(MapKind.Building), // 569 GALACTIC_HQ_HALL
        new KnownMap(MapKind.Cave), // 570 UNKNOWN_570
        new KnownMap(MapKind.Building), // 571 ROTOMS_ROOM
        new KnownMap(MapKind.Building), // 572 UNKNOWN_572
        new KnownMap(MapKind.Cave, 1), // 573 DISTORTION_WORLD_1F
        new KnownMap(MapKind.Cave, -1), // 574 DISTORTION_WORLD_B1F
        new KnownMap(MapKind.Cave, -2), // 575 DISTORTION_WORLD_B2F
        new KnownMap(MapKind.Cave, -3), // 576 DISTORTION_WORLD_B3F
        new KnownMap(MapKind.Cave, -4), // 577 DISTORTION_WORLD_B4F
        new KnownMap(MapKind.Cave), // 578 UNKNOWN_578
        new KnownMap(MapKind.Cave, -5), // 579 DISTORTION_WORLD_B5F
        new KnownMap(MapKind.Cave, -6), // 580 DISTORTION_WORLD_B6F
        new KnownMap(MapKind.Cave, -7), // 581 DISTORTION_WORLD_B7F
        new KnownMap(MapKind.Cave), // 582 DISTORTION_WORLD_GIRATINA_ROOM
        new KnownMap(MapKind.Cave), // 583 DISTORTION_WORLD_TURNBACK_CAVE_ROOM
        new KnownMap(MapKind.Cave), // 584 SPEAR_PILLAR_DIALGA
        new KnownMap(MapKind.Cave), // 585 SPEAR_PILLAR_PALKIA
        new KnownMap(MapKind.Building), // 586 WIFI_PLAZA_ENTRANCE
        new KnownMap(MapKind.Cave), // 587 IRON_ISLAND_IRON_RUINS
        new KnownMap(MapKind.Cave), // 588 IRON_RUINS
        new KnownMap(MapKind.Cave), // 589 MT_CORONET_ICEBERG_RUINS
        new KnownMap(MapKind.Cave), // 590 ICEBERG_RUINS
        new KnownMap(MapKind.Cave), // 591 ROUTE_228_ROCK_PEAK_RUINS
        new KnownMap(MapKind.Cave), // 592 ROCK_PEAK_RUINS
    };

    /// <summary>The map with that number; one the game doesn't have is <see cref="MapKind.None"/>.</summary>
    public static KnownMap Of(uint map) => map < Maps.Length ? Maps[map] : Unknown;
}
