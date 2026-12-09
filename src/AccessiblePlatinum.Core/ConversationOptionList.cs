namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the overworld keeps the option list of a conversation other than Yes and No: the running
/// task's data is the script's `ScriptManager`, whose `fieldMenuMan` is a `FieldMenuManager` that shows
/// a `Menu` (one column or several) or a `ListMenu` (longer than the screen) in its own window
/// (pret/pokeplatinum, commit 79f40c4: src/scrcmd.c, src/overlay005/field_menu.c, src/menu.c). A trace of
/// the Spanish Platinum found these offsets as the decompilation says (plan core/st-42, section 1).
/// </summary>
internal static class ConversationOptionList
{
    private const uint ScriptManagerMagic = 0x3643F;
    private const int MagicOffset = 0x00;
    private const int FieldMenuManagerOffset = 0x10;
    private const int ScriptManagerLength = 0x14;

    // FieldMenuManager: its FieldSystem (a pointer) first, then its own window (a Window, whose first field
    // is its BgConfig), the `Menu` it shows as one (a pointer) and the `ListMenu` it shows as one (a pointer).
    private const int FieldSystemOffset = 0x00;
    private const uint WindowOffset = 0x08;
    private const int MenuOffset = 0xB8;
    private const int ListMenuOffset = 0x1BC;
    private const int ManagerLength = 0x1C0;

    /// <summary>
    /// The conversation's option list on screen; null when there is none, or when anything can't be read.
    /// It is told by its structures (plan core/st-42, D1): the task's data is a script's manager, whose
    /// field menu manager belongs to the overworld and whose window is drawn on the overworld's layers, and
    /// the list it shows is drawn in that window. Choosing empties the window and leaves the manager pointing
    /// at freed memory: the window tells open from closed.
    /// </summary>
    public static ListView? Find(IMemory memory, AddressTable addresses)
    {
        if (!OverworldTask.TryFind(memory, addresses, out var fieldSystem, out var scriptManager)
            || !OverworldTask.TryReadBgConfig(memory, fieldSystem, out var bgConfig))
        {
            return null;
        }

        var scriptBytes = new byte[ScriptManagerLength];
        if (!MainRam.Contains(scriptManager) || !memory.TryReadBytes(scriptManager, scriptBytes)
            || LittleEndian.UInt32(scriptBytes, MagicOffset) != ScriptManagerMagic)
        {
            return null;
        }

        var manager = LittleEndian.UInt32(scriptBytes, FieldMenuManagerOffset);
        var managerBytes = new byte[ManagerLength];
        if (!MainRam.Contains(manager) || !memory.TryReadBytes(manager, managerBytes)
            || LittleEndian.UInt32(managerBytes, FieldSystemOffset) != fieldSystem
            || !MainRam.TryReadPointer(memory, manager + WindowOffset, out var windowBgConfig)
            || windowBgConfig != bgConfig)
        {
            return null;
        }

        var window = manager + WindowOffset;
        return ReadMenu(memory, LittleEndian.UInt32(managerBytes, MenuOffset), window)
            ?? ReadListMenu(memory, LittleEndian.UInt32(managerBytes, ListMenuOffset), window);
    }

    // The game shows 8 options of a ListMenu at most (plan core/st-42, section 1): a shorter one has no page to turn.
    // Not traced: the number the template says it shows is at an offset nobody has read yet.
    private const int MostShown = 8;

    private static ListView? ReadListMenu(IMemory memory, uint address, uint window) =>
        ListMenus.Read(memory, address) is { } list && list.WindowAddress == window
            ? (list.Count > MostShown ? list.TurningPages() : list)
            : null;

    private static ListView? ReadMenu(IMemory memory, uint address, uint window)
    {
        if (Menus.Read(memory, address) is not { } menu || menu.Window != window || menu.Columns < 1 || menu.Count < 1)
        {
            return null;
        }

        var count = menu.Count * menu.Columns;
        return menu.CursorPos < count && StringLists.ReadOption(memory, menu.Choices, menu.CursorPos) is { } characters
            ? new ListView(window, menu.Choices, count, menu.CursorPos, characters, menu.Columns)
            : null;
    }
}
