namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The application the game is running, as far as the tool can tell from its memory: its overlay, the pointer to its
/// manager and, there, its main function, how far it has got and its data. Plain numbers on purpose, as for the header
/// (docs/implementation/main-menu.md).
/// </summary>
public sealed class ApplicationManager
{
    private const uint OverlayAddress = 0x02101F28;
    private const uint PointerAddress = 0x02101F2C;
    private const uint ManagerLength = 0x20;

    private const uint ExecRunning = 2;

    private readonly FakeMemory _memory;
    private readonly uint _address;

    public ApplicationManager(FakeMemory memory)
    {
        _memory = memory;
        _address = memory.Allocate(ManagerLength);
    }

    /// <summary>That application is running, in that state.</summary>
    public void Run(uint overlay, uint main, uint state, uint data)
    {
        _memory.Fill(_address, ManagerLength);
        _memory.WriteUInt32(_address + 0x04, main);
        _memory.WriteUInt32(_address + 0x10, ExecRunning);
        _memory.WriteUInt32(_address + 0x14, state);
        _memory.WriteUInt32(_address + 0x1C, data);
        _memory.WriteUInt32(OverlayAddress, overlay);
        _memory.WriteUInt32(PointerAddress, _address);
    }

    /// <summary>Between two applications there is none.</summary>
    public void None()
    {
        _memory.WriteUInt32(OverlayAddress, 0xFFFFFFFF);
        _memory.WriteUInt32(PointerAddress, 0);
    }
}
