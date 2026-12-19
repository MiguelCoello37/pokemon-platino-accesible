namespace AccessiblePlatinum.Core;

/// <summary>
/// The application the game runs over the overworld, as the Bag and the team screen: only the `FieldSystem`
/// leads to it (pret/pokeplatinum, commit 79f40c4: src/field_system.c). Its arguments and its state are its
/// manager's; its data is also the running screen's data.
/// </summary>
internal sealed class OverworldApplication
{
    // FieldSystem: its process manager (a pointer); FieldProcessManager: its child (a pointer), the ApplicationManager.
    private const uint ProcessManagerOffset = 0x00;
    private const uint ChildOffset = 0x04;

    // ApplicationManager: execState, procState (4 bytes each), then the arguments and the data (pointers).
    private const uint ManagerOffset = 0x10;
    private const int ManagerLength = 0x10;
    private const int ExecStateOffset = 0x00;
    private const int ProcStateOffset = 0x04;
    private const int ArgumentsOffset = 0x08;
    private const int DataOffset = 0x0C;

    // execState while the application's main function runs.
    private const uint Running = 2;

    private OverworldApplication(uint fieldSystem, uint data, uint arguments, uint state)
    {
        FieldSystem = fieldSystem;
        Data = data;
        Arguments = arguments;
        State = state;
    }

    public uint FieldSystem { get; }

    public uint Data { get; }

    public uint Arguments { get; }

    /// <summary>The application's own state (its `procState`).</summary>
    public uint State { get; }

    /// <summary>The one that is running and is the running screen; null when there is none, or when anything can't be read.</summary>
    public static OverworldApplication? Find(IMemory memory, AddressTable addresses) =>
        FindChild(memory, addresses) is { } child
            && MainRam.TryReadPointer(memory, addresses.ScreenData, out var data)
            && child.Data == data
            ? child
            : null;

    /// <summary>
    /// The child that is running, whether or not the game made its data the running screen's: the PC doesn't
    /// (docs/implementation/pc-boxes.md), so its module tells it from the others by its own structures.
    /// </summary>
    public static OverworldApplication? FindChild(IMemory memory, AddressTable addresses)
    {
        var manager = new byte[ManagerLength];
        if (!MainRam.TryReadPointer(memory, addresses.FieldSystem, out var field)
            || !MainRam.TryReadPointer(memory, field + ProcessManagerOffset, out var processes)
            || !MainRam.TryReadPointer(memory, processes + ChildOffset, out var child)
            || !memory.TryReadBytes(child + ManagerOffset, manager)
            || LittleEndian.UInt32(manager, ExecStateOffset) != Running)
        {
            return null;
        }

        return new OverworldApplication(field, LittleEndian.UInt32(manager, DataOffset), LittleEndian.UInt32(manager, ArgumentsOffset), LittleEndian.UInt32(manager, ProcStateOffset));
    }
}
