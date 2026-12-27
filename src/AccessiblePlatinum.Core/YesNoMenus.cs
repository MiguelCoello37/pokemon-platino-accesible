namespace AccessiblePlatinum.Core;

/// <summary>A Yes/No drawn with a `Menu`, whichever screen asks it (pret/pokeplatinum, commit 79f40c4: src/menu.c).</summary>
internal static class YesNoMenus
{
    // Window (include/bg_window.h): its BgConfig (a pointer), the asking screen's while open, 0 once answered.
    private const uint WindowBgConfigOffset = 0x00;

    private const int Answers = 2;

    /// <summary>
    /// The `Menu` at `menuAddress` when it has two options, one selected, and its window is drawn on `bgConfig`; null
    /// otherwise, or when anything can't be read. Answering empties the window and leaves the `Menu` pointed at.
    /// </summary>
    public static ListView? Read(IMemory memory, uint menuAddress, uint bgConfig)
    {
        if (Menus.Read(memory, menuAddress) is not { } menu
            || menu.Count != Answers || menu.CursorPos >= Answers
            || !MainRam.Contains(menu.Window) || !MainRam.Contains(menu.Choices)
            || !MainRam.TryReadPointer(memory, menu.Window + WindowBgConfigOffset, out var windowBgConfig)
            || windowBgConfig != bgConfig
            || StringLists.ReadOption(memory, menu.Choices, menu.CursorPos) is not { } characters)
        {
            return null;
        }

        return new ListView(menu.Window, menu.Choices, Answers, menu.CursorPos, characters);
    }
}
