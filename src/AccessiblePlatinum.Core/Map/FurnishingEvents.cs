using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The bg events of the game's maps that are a furnishing, by map number and the event's index among the map's bg events,
/// with what each shows. The ROM's bg event holds a script number of its map, not what it is: what it shows is known only
/// from the script's name in pret/pokeplatinum (commit 79f40c4), `res/field/maps/*/events.json`: 113 events of 15 maps, the
/// Mining Museum's display cases as bookshelves (plan core/st-40, D2; core/st-82; docs/implementation/furnishings.md).
/// </summary>
internal static class FurnishingEvents
{
    private static readonly Dictionary<uint, Dictionary<int, MessageId>> ByMap = new()
    {
        // poketch_co_3f
        [10] = new()
        {
            [0] = MessageId.FurnishingPc,
            [1] = MessageId.FurnishingPc,
            [2] = MessageId.FurnishingPc,
            [3] = MessageId.FurnishingPc,
        },
        // canalave_library_1f
        [38] = new()
        {
            [0] = MessageId.FurnishingBookshelf,
            [1] = MessageId.FurnishingBookshelf,
            [2] = MessageId.FurnishingBookshelf,
            [3] = MessageId.FurnishingBookshelf,
            [4] = MessageId.FurnishingBookshelf,
            [5] = MessageId.FurnishingBookshelf,
            [6] = MessageId.FurnishingBookshelf,
            [7] = MessageId.FurnishingBookshelf,
            [8] = MessageId.FurnishingBookshelf,
            [9] = MessageId.FurnishingBookshelf,
            [10] = MessageId.FurnishingBookshelf,
            [11] = MessageId.FurnishingBookshelf,
            [12] = MessageId.FurnishingBookshelf,
            [13] = MessageId.FurnishingBookshelf,
            [14] = MessageId.FurnishingBookshelf,
            [15] = MessageId.FurnishingBookshelf,
            [16] = MessageId.FurnishingBookshelf,
            [17] = MessageId.FurnishingBookshelf,
            [18] = MessageId.FurnishingBookshelf,
            [19] = MessageId.FurnishingBookshelf,
            [20] = MessageId.FurnishingBookshelf,
        },
        // canalave_library_2f
        [39] = new()
        {
            [0] = MessageId.FurnishingBookshelf,
            [1] = MessageId.FurnishingBookshelf,
            [2] = MessageId.FurnishingBookshelf,
            [3] = MessageId.FurnishingBookshelf,
            [4] = MessageId.FurnishingBookshelf,
            [5] = MessageId.FurnishingBookshelf,
            [6] = MessageId.FurnishingBookshelf,
            [7] = MessageId.FurnishingBookshelf,
            [8] = MessageId.FurnishingBookshelf,
            [9] = MessageId.FurnishingBookshelf,
            [10] = MessageId.FurnishingBookshelf,
            [11] = MessageId.FurnishingBookshelf,
            [12] = MessageId.FurnishingBookshelf,
            [13] = MessageId.FurnishingBookshelf,
            [14] = MessageId.FurnishingBookshelf,
            [15] = MessageId.FurnishingBookshelf,
            [16] = MessageId.FurnishingBookshelf,
            [17] = MessageId.FurnishingBookshelf,
            [18] = MessageId.FurnishingBookshelf,
            [19] = MessageId.FurnishingBookshelf,
            [21] = MessageId.FurnishingBookshelf,
            [22] = MessageId.FurnishingBookshelf,
            [23] = MessageId.FurnishingBookshelf,
            [24] = MessageId.FurnishingBookshelf,
            [25] = MessageId.FurnishingBookshelf,
            [26] = MessageId.FurnishingBookshelf,
            [27] = MessageId.FurnishingBookshelf,
            [28] = MessageId.FurnishingBookshelf,
            [29] = MessageId.FurnishingBookshelf,
            [30] = MessageId.FurnishingBookshelf,
            [31] = MessageId.FurnishingBookshelf,
            [32] = MessageId.FurnishingBookshelf,
            [33] = MessageId.FurnishingBookshelf,
            [34] = MessageId.FurnishingBookshelf,
        },
        // mining_museum
        [59] = new()
        {
            [6] = MessageId.FurnishingBookshelf,
            [7] = MessageId.FurnishingBookshelf,
            [8] = MessageId.FurnishingBookshelf,
            [9] = MessageId.FurnishingBookshelf,
            [10] = MessageId.FurnishingBookshelf,
            [11] = MessageId.FurnishingBookshelf,
            [12] = MessageId.FurnishingBookshelf,
            [13] = MessageId.FurnishingBookshelf,
            [14] = MessageId.FurnishingBookshelf,
            [15] = MessageId.FurnishingBookshelf,
            [16] = MessageId.FurnishingBookshelf,
            [17] = MessageId.FurnishingBookshelf,
            [18] = MessageId.FurnishingBookshelf,
            [19] = MessageId.FurnishingBookshelf,
            [20] = MessageId.FurnishingBookshelf,
            [21] = MessageId.FurnishingBookshelf,
            [22] = MessageId.FurnishingBookshelf,
            [23] = MessageId.FurnishingBookshelf,
            [24] = MessageId.FurnishingBookshelf,
            [25] = MessageId.FurnishingBookshelf,
            [26] = MessageId.FurnishingBookshelf,
            [27] = MessageId.FurnishingBookshelf,
            [28] = MessageId.FurnishingBookshelf,
            [29] = MessageId.FurnishingBookshelf,
            [30] = MessageId.FurnishingBookshelf,
            [31] = MessageId.FurnishingBookshelf,
        },
        // eterna_city_underground_man_house
        [84] = new()
        {
            [1] = MessageId.FurnishingPc,
        },
        // veilstone_city_gym
        [133] = new()
        {
            [2] = MessageId.FurnishingPoster,
            [3] = MessageId.FurnishingPoster,
            [4] = MessageId.FurnishingPoster,
        },
        // valley_windworks_building
        [201] = new()
        {
            [0] = MessageId.FurnishingPc,
            [1] = MessageId.FurnishingPc,
        },
        // old_chateau_back_middle_west_room
        [300] = new()
        {
            [0] = MessageId.FurnishingTv,
            [1] = MessageId.FurnishingTv,
        },
        // galactic_hq_2f
        [306] = new()
        {
            [6] = MessageId.FurnishingFridge,
            [7] = MessageId.FurnishingSink,
            [8] = MessageId.FurnishingSink,
        },
        // twinleaf_town_rival_house_2f
        [413] = new()
        {
            [1] = MessageId.FurnishingPc,
        },
        // twinleaf_town_player_house_1f
        [414] = new()
        {
            [0] = MessageId.FurnishingTv,
            [1] = MessageId.FurnishingTv,
            [2] = MessageId.FurnishingFridge,
            [3] = MessageId.FurnishingSink,
            [4] = MessageId.FurnishingSink,
        },
        // twinleaf_town_player_house_2f
        [415] = new()
        {
            [1] = MessageId.FurnishingPc,
            [3] = MessageId.FurnishingTv,
            [4] = MessageId.FurnishingTv,
        },
        // sandgem_town_pokemon_research_lab
        [422] = new()
        {
            [0] = MessageId.FurnishingBookshelf,
            [1] = MessageId.FurnishingBookshelf,
            [2] = MessageId.FurnishingBookshelf,
            [3] = MessageId.FurnishingBookshelf,
            [4] = MessageId.FurnishingPc,
            [5] = MessageId.FurnishingFridge,
        },
        // sandgem_town_counterpart_house_2f
        [424] = new()
        {
            [0] = MessageId.FurnishingPc,
        },
        // solaceon_town_pokemon_news_press
        [439] = new()
        {
            [0] = MessageId.FurnishingPc,
        },
    };

    /// <summary>What the bg event at this index of the map shows; null when it is no furnishing.</summary>
    public static MessageId? NameOf(uint map, int index) =>
        ByMap.TryGetValue(map, out var events) && events.TryGetValue(index, out var name) ? name : null;
}
