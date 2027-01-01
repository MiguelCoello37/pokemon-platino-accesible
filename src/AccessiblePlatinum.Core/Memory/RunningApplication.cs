namespace AccessiblePlatinum.Core;

/// <summary>
/// The application the game is running (`sApplication` in pret/pokeplatinum's src/main.c, and `ApplicationManager` in
/// include/overlay_manager.h), for the screens that only it tells apart (docs/implementation/main-menu.md).
/// </summary>
internal static class RunningApplication
{
    // sApplication: the overlay (4 bytes), then the pointer to the manager.
    private const int PointerOffset = 4;

    // ApplicationManager: its main function, how it is going, the screen's state and the screen's data.
    private const int MainOffset = 0x04;
    private const int ExecStateOffset = 0x10;
    private const int StateOffset = 0x14;
    private const int DataOffset = 0x1C;
    private const int ManagerLength = 0x20;
    private const uint ExecStateRunning = 2;

    /// <summary>
    /// The state and the data's address of `application`; null when another one is running, when it isn't in its main
    /// phase or when anything can't be read.
    /// </summary>
    public static (uint State, uint Data)? Find(IMemory memory, AddressTable addresses, GameApplication application)
    {
        var current = new byte[PointerOffset + MainRam.PointerSize];
        if (!memory.TryReadBytes(addresses.RunningApplication, current)
            || LittleEndian.UInt32(current, 0) != application.Overlay)
        {
            return null;
        }

        var manager = LittleEndian.UInt32(current, PointerOffset);
        var bytes = new byte[ManagerLength];
        if (!MainRam.Contains(manager) || !memory.TryReadBytes(manager, bytes)
            || LittleEndian.UInt32(bytes, MainOffset) != application.Main
            || LittleEndian.UInt32(bytes, ExecStateOffset) != ExecStateRunning)
        {
            return null;
        }

        var data = LittleEndian.UInt32(bytes, DataOffset);
        return MainRam.Contains(data) ? (LittleEndian.UInt32(bytes, StateOffset), data) : null;
    }
}
