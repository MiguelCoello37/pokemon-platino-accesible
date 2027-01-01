using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The arguments of the tasks of the game's main task manager (`SysTaskManager` and `SysTask` in
/// pret/pokeplatinum, commit 79f40c4: include/sys_task_manager.h). Some screens live only in one of them.
/// </summary>
internal static class MainTasks
{
    // SysTaskManager: how many tasks it can hold (2 bytes), and the sentinel task its list starts and ends at.
    private const uint MaximumOffset = 0x00;
    private const uint SentinelOffset = 0x04;

    // SysTask: the next one, and its argument.
    private const uint NextOffset = 0x08;
    private const uint ParamOffset = 0x10;

    /// <summary>
    /// The arguments that point into main RAM. The walk stops at the sentinel, at a link it can't follow and
    /// after as many tasks as the manager can hold, so a list being rewritten never loops.
    /// </summary>
    public static IEnumerable<uint> Arguments(IMemory memory, AddressTable addresses)
    {
        var bytes = new byte[2];
        if (!MainRam.TryReadPointer(memory, addresses.MainTaskManager, out var manager)
            || !memory.TryReadBytes(manager + MaximumOffset, bytes))
        {
            yield break;
        }

        var maximum = LittleEndian.UInt16(bytes, 0);
        var sentinel = manager + SentinelOffset;
        var task = sentinel;
        for (var i = 0; i < maximum; i++)
        {
            if (!MainRam.TryReadPointer(memory, task + NextOffset, out task) || task == sentinel)
            {
                yield break;
            }

            if (MainRam.TryReadPointer(memory, task + ParamOffset, out var argument))
            {
                yield return argument;
            }
        }
    }
}
