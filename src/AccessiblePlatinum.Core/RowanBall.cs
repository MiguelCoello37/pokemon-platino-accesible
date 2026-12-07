namespace AccessiblePlatinum.Core;

/// <summary>
/// Whether the game waits for a touch on the Poké Ball, and where the ball is
/// (pret/pokeplatinum: src/applications/rowan_intro/rowan_intro_app.c). Rowan's
/// screen is told by its heap and its state together (plan core/st-10, D1).
/// </summary>
internal static class RowanBall
{
    /// <summary>The ball's centre on the touch screen, in pixels: a touch 16 pixels or less from it opens the ball.</summary>
    public const byte X = 128;

    /// <inheritdoc cref="X"/>
    public const byte Y = 100;

    public static TouchWait Read(IMemory memory, AddressTable addresses)
    {
        if (!RowanScreen.TryRead(memory, addresses, out var screen))
        {
            return TouchWait.Unknown;
        }

        return screen is not null && screen.Heap == addresses.RowanHeap && screen.State == addresses.PokeBallWaitState
            ? TouchWait.Waiting
            : TouchWait.None;
    }
}

/// <summary>Whether the game waits for a touch; unknown when its memory can't be read.</summary>
internal enum TouchWait
{
    None,
    Waiting,
    Unknown,
}
