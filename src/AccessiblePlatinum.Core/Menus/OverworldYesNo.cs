namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the overworld keeps the Yes/No of saving and of conversations: the
/// running task's data is the script's `ScriptManager`, whose `ctrlUI` is the
/// Yes/No's `Menu` (pret/pokeplatinum, commit 79f40c4: src/scrcmd.c, src/menu.c,
/// src/script_manager.c). A trace of the Spanish Platinum found every offset as the
/// decompilation says (plan core/st-18, section 1).
/// </summary>
internal static class OverworldYesNo
{
    // ScriptManager: a magic number first, then ctrlUI (a pointer) at 0x24.
    private const int MagicOffset = 0x00;
    private const int CtrlUiOffset = 0x24;
    private const int ScriptManagerLength = 0x28;

    /// <summary>
    /// The Yes/No the overworld has open; null when there is none, or when anything
    /// can't be read. It is told by its structures (plan core/st-18, D1): the task's
    /// data is a script's manager, the `Menu` it points to has two options, one of them
    /// selected, and its window is drawn on the overworld's layers. Answering empties the
    /// window and leaves `ctrlUI` pointing at the freed `Menu`: the window tells open from closed.
    /// </summary>
    public static ListView? Find(IMemory memory, AddressTable addresses)
    {
        if (!OverworldTask.TryFind(memory, addresses, out var fieldSystem, out var scriptManager)
            || !OverworldTask.TryReadBgConfig(memory, fieldSystem, out var bgConfig))
        {
            return null;
        }

        var bytes = new byte[ScriptManagerLength];
        if (!MainRam.Contains(scriptManager) || !memory.TryReadBytes(scriptManager, bytes)
            || LittleEndian.UInt32(bytes, MagicOffset) != RunningScript.ManagerMagic)
        {
            return null;
        }

        return YesNoMenus.Read(memory, LittleEndian.UInt32(bytes, CtrlUiOffset), bgConfig);
    }
}
