namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's pointer to the data of the screen that is running, gSystem + 0x04, and the function that draws it,
/// gSystem.vblankCallback just before, written once for every fake. Plain numbers here on purpose, as for the header:
/// a wrong one in the core must not hide behind a shared constant.
/// </summary>
public static class RunningScreen
{
    // gSystem is at 0x021BF87C in the Spanish Platinum (plan core/st-07, section 1).
    private const uint DrawingAddress = 0x021BF87C;
    private const uint PointerAddress = 0x021BF880;

    /// <summary>The screen whose data is at the address runs, drawn by the function given; 0 for none we know.</summary>
    public static void Show(FakeMemory memory, uint screenData, uint drawing = 0)
    {
        memory.WriteUInt32(DrawingAddress, drawing);
        memory.WriteUInt32(PointerAddress, screenData);
    }

    /// <summary>No screen runs, as at the start of a new game.</summary>
    public static void None(FakeMemory memory) => Show(memory, 0);
}
