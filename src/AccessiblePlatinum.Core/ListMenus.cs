namespace AccessiblePlatinum.Core;

/// <summary>What a list holds: where its window and options are, how many options, the selected one and its text.</summary>
internal sealed class ListView
{
    public ListView(uint windowAddress, uint optionsAddress, int count, int selected, string selectedText)
    {
        WindowAddress = windowAddress;
        OptionsAddress = optionsAddress;
        Count = count;
        Selected = selected;
        SelectedText = selectedText;
    }

    /// <summary>The address of the window the list is drawn in.</summary>
    public uint WindowAddress { get; }

    /// <summary>The address of its options.</summary>
    public uint OptionsAddress { get; }

    public int Count { get; }

    /// <summary>The selected option, from 0.</summary>
    public int Selected { get; }

    public string SelectedText { get; }

    public bool SelectedIsFirst => Selected == 0;

    public bool SelectedIsLast => Selected == Count - 1;
}

/// <summary>
/// The game's layout of a list, a `ListMenu`, and of its options, a `StringList`;
/// the same in every ROM version (pret/pokeplatinum: include/list_menu.h,
/// src/list_menu.c, include/string_list.h).
/// </summary>
internal static class ListMenus
{
    // ListMenu: the options (a pointer), the window (a pointer), the number of options (2 bytes),
    // and listPos and cursorPos (2 bytes each), whose sum is the selected option. The decompilation's
    // field names put listPos at 0x28; a trace of the user's game found it at 0x2C (plan core/st-09, section 1).
    private const int OptionsOffset = 0x00;
    private const int WindowOffset = 0x0C;
    private const int CountOffset = 0x10;
    private const int ListPosOffset = 0x2C;
    private const int CursorPosOffset = 0x2E;
    private const int Length = 0x30;

    // StringList: one option every 8 bytes, its String (a pointer) first.
    private const uint OptionSize = 8;

    /// <summary>
    /// The list at `address`; null when a pointer is outside main RAM, there are no
    /// options, the selected one is past the last, or its text can't be read.
    /// </summary>
    public static ListView? Read(IMemory memory, uint address)
    {
        var bytes = new byte[Length];
        if (!MainRam.Contains(address) || !memory.TryReadBytes(address, bytes))
        {
            return null;
        }

        var options = LittleEndian.UInt32(bytes, OptionsOffset);
        var window = LittleEndian.UInt32(bytes, WindowOffset);
        var count = LittleEndian.UInt16(bytes, CountOffset);
        var selected = LittleEndian.UInt16(bytes, ListPosOffset) + LittleEndian.UInt16(bytes, CursorPosOffset);
        if (!MainRam.Contains(options) || !MainRam.Contains(window) || count == 0 || selected >= count
            || !MainRam.TryReadPointer(memory, options + (OptionSize * (uint)selected), out var text)
            || GameString.Read(memory, text) is not { } characters)
        {
            return null;
        }

        return new ListView(window, options, count, selected, GameText.Speech(characters, 0, characters.Length));
    }
}
