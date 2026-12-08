namespace AccessiblePlatinum.Core;

/// <summary>
/// A battle's touch screen: the battle's `BattleSystem` is the running screen's data,
/// and points to its `BattleSubscreen`, which holds the menu on it and the cursor
/// (pret/pokeplatinum, commit 79f40c4: include/battle/battle_subscreen.h,
/// include/struct_defs/battle_system.h, src/battle/battle_subscreen.c). The offsets
/// are the ones a trace of the Spanish Platinum found (plan core/st-20, section 1). A new
/// ROM version checks the menu's number and the cursor first: they are 0x20 further than
/// the decompilation suggests.
/// </summary>
internal sealed class BattleSubscreen
{
    // BattleSystem: its subscreen (a pointer).
    private const uint SubscreenOffset = 0x19C;

    // BattleSubscreen: the BattleSystem it belongs to (a pointer); which menu is on it (activeMenuConfigIndex);
    // and the cursor: whether it shows, its row and column. The last two are 0x20 further than the
    // decompilation's unused fields suggest (unused_6A0).
    private const uint BattleSystemOffset = 0x00;
    private const uint MenuNumberOffset = 0x68B;
    private const uint CursorOffset = 0x6DC;
    private const int CursorLength = 3;
    private const int CursorShownOffset = 0;
    private const int CursorRowOffset = 1;
    private const int CursorColumnOffset = 2;
    private const byte CursorShown = 1;

    private BattleSubscreen(uint battle, uint address, byte menuNumber, byte[] cursor)
    {
        Battle = battle;
        Address = address;
        MenuNumber = menuNumber;
        ShowsCursor = cursor[CursorShownOffset] == CursorShown;
        CursorRow = cursor[CursorRowOffset];
        CursorColumn = cursor[CursorColumnOffset];
    }

    /// <summary>The address of its `BattleSystem`.</summary>
    public uint Battle { get; }

    public uint Address { get; }

    public byte MenuNumber { get; }

    /// <summary>Whether the menu shows an option selected; without it, the row and the column mean nothing.</summary>
    public bool ShowsCursor { get; }

    public int CursorRow { get; }

    public int CursorColumn { get; }

    /// <summary>
    /// The subscreen of the battle on screen; null when there is none or it can't be read. It
    /// is told by pointing back to the battle: of all the battle's structures, only it does.
    /// </summary>
    public static BattleSubscreen? Find(IMemory memory, AddressTable addresses)
    {
        var cursor = new byte[CursorLength];
        return MainRam.TryReadPointer(memory, addresses.ScreenData, out var battle)
            && MainRam.TryReadPointer(memory, battle + SubscreenOffset, out var address)
            && MainRam.TryReadPointer(memory, address + BattleSystemOffset, out var owner)
            && owner == battle
            && memory.TryReadByte(address + MenuNumberOffset, out var menuNumber)
            && memory.TryReadBytes(address + CursorOffset, cursor)
            ? new BattleSubscreen(battle, address, menuNumber, cursor)
            : null;
    }
}
