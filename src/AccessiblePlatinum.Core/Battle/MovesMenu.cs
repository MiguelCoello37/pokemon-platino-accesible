namespace AccessiblePlatinum.Core;

/// <summary>
/// The moves menu on a battle's touch screen (pret/pokeplatinum, commit 79f40c4:
/// include/battle/battle_subscreen.h; plan core/st-20, section 1).
/// </summary>
internal static class MovesMenu
{
    private const byte MenuNumber = 11;

    // BattleSubscreen: the 4 move numbers (2 bytes each, 0 is an empty slot); the PP left, then the PP maximum
    // (4 of 1 byte each).
    private const int MovesOffset = 0x1C;
    private const int PpLeftOffset = 0x24;
    private const int PpMaximumOffset = 0x28;
    private const int MovesLength = 0x2C;
    private const int MoveNumberLength = 2;

    // The two rows of moves, and under them the button to go back, which takes either column.
    private const int Columns = 2;
    private const int GoBackRow = 2;

    /// <summary>
    /// The moves menu, with what it shows selected; null when there is none, when it
    /// shows nothing selected, or when anything can't be read.
    /// </summary>
    public static MovesMenuView? Find(IMemory memory, AddressTable addresses)
    {
        var moves = new byte[MovesLength];
        if (BattleSubscreen.Find(memory, addresses) is not { MenuNumber: MenuNumber, ShowsCursor: true } subscreen
            || subscreen.CursorRow > GoBackRow || subscreen.CursorColumn >= Columns
            || !memory.TryReadBytes(subscreen.Address, moves))
        {
            return null;
        }
        if (subscreen.CursorRow == GoBackRow)
        {
            return new MovesMenuView(MovesMenuView.GoBackOption, 0, 0, 0);
        }
        var slot = (subscreen.CursorRow * Columns) + subscreen.CursorColumn;
        return new MovesMenuView(
            slot,
            LittleEndian.UInt16(moves, MovesOffset + (slot * MoveNumberLength)),
            moves[PpLeftOffset + slot],
            moves[PpMaximumOffset + slot]);
    }
}
