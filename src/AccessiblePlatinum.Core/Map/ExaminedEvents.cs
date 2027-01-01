using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The bg events of the game's maps that are a thing to interact with and no furnishing, by map number: one row per
/// thing, its name and the indices of its events. Which thing an event is comes from its script's name in
/// pret/pokeplatinum (commit 79f40c4), `res/field/maps/*/events.json`. Events of one row are one thing whether their
/// tiles touch or not, and those of two rows stay two: neither the script nor touch tells them apart (plan core/st-82,
/// D5; docs/implementation/furnishings.md).
/// </summary>
internal static class ExaminedEvents
{
    /// <summary>Rotom's room and the tile its appliance spots are sent to while the room's event isn't received (res/field/scripts, rotoms_room).</summary>
    private const uint RotomsRoom = 571;

    private static readonly Tile SentAway = new(4, 1);

    private static readonly Dictionary<uint, (MessageId Name, int[] Events)[]> ByMap = new()
    {
        // jubilife_tv_2f_gallery
        [15] = new[]
        {
            Thing(MessageId.Frame, 0),
            Thing(MessageId.Frame, 1),
            Thing(MessageId.Frame, 2),
            Thing(MessageId.Frame, 3),
            Thing(MessageId.Frame, 4),
            Thing(MessageId.Frame, 5),
            Thing(MessageId.Frame, 6),
            Thing(MessageId.Frame, 7),
            Thing(MessageId.Frame, 8),
            Thing(MessageId.Frame, 9),
            Thing(MessageId.Frame, 10),
        },
        // jubilife_tv_3f_global_ranking_room
        [16] = new[]
        {
            Thing(MessageId.Machine, 0),
            Thing(MessageId.Machine, 1),
            Thing(MessageId.Machine, 2),
        },
        // jubilife_tv_3f_group_ranking_room
        [17] = new[]
        {
            Thing(MessageId.Machine, 0),
            Thing(MessageId.Machine, 1),
            Thing(MessageId.Machine, 2),
        },
        // global_terminal_1f
        [28] = new[]
        {
            Thing(MessageId.Machine, 0, 1),
            Thing(MessageId.Machine, 2, 3),
            Thing(MessageId.Machine, 4, 5),
            Thing(MessageId.Machine, 6, 7),
            Thing(MessageId.Machine, 8, 9),
        },
        // trainers_school
        [29] = new[]
        {
            Thing(MessageId.Blackboard, 0, 1),
        },
        // canalave_city_gym
        [35] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // canalave_library_3f
        [40] = new[]
        {
            Thing(MessageId.Book, 0, 1),
            Thing(MessageId.Book, 2, 3),
            Thing(MessageId.Book, 4, 5),
            Thing(MessageId.Book, 6, 7),
            Thing(MessageId.Book, 8, 9, 15, 16, 17),
            Thing(MessageId.Book, 10, 11, 18, 19),
            Thing(MessageId.Book, 12, 13, 20, 21),
        },
        // oreburgh_city_gym
        [47] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // mining_museum
        [59] = new[]
        {
            Thing(MessageId.Panel, 0, 1),
            Thing(MessageId.Panel, 2, 3),
            Thing(MessageId.Panel, 4, 5),
        },
        // eterna_city
        [65] = new[]
        {
            Thing(MessageId.Statue, 2),
        },
        // eterna_city_gym
        [67] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // cycle_shop
        [71] = new[]
        {
            Thing(MessageId.Book, 0, 1),
            Thing(MessageId.Book, 2, 3),
        },
        // hearthome_city_gym_entrance_room
        [88] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // contest_hall_lobby
        [117] = new[]
        {
            Thing(MessageId.Frame, 1),
            Thing(MessageId.Frame, 2),
            Thing(MessageId.Frame, 3),
            Thing(MessageId.Frame, 4),
            Thing(MessageId.Frame, 5),
            Thing(MessageId.Panel, 0),
        },
        // pastoria_city_mart
        [121] = new[]
        {
            Thing(MessageId.Carving, 0),
        },
        // pastoria_city_gym
        [122] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // pastoria_city_observatory_gate_2f
        [126] = new[]
        {
            Thing(MessageId.Binoculars, 0),
            Thing(MessageId.Binoculars, 1),
            Thing(MessageId.Binoculars, 2),
        },
        // veilstone_city
        [132] = new[]
        {
            Thing(MessageId.Meteorite, 2),
            Thing(MessageId.Meteorite, 3),
            Thing(MessageId.Meteorite, 4),
            Thing(MessageId.Meteorite, 5),
        },
        // veilstone_city_gym
        [133] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // game_corner
        [136] = new[]
        {
            Thing(MessageId.SlotMachine, 0),
            Thing(MessageId.SlotMachine, 1),
            Thing(MessageId.SlotMachine, 2),
            Thing(MessageId.SlotMachine, 3),
            Thing(MessageId.SlotMachine, 4),
            Thing(MessageId.SlotMachine, 5),
            Thing(MessageId.SlotMachine, 6),
            Thing(MessageId.SlotMachine, 7),
            Thing(MessageId.SlotMachine, 8),
            Thing(MessageId.SlotMachine, 9),
            Thing(MessageId.SlotMachine, 10),
            Thing(MessageId.SlotMachine, 11),
        },
        // veilstone_store_1f
        [137] = new[]
        {
            Thing(MessageId.Panel, 1),
        },
        // veilstone_store_2f
        [138] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // veilstone_store_3f
        [139] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // veilstone_store_4f
        [140] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // veilstone_store_5f
        [141] = new[]
        {
            Thing(MessageId.Panel, 2),
            Thing(MessageId.VendingMachine, 0),
            Thing(MessageId.VendingMachine, 1),
        },
        // sunyshore_city_gym_room_1
        [154] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // vista_lighthouse
        [164] = new[]
        {
            Thing(MessageId.Binoculars, 0),
        },
        // snowpoint_city_gym
        [167] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Statue, 1),
        },
        // snowpoint_city_east_house
        [171] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // pokemon_league
        [172] = new[]
        {
            Thing(MessageId.Statue, 1, 2),
            Thing(MessageId.Statue, 3, 4),
            Thing(MessageId.Statue, 5, 6),
            Thing(MessageId.Statue, 7, 8),
        },
        // spear_pillar_distorted
        [221] = new[]
        {
            Thing(MessageId.Rift, 0),
            Thing(MessageId.Rift, 1),
        },
        // solaceon_ruins_maniac_tunnel_room
        [225] = new[]
        {
            Thing(MessageId.Inscription, 0, 1, 2),
        },
        // solaceon_ruins_room_1
        [226] = new[]
        {
            Thing(MessageId.Inscription, 0, 1, 2),
        },
        // solaceon_ruins_room_7
        [240] = new[]
        {
            Thing(MessageId.Inscription, 0, 1, 2),
        },
        // turnback_cave_entrance
        [268] = new[]
        {
            Thing(MessageId.Inscription, 0, 1, 2),
        },
        // turnback_cave_pillar_room
        [269] = new[]
        {
            Thing(MessageId.Pillar, 0, 1, 2),
        },
        // turnback_cave_giratina_room
        [270] = new[]
        {
            Thing(MessageId.Inscription, 0, 1, 2),
            Thing(MessageId.Portal, 3),
        },
        // snowpoint_temple_1f
        [278] = new[]
        {
            Thing(MessageId.Statue, 0, 1, 2),
        },
        // old_chateau
        [295] = new[]
        {
            Thing(MessageId.Statue, 0),
        },
        // old_chateau_side_rooms
        [297] = new[]
        {
            Thing(MessageId.Book, 0),
        },
        // galactic_hq_2f
        [306] = new[]
        {
            Thing(MessageId.Bed, 0, 9),
            Thing(MessageId.Bed, 10, 11),
        },
        // galactic_hq_4f
        [308] = new[]
        {
            Thing(MessageId.Papers, 2),
        },
        // battle_tower
        [326] = new[]
        {
            Thing(MessageId.Machine, 1),
            Thing(MessageId.Machine, 2),
            Thing(MessageId.Panel, 0),
        },
        // route_209
        [356] = new[]
        {
            Thing(MessageId.StoneTower, 2, 3, 4, 5),
        },
        // pokemon_mansion_maids_room
        [369] = new[]
        {
            Thing(MessageId.Bed, 1, 2),
            Thing(MessageId.Bed, 3, 4),
            Thing(MessageId.Bed, 5, 6),
        },
        // pokemon_mansion_office
        [370] = new[]
        {
            Thing(MessageId.Statue, 0),
            Thing(MessageId.Book, 1),
        },
        // route_212_house
        [372] = new[]
        {
            Thing(MessageId.Book, 0),
            Thing(MessageId.Panel, 1),
        },
        // route_216_house
        [384] = new[]
        {
            Thing(MessageId.Bed, 0, 1),
        },
        // route_224
        [399] = new[]
        {
            Thing(MessageId.StoneTablet, 7),
        },
        // twinleaf_town_rival_house_2f
        [413] = new[]
        {
            Thing(MessageId.GamesConsole, 0),
        },
        // twinleaf_town_player_house_1f
        [414] = new[]
        {
            Thing(MessageId.KitchenCounter, 5, 6, 7),
        },
        // twinleaf_town_player_house_2f
        [415] = new[]
        {
            Thing(MessageId.GamesConsole, 0),
        },
        // celestic_town
        [442] = new[]
        {
            Thing(MessageId.Etching, 0, 1, 2),
            Thing(MessageId.Etching, 3, 4, 5),
        },
        // celestic_town_north_house
        [445] = new[]
        {
            Thing(MessageId.Scroll, 0),
        },
        // celestic_town_cave
        [449] = new[]
        {
            Thing(MessageId.CavePainting, 0, 1),
        },
        // survival_area_north_house
        [456] = new[]
        {
            Thing(MessageId.Book, 1),
            Thing(MessageId.Panel, 0),
        },
        // villa
        [464] = new[]
        {
            Thing(MessageId.Papers, 0, 1, 2),
        },
        // galactic_hq_control_room
        [494] = new[]
        {
            Thing(MessageId.Machine, 0),
            Thing(MessageId.Machine, 1),
            Thing(MessageId.Machine, 2),
            Thing(MessageId.Button, 3),
        },
        // galactic_hq_laboratory
        [497] = new[]
        {
            Thing(MessageId.Machine, 0, 1),
            Thing(MessageId.Machine, 2, 3),
            Thing(MessageId.Machine, 4, 5),
            Thing(MessageId.Machine, 6, 7),
            Thing(MessageId.Machine, 8, 9),
        },
        // route_228_south_house
        [503] = new[]
        {
            Thing(MessageId.Book, 0),
            Thing(MessageId.Book, 1),
            Thing(MessageId.Book, 2),
            Thing(MessageId.Book, 3),
        },
        // great_marsh_1
        [504] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // great_marsh_2
        [505] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // great_marsh_3
        [506] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // great_marsh_4
        [507] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // great_marsh_5
        [508] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // great_marsh_6
        [509] = new[]
        {
            Thing(MessageId.TramStop, 0),
        },
        // battle_frontier
        [559] = new[]
        {
            Thing(MessageId.Statue, 0, 2, 3, 4),
            Thing(MessageId.Statue, 1, 5, 6, 7),
            Thing(MessageId.ScaleModel, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19),
        },
        // battle_factory
        [562] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // battle_hall
        [563] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // battle_castle
        [564] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // battle_arcade
        [565] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // veilstone_store_b1f
        [566] = new[]
        {
            Thing(MessageId.Panel, 0),
        },
        // global_terminal_2f
        [567] = new[]
        {
            Thing(MessageId.Machine, 2, 3),
            Thing(MessageId.Machine, 4, 5),
            Thing(MessageId.Machine, 6, 7),
            Thing(MessageId.Machine, 8, 9),
        },
        // global_terminal_3f
        [568] = new[]
        {
            Thing(MessageId.Machine, 2, 3),
            Thing(MessageId.Machine, 4, 5),
        },
        // rotoms_room
        [571] = new[]
        {
            Thing(MessageId.ApplianceSpot, 0),
            Thing(MessageId.ApplianceSpot, 1),
            Thing(MessageId.ApplianceSpot, 2),
            Thing(MessageId.ApplianceSpot, 3),
            Thing(MessageId.ApplianceSpot, 4),
        },
        // distortion_world_1f
        [573] = new[]
        {
            Thing(MessageId.Portal, 0),
        },
        // spear_pillar_dialga
        [584] = new[]
        {
            Thing(MessageId.Rift, 0, 1),
        },
        // spear_pillar_palkia
        [585] = new[]
        {
            Thing(MessageId.Rift, 0, 1),
        },
        // iron_ruins
        [588] = new[]
        {
            Thing(MessageId.Statue, 0, 1, 2),
        },
        // iceberg_ruins
        [590] = new[]
        {
            Thing(MessageId.Statue, 0, 1, 2),
        },
        // rock_peak_ruins
        [592] = new[]
        {
            Thing(MessageId.Statue, 0, 1, 2),
        },
    };

    /// <summary>The thing the bg event at this index of the map is part of, with its row's place among the map's; null when it is none.</summary>
    public static (MessageId Name, int Row)? Of(uint map, int index)
    {
        if (ByMap.TryGetValue(map, out var rows))
        {
            for (var row = 0; row < rows.Length; row++)
            {
                if (System.Array.IndexOf(rows[row].Events, index) >= 0)
                {
                    return (rows[row].Name, row);
                }
            }
        }

        return null;
    }

    /// <summary>Whether the game has put this event out of the room, where the player never sees it.</summary>
    public static bool IsSentAway(uint map, Tile tile) => map == RotomsRoom && tile == SentAway;

    private static (MessageId Name, int[] Events) Thing(MessageId name, params int[] events) => (name, events);
}
