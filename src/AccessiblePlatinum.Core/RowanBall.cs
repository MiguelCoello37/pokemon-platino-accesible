namespace AccessiblePlatinum.Core;

/// <summary>
/// Whether Rowan's screen waits for a touch on the Poké Ball, and where the ball is
/// (pret/pokeplatinum: src/applications/rowan_intro/rowan_intro_app.c,
/// include/constants/heap.h). His screen is told by its heap and its state together
/// (plan core/st-10, D1).
/// </summary>
internal static class RowanBall
{
    /// <summary>The ball's centre on the bottom screen, in pixels: a touch 16 pixels or less from it opens the ball.</summary>
    public const byte X = 128;

    /// <inheritdoc cref="X"/>
    public const byte Y = 100;

    // RowanIntro: heapID (4 bytes) at 0x00 and state (4 bytes) at 0x0C.
    private const int HeapIdOffset = 0x00;
    private const int StateOffset = 0x0C;
    private const int Length = 0x10;

    // HEAP_ID_ROWAN_INTRO: the heap of Rowan's screen.
    private const uint RowanIntroHeap = 82;

    /// <summary>True while the running screen is Rowan's and it waits for the touch; memory that can't be read is "not waiting".</summary>
    public static bool IsWaiting(IMemory memory, AddressTable addresses)
    {
        var screen = new byte[Length];
        return MainRam.TryReadPointer(memory, addresses.ScreenData, out var address)
            && memory.TryReadBytes(address, screen)
            && LittleEndian.UInt32(screen, HeapIdOffset) == RowanIntroHeap
            && LittleEndian.UInt32(screen, StateOffset) == addresses.PokeBallWait;
    }
}
