namespace AccessiblePlatinum.Core;

/// <summary>
/// The region map that Fly, the Map of the Bag and the wall map open, as the game keeps it (pret/pokeplatinum, commit
/// 79f40c4: src/applications/town_map; docs/implementation/region-map.md). It runs over the overworld and is told apart
/// by its data pointing back to its arguments. Found in the Spanish Platinum only.
/// </summary>
internal static class RegionMapScreen
{
    // TownMapAppData: the mode (a byte), the main state and the player's square (4 bytes each), the context that is
    // the application's arguments, the graphics manager and the name under the cursor, a `String` (pointers).
    private const int DataLength = 0x8C;
    private const int ModeOffset = 0x00;
    private const int StateOffset = 0x08;
    private const int PlayerColumnOffset = 0x20;
    private const int PlayerRowOffset = 0x24;
    private const int ContextOffset = 0x2C;
    private const int GraphicsOffset = 0x34;
    private const int NameOffset = 0x88;

    // TownMapGraphicsManager: the stage of the cursor's movement (a byte), the cursor's square and the map header
    // under it (4 bytes each), the fly destinations and the cursor's block, 0 for none (pointers).
    private const int GraphicsLength = 0xA4;
    private const int StageOffset = 0x13;
    private const int ColumnOffset = 0x18;
    private const int RowOffset = 0x1C;
    private const int HeaderOffset = 0x20;
    private const int DestinationsOffset = 0x9C;
    private const int BlockOffset = 0xA0;

    private const byte FlyMode = 1;
    private const byte LastMode = 2;

    // With everything written: fading in and in the main loop. Before them it is opening, after them closing.
    private const uint FadingIn = 3;
    private const uint MainLoop = 4;

    // The stages under this one have the name written (traced, plan core/st-75, D1).
    private const byte WritingStage = 2;

    /// <summary>The map on screen; null when there is none or it can't be read.</summary>
    public static RegionMapView? Find(IMemory memory, AddressTable addresses)
    {
        var data = new byte[DataLength];
        var graphics = new byte[GraphicsLength];
        if (OverworldApplication.Find(memory, addresses) is not { } screen
            || !memory.TryReadBytes(screen.Data, data)
            || LittleEndian.UInt32(data, ContextOffset) != screen.Arguments
            || data[ModeOffset] > LastMode
            || LittleEndian.UInt32(data, StateOffset) is not (FadingIn or MainLoop)
            || !memory.TryReadBytes(LittleEndian.UInt32(data, GraphicsOffset), graphics))
        {
            return null;
        }

        var fly = data[ModeOffset] == FlyMode;
        var hasName = LittleEndian.UInt32(graphics, BlockOffset) != 0;
        var name = hasName ? GameString.Read(memory, LittleEndian.UInt32(data, NameOffset)) : null;
        if (graphics[StageOffset] >= WritingStage || name is { Length: 0 })
        {
            return new RegionMapView(fly, null);
        }

        var column = (int)LittleEndian.UInt32(graphics, ColumnOffset);
        var row = (int)LittleEndian.UInt32(graphics, RowOffset);
        if (!FlyDestinations.TryReadAt(memory, LittleEndian.UInt32(graphics, DestinationsOffset),
            LittleEndian.UInt32(graphics, HeaderOffset), column, row, out var destination))
        {
            return null;
        }

        var playerIsHere = column == (int)LittleEndian.UInt32(data, PlayerColumnOffset)
            && row == (int)LittleEndian.UInt32(data, PlayerRowOffset);
        return new RegionMapView(fly, new RegionMapSquare(column, row, playerIsHere, hasName, name, destination));
    }
}
