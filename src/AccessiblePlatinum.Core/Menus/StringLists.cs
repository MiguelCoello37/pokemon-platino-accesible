namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's layout of a menu's options, a `StringList` (pret/pokeplatinum:
/// include/string_list.h), shared by the lists and the start menu.
/// </summary>
internal static class StringLists
{
    // One option every 8 bytes, its String (a pointer) first.
    private const uint OptionSize = 8;

    // The value of an option that is a heading: the cursor skips it (pret/pokeplatinum: LIST_HEADER, -3).
    private const uint HeadingValue = 0xFFFFFFFD;

    /// <summary>Whether the option at `index` is a heading: text the list shows that can't be selected.</summary>
    public static bool IsHeading(IMemory memory, uint options, int index)
    {
        var value = new byte[4];
        return memory.TryReadBytes(options + (OptionSize * (uint)index) + 4, value) && LittleEndian.UInt32(value, 0) == HeadingValue;
    }

    /// <summary>The characters of the option at `index` of the options at `options`; null when they can't be read.</summary>
    public static ushort[]? ReadOption(IMemory memory, uint options, int index) =>
        MainRam.TryReadPointer(memory, options + (OptionSize * (uint)index), out var text)
            ? GameString.Read(memory, text)
            : null;
}
