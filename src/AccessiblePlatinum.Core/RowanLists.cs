namespace AccessiblePlatinum.Core;

/// <summary>
/// Where Rowan's screen keeps its list: in its own structure, which the system
/// holds as the running screen's data while he speaks; the same in every ROM
/// version (pret/pokeplatinum: src/applications/rowan_intro/rowan_intro_app.c).
/// </summary>
internal static class RowanLists
{
    // RowanIntro: choiceBoxState (4 bytes, 1 while a list is open), the list's window inside
    // the structure, the list (a pointer) and its options (a pointer).
    private const int ChoiceBoxStateOffset = 0x2C;
    private const uint ChoiceBoxWindowOffset = 0x30;
    private const int ListMenuOffset = 0x40;
    private const int ChoicesOffset = 0x44;
    private const int Length = 0x48;
    private const uint ListOpen = 1;

    /// <summary>
    /// The list Rowan's screen has open; null when there is none, or the running
    /// screen isn't his. His screen is told by its structure and its list pointing
    /// to each other: the list's window is the one inside the structure, and its
    /// options are the ones the structure points to (plan core/st-09, D2).
    /// </summary>
    public static ListView? Find(IMemory memory, AddressTable addresses)
    {
        var screen = new byte[Length];
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var address)
            || !memory.TryReadBytes(address, screen)
            || LittleEndian.UInt32(screen, ChoiceBoxStateOffset) != ListOpen)
        {
            return null;
        }

        var list = ListMenus.Read(memory, LittleEndian.UInt32(screen, ListMenuOffset));
        return list is not null
            && list.WindowAddress == address + ChoiceBoxWindowOffset
            && list.OptionsAddress == LittleEndian.UInt32(screen, ChoicesOffset)
            ? list
            : null;
    }
}
