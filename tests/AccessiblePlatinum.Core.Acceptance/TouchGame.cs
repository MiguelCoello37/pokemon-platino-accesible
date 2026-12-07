namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// Rowan's screen waiting for a touch on the Poké Ball, as far as the tool can tell
/// from its memory: his structure, which the system points to, with its heap and
/// its state. Addresses, offsets and numbers are plain here on purpose, as for the
/// text boxes (plan core/st-10, section 1).
/// </summary>
public sealed class TouchGame
{
    // gSystem (0x021BF87C) + 0x04: the data of the running screen.
    private const uint ScreenDataAddress = 0x021BF880;

    // Where this fake puts Rowan's structure, inside main RAM and away from the text boxes' and the lists'.
    private const uint RowanScreenAddress = 0x02114000;
    private const uint ScreenLength = 0x48;
    private const byte Filler = 0xA5;

    // RowanIntro: heapID (4 bytes) at 0x00, 82 for his screen; state (4 bytes) at 0x0C.
    // In the Spanish Platinum the state is 48 while it waits for the touch; 47, 49 and 50 around it.
    private const uint RowanHeap = 82;
    private const uint StateBeforeWait = 47;
    private const uint StateWaiting = 48;
    private const uint StateAskingAgain = 49;
    private const uint StateOpening = 50;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private uint _state;

    public TouchGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _game = game;
        _frames = frames;

        // Any button ends the wait in the frame it goes down; the game then asks for the touch again.
        _frames.ButtonGoesDown += () =>
        {
            if (_state == StateWaiting)
            {
                WriteScreen(StateAskingAgain);
            }
        };
    }

    /// <summary>
    /// The page's text printer ends, with no press of A, and leaves the page on
    /// screen; then Rowan's screen starts waiting for the touch.
    /// </summary>
    public void StartWaiting()
    {
        WriteScreen(StateBeforeWait);
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        WriteScreen(StateWaiting);
        _frames.Frame();
    }

    /// <summary>The game takes the touch: the wait ends and the text box is cleared, in the same frame.</summary>
    public void Open()
    {
        WriteScreen(StateOpening);
        _game.CloseTextBox();
    }

    // His structure: heapID at 0x00 and state at 0x0C; the rest isn't zero.
    private void WriteScreen(uint state)
    {
        _state = state;
        for (uint offset = 0; offset < ScreenLength; offset++)
        {
            _memory.Write(RowanScreenAddress + offset, Filler);
        }

        _memory.WriteUInt32(RowanScreenAddress + 0x00, RowanHeap);
        _memory.WriteUInt32(RowanScreenAddress + 0x0C, state);
        _memory.WriteUInt32(ScreenDataAddress, RowanScreenAddress);
    }
}
