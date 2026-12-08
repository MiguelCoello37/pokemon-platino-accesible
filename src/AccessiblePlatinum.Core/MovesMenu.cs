namespace AccessiblePlatinum.Core;

/// <summary>
/// Where a battle keeps its moves menu: the battle's `BattleSystem` is the running
/// screen's data, and points to its touch screen, a `BattleSubscreen`, which holds the
/// menu (pret/pokeplatinum, commit 79f40c4: include/battle/battle_subscreen.h,
/// include/struct_defs/battle_system.h, src/battle/battle_subscreen.c). The offsets
/// are the ones a trace of the Spanish Platinum found (plan core/st-20, section 1). A new
/// ROM version checks the menu's number and the cursor first: they are 0x20 further than
/// the decompilation suggests.
/// </summary>
internal static class MovesMenu
{
    // BattleSystem: its subscreen (a pointer).
    private const uint SubscreenOffset = 0x19C;

    // BattleSubscreen: the BattleSystem it belongs to (a pointer); the 4 move numbers (2 bytes each, 0 is an
    // empty slot); the PP left, then the PP maximum (4 of 1 byte each).
    private const int BattleSystemOffset = 0x00;
    private const int MovesOffset = 0x1C;
    private const int PpLeftOffset = 0x24;
    private const int PpMaximumOffset = 0x28;
    private const int MovesLength = 0x2C;
    private const int MoveNumberLength = 2;

    // BattleSubscreen: which menu is on it (activeMenuConfigIndex), and the cursor: whether it shows, its row and column.
    // Both are 0x20 further than the decompilation's unused fields suggest (unused_6A0).
    private const uint MenuNumberOffset = 0x68B;
    private const uint CursorOffset = 0x6DC;
    private const int CursorLength = 3;
    private const int CursorShownOffset = 0;
    private const int CursorRowOffset = 1;
    private const int CursorColumnOffset = 2;
    private const byte MovesMenuNumber = 11;
    private const byte CursorShown = 1;

    // The two rows of moves, and under them the button to go back, which takes either column.
    private const int Columns = 2;
    private const int GoBackRow = 2;

    /// <summary>
    /// The moves menu, with what it shows selected; null when there is none, when it
    /// shows nothing selected, or when anything can't be read. The subscreen is told by
    /// pointing back to the battle: of all the battle's structures, only it does.
    /// </summary>
    public static MovesMenuView? Find(IMemory memory, AddressTable addresses)
    {
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var battle)
            || !MainRam.TryReadPointer(memory, battle + SubscreenOffset, out var subscreen)
            || !memory.TryReadByte(subscreen + MenuNumberOffset, out var menuNumber)
            || menuNumber != MovesMenuNumber)
        {
            return null;
        }
        var cursor = new byte[CursorLength];
        var moves = new byte[MovesLength];
        if (!memory.TryReadBytes(subscreen + CursorOffset, cursor)
            || cursor[CursorShownOffset] != CursorShown || cursor[CursorRowOffset] > GoBackRow || cursor[CursorColumnOffset] >= Columns
            || !memory.TryReadBytes(subscreen, moves)
            || LittleEndian.UInt32(moves, BattleSystemOffset) != battle)
        {
            return null;
        }
        if (cursor[CursorRowOffset] == GoBackRow)
        {
            return new MovesMenuView(MovesMenuView.GoBackOption, 0, 0, 0);
        }
        var slot = (cursor[CursorRowOffset] * Columns) + cursor[CursorColumnOffset];
        return new MovesMenuView(
            slot,
            LittleEndian.UInt16(moves, MovesOffset + (slot * MoveNumberLength)),
            moves[PpLeftOffset + slot],
            moves[PpMaximumOffset + slot]);
    }
}
