namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's layout of a `Menu`, the box of options the start menu and the
/// overworld's Yes/No are drawn with (pret/pokeplatinum, commit 79f40c4: include/menu.h,
/// src/menu.c); its options are a <see cref="StringLists"/>. A trace of the Spanish
/// Platinum found every offset as the decompilation says (plan core/st-17 and plan
/// core/st-18, section 1).
/// </summary>
internal static class Menus
{
    // Menu: the options (a pointer), the window (a pointer), the columns (a byte), how many options a column holds (a byte), the selected one (a byte).
    private const int ChoicesOffset = 0x00;
    private const int WindowOffset = 0x04;
    private const int ColumnsOffset = 0x09;
    private const int CountOffset = 0x0A;
    private const int CursorPosOffset = 0x15;
    private const int Length = 0x16;

    /// <summary>The `Menu` at `address`; null when it isn't in main RAM or can't be read. Its pointers aren't checked.</summary>
    public static MenuView? Read(IMemory memory, uint address)
    {
        var bytes = new byte[Length];
        if (!MainRam.Contains(address) || !memory.TryReadBytes(address, bytes))
        {
            return null;
        }

        return new MenuView(
            LittleEndian.UInt32(bytes, ChoicesOffset),
            LittleEndian.UInt32(bytes, WindowOffset),
            bytes[CountOffset],
            bytes[CursorPosOffset],
            bytes[ColumnsOffset]);
    }
}
