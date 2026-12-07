namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's layout of a menu's options, a `StringList` (pret/pokeplatinum:
/// include/string_list.h), shared by the lists and the start menu.
/// </summary>
internal static class StringLists
{
    // One option every 8 bytes, its String (a pointer) first.
    private const uint OptionSize = 8;

    /// <summary>The characters of the option at `index` of the options at `options`; null when they can't be read.</summary>
    public static ushort[]? ReadOption(IMemory memory, uint options, int index) =>
        MainRam.TryReadPointer(memory, options + (OptionSize * (uint)index), out var text)
            ? GameString.Read(memory, text)
            : null;
}
