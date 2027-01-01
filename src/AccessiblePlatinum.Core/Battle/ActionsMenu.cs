namespace AccessiblePlatinum.Core;

/// <summary>
/// The actions menu on a battle's touch screen (pret/pokeplatinum, commit 79f40c4:
/// include/battle/battle_subscreen.h, src/battle/battle_subscreen.c). The selection was
/// traced in the Spanish Platinum with the numbers 1, 3 and 6; the rest of the numbers, the
/// button to go back and the Safari Zone come from the decompilation (plan core/st-21, sections 1 and 4).
/// </summary>
internal static class ActionsMenu
{
    // 5 and 6 are the first battle's, with only Fight; 9 and 10, after these, are Pal Park's.
    private const byte FirstMenuNumber = 1;
    private const byte LastMenuNumber = 8;

    // BattleSubscreen: whether the button to go back is where Run was (hasCancelButton); and whether
    // the game will show the selection by itself, or waits for a button (suppressActivationSfx).
    private const uint GoBackButtonOffset = 0x68F;
    private const uint ShowsByItselfOffset = 0x6E0;

    // BattleSystem: the battle's type; this bit, in its first byte, is the Safari Zone.
    private const uint BattleTypeOffset = 0x2C;
    private const byte SafariZone = 1 << 5;

    private const int TopRow = 0;
    private const int BottomRow = 1;
    private const int Columns = 3;

    /// <summary>The actions menu, also with nothing selected; null when there is none or anything can't be read.</summary>
    public static ActionsMenuView? Find(IMemory memory, AddressTable addresses)
    {
        if (BattleSubscreen.Find(memory, addresses) is not { MenuNumber: >= FirstMenuNumber and <= LastMenuNumber } subscreen
            || !memory.TryReadByte(subscreen.Address + GoBackButtonOffset, out var goBackButton)
            || !memory.TryReadByte(subscreen.Address + ShowsByItselfOffset, out var showsByItself)
            || !memory.TryReadByte(subscreen.Battle + BattleTypeOffset, out var battleType))
        {
            return null;
        }

        var selected = subscreen.ShowsCursor ? Place(subscreen.CursorRow, subscreen.CursorColumn) : null;
        if (subscreen.ShowsCursor && selected is null)
        {
            return null;
        }
        return new ActionsMenuView(
            selected,
            waitsForButton: selected is null && showsByItself == 0,
            safariZone: (battleType & SafariZone) != 0,
            goBackButton: goBackButton != 0);
    }

    // Going up, the cursor keeps the column it came from: the whole top row is one option.
    private static ActionPlace? Place(int row, int column) => (row, column) switch
    {
        (TopRow, < Columns) => ActionPlace.Top,
        (BottomRow, 0) => ActionPlace.BottomLeft,
        (BottomRow, 1) => ActionPlace.Bottom,
        (BottomRow, 2) => ActionPlace.BottomRight,
        _ => null,
    };
}
