namespace AccessiblePlatinum.Core;

/// <summary>
/// The overworld's running task: the `FieldSystem` the system runs, its task, and
/// the task's data, which the start menu and the scripts each keep there
/// (pret/pokeplatinum, commit 79f40c4: src/field_task.c, src/overlay005/fieldmap.c;
/// plan core/st-17, section 1, and plan core/st-18, section 1).
/// </summary>
internal static class OverworldTask
{
    // FieldSystem: its BgConfig (a pointer) and the running task (a pointer).
    private const uint BgConfigOffset = 0x08;
    private const uint TaskOffset = 0x10;

    // FieldTask: its data (a pointer), and the FieldSystem it runs in (a pointer).
    private const int TaskDataOffset = 0x0C;
    private const int TaskFieldSysOffset = 0x18;
    private const int TaskLength = 0x1C;

    /// <summary>
    /// The data of the task the overworld runs, and the overworld's `FieldSystem`;
    /// false when there is none, or the task doesn't run in the screen the system runs,
    /// or anything can't be read. The data may point anywhere: its reader checks it.
    /// </summary>
    public static bool TryFind(IMemory memory, AddressTable addresses, out uint fieldSystem, out uint data)
    {
        data = 0;
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out fieldSystem)
            || !MainRam.TryReadPointer(memory, fieldSystem + TaskOffset, out var task))
        {
            return false;
        }

        var taskBytes = new byte[TaskLength];
        if (!memory.TryReadBytes(task, taskBytes) || LittleEndian.UInt32(taskBytes, TaskFieldSysOffset) != fieldSystem)
        {
            return false;
        }

        data = LittleEndian.UInt32(taskBytes, TaskDataOffset);
        return true;
    }

    /// <summary>The `BgConfig` of the overworld's `FieldSystem`, which its windows point to while open.</summary>
    public static bool TryReadBgConfig(IMemory memory, uint fieldSystem, out uint bgConfig) =>
        MainRam.TryReadPointer(memory, fieldSystem + BgConfigOffset, out bgConfig);
}
