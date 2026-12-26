namespace AccessiblePlatinum.Core;

/// <summary>
/// The script the overworld runs: the running task's data is then a `ScriptManager` (pret/pokeplatinum, commit
/// 79f40c4: src/script_manager.c; docs/implementation/starting-to-surf.md).
/// </summary>
internal static class RunningScript
{
    /// <summary>The number a `ScriptManager` starts with.</summary>
    public const uint ManagerMagic = 0x3643F;

    private const int ScriptIdOffset = 0x0A;
    private const int HeadLength = 0x0C;

    /// <summary>The number of the script; null when the task isn't a script, or there is none, or it can't be read.</summary>
    public static int? Read(IMemory memory, AddressTable addresses)
    {
        var head = new byte[HeadLength];
        return OverworldTask.TryFind(memory, addresses, out _, out var data)
            && MainRam.Contains(data) && memory.TryReadBytes(data, head)
            && LittleEndian.UInt32(head, 0) == ManagerMagic
            ? LittleEndian.UInt16(head, ScriptIdOffset)
            : null;
    }
}
