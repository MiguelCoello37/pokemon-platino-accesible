namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the overworld keeps its start menu: the data of its running task, a
/// `StartMenu`, which holds a `Menu` (pret/pokeplatinum, commit 79f40c4:
/// src/start_menu.c, src/menu.c, src/field_task.c, src/overlay005/fieldmap.c). The
/// layout is the decompilation's; a trace of the Spanish Platinum found every
/// offset and state as it says (plan core/st-17, section 1). A new ROM version
/// checks the two states first.
/// </summary>
internal static class StartMenu
{
    // FieldSystem: the running task (a pointer).
    private const uint TaskOffset = 0x10;

    // FieldTask: its data (a pointer), here the StartMenu, and the FieldSystem it runs in (a pointer).
    private const int TaskDataOffset = 0x0C;
    private const int TaskFieldSysOffset = 0x18;
    private const int TaskLength = 0x1C;

    // StartMenu: its window first, inside it; the menu (a pointer), the options (a pointer), the selected
    // option (2 bytes), the state (2 bytes), and which option each one is (a byte each).
    private const int MenuOffset = 0x20;
    private const int OptionsOffset = 0x24;
    private const int CursorPosOffset = 0x28;
    private const int StateOffset = 0x2A;
    private const int OptionIdsOffset = 0x30;
    private const int StartMenuLength = 0x37;

    // Menu: the options (a pointer), the window (a pointer), how many options (a byte).
    private const int ChoicesOffset = 0x00;
    private const int WindowOffset = 0x04;
    private const int CountOffset = 0x0A;
    private const int MenuLength = 0x0B;

    /// <summary>The most options the start menu has: Pokédex, Pokémon, Bag, trainer card, save, options and exit.</summary>
    private const int MaxOptions = 7;

    // While the player can choose; and back from an option's screen, while the picture fades in with the menu drawn (plan core/st-17, D2).
    private const ushort StateChoosing = 1;
    private const ushort StateFadingIn = 14;

    // The trainer card's number among the options (START_MENU_ITEM_TRAINER_CARD).
    private const byte TrainerCardOption = 3;

    /// <summary>
    /// The start menu the overworld has open; null when there is none, or when
    /// anything can't be read. The menu is told by its structures pointing to each
    /// other (plan core/st-17, D1): the task runs in the screen the system runs, the menu's window is
    /// the start menu's own, and both hold the same options.
    /// </summary>
    public static StartMenuView? Find(IMemory memory, AddressTable addresses)
    {
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var screen)
            || !MainRam.TryReadPointer(memory, screen + TaskOffset, out var task))
        {
            return null;
        }

        var taskBytes = new byte[TaskLength];
        if (!memory.TryReadBytes(task, taskBytes) || LittleEndian.UInt32(taskBytes, TaskFieldSysOffset) != screen)
        {
            return null;
        }

        var startMenu = LittleEndian.UInt32(taskBytes, TaskDataOffset);
        var bytes = new byte[StartMenuLength];
        if (!MainRam.Contains(startMenu) || !memory.TryReadBytes(startMenu, bytes))
        {
            return null;
        }

        var state = LittleEndian.UInt16(bytes, StateOffset);
        var menu = LittleEndian.UInt32(bytes, MenuOffset);
        var options = LittleEndian.UInt32(bytes, OptionsOffset);
        var selected = LittleEndian.UInt16(bytes, CursorPosOffset);
        var menuBytes = new byte[MenuLength];
        if ((state != StateChoosing && state != StateFadingIn)
            || !MainRam.Contains(menu) || !MainRam.Contains(options) || !memory.TryReadBytes(menu, menuBytes))
        {
            return null;
        }

        var count = menuBytes[CountOffset];
        if (LittleEndian.UInt32(menuBytes, WindowOffset) != startMenu
            || LittleEndian.UInt32(menuBytes, ChoicesOffset) != options
            || count > MaxOptions || selected >= count
            || StringLists.ReadOption(memory, options, selected) is not { } characters)
        {
            return null;
        }

        return new StartMenuView(selected, bytes[OptionIdsOffset + selected] == TrainerCardOption, characters);
    }
}
