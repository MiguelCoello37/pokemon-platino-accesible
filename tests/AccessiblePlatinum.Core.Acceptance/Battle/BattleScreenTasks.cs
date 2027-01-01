namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The main task manager's list as the battle's party screens and its Bag leave it, shared by their fakes: two other tasks of
/// the battle first, one with no argument and one whose argument isn't the screen's, and then the screen's, which
/// is gone when the screen closes (docs/implementation/forget-move-screen.md).
/// </summary>
internal static class BattleScreenTasks
{
    private const uint TaskManagerPointer = 0x021BF894;
    private const int MaximumTasks = 160;

    public static uint[] Allocate(FakeMemory memory)
    {
        var tasks = new uint[3];
        for (var i = 0; i < tasks.Length; i++)
        {
            tasks[i] = memory.Allocate(0x20);
        }

        return tasks;
    }

    public static void WriteManager(FakeMemory memory, uint manager)
    {
        memory.WriteUInt32(TaskManagerPointer, manager);
        memory.WriteUInt16(manager, MaximumTasks);
    }

    public static void Link(FakeMemory memory, uint manager, uint[] tasks, uint battleContext, uint screen, bool withScreen)
    {
        var sentinel = manager + 0x04;
        var linked = withScreen ? tasks : tasks[..2];
        var previous = sentinel;
        foreach (var task in linked)
        {
            memory.WriteUInt32(previous + 0x08, task);
            previous = task;
        }

        memory.WriteUInt32(previous + 0x08, sentinel);
        memory.WriteUInt32(tasks[0] + 0x10, 0);
        memory.WriteUInt32(tasks[1] + 0x10, battleContext);
        memory.WriteUInt32(tasks[2] + 0x10, screen);
    }
}
