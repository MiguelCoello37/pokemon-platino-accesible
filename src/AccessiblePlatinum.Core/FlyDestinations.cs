namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's list of fly destinations, matched as `TownMap_GetFlyLocationAtPos` does (pret/pokeplatinum, commit
/// 79f40c4: src/applications/town_map/fly_locations.c): by the map header under the cursor, and the three that take one
/// square of their header by that square too.
/// </summary>
internal static class FlyDestinations
{
    // TownMapAppFlyLocationsManager: the count (2 bytes) and, at 0x08, a pointer to the entries. An entry: the map
    // header (4 bytes), the special number (2) and whether it can be flown to (4).
    private const int ListLength = 0x0C;
    private const int CountOffset = 0x00;
    private const int EntriesOffset = 0x08;
    private const int EntryLength = 0x1C;
    private const int HeaderOffset = 0x00;
    private const int SpecialOffset = 0x0A;
    private const int UnlockedOffset = 0x14;

    // NUM_FLY_LOCATIONS (include/applications/town_map/defs.h).
    private const int Destinations = 20;

    private const ushort Regular = 0;
    private const ushort PalPark = 1;
    private const ushort VictoryRoad = 2;
    private const ushort PokemonLeague = 3;

    private const int PalParkColumn = 9;
    private const int PalParkRow = 28;
    private const int LeagueColumn = 26;
    private const int VictoryRoadRow = 18;
    private const int PokemonLeagueRow = 17;

    /// <summary>The destination on that square, null when the square has none. False when the list can't be read.</summary>
    public static bool TryReadAt(IMemory memory, uint address, uint header, int column, int row, out FlyDestination? destination)
    {
        destination = null;
        var list = new byte[ListLength];
        if (!memory.TryReadBytes(address, list) || LittleEndian.UInt16(list, CountOffset) > Destinations)
        {
            return false;
        }

        var entries = new byte[LittleEndian.UInt16(list, CountOffset) * EntryLength];
        if (!memory.TryReadBytes(LittleEndian.UInt32(list, EntriesOffset), entries))
        {
            return false;
        }

        for (var at = 0; at < entries.Length; at += EntryLength)
        {
            var special = LittleEndian.UInt16(entries, at + SpecialOffset);
            if (LittleEndian.UInt32(entries, at + HeaderOffset) == header && IsOn(special, column, row))
            {
                destination = new FlyDestination(LittleEndian.UInt32(entries, at + UnlockedOffset) != 0, special == PalPark);
                return true;
            }
        }

        return true;
    }

    private static bool IsOn(ushort special, int column, int row) => special switch
    {
        Regular => true,
        PalPark => column == PalParkColumn && row == PalParkRow,
        VictoryRoad => column == LeagueColumn && row == VictoryRoadRow,
        PokemonLeague => column == LeagueColumn && row == PokemonLeagueRow,
        _ => false,
    };
}
