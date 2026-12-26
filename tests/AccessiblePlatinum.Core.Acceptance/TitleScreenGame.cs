namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The title screen, through the states of its application (docs/implementation/main-menu.md). The blinking of
/// "PULSA START" changes no state.
/// </summary>
public sealed class TitleScreenGame
{
    private const uint Overlay = 77;
    private const uint TitleMain = 0x021D103D;
    private const uint OpeningMain = 0x021D2F71;

    private const uint StateAsking = 3;
    private const uint StatePressed = 4;
    private const uint StateTimedOut = 5;
    private const uint StateFadingOut = 6;

    private const uint DataLength = 0x100;

    private readonly FakeMemory _memory;
    private readonly GameFrames _frames;
    private readonly ApplicationManager _application;
    private readonly uint _dataAddress;

    public TitleScreenGame(FakeMemory memory, GameFrames frames, ApplicationManager application)
    {
        _memory = memory;
        _frames = frames;
        _application = application;
        _dataAddress = memory.Allocate(DataLength);
    }

    /// <summary>The screen loads and asks for Start.</summary>
    public void Appear()
    {
        _frames.ReleaseButtons();
        RunningScreen.Show(_memory, _dataAddress);
        for (uint state = 0; state <= StateAsking; state++)
        {
            Frame(TitleMain, state);
        }
    }

    public void Blink(int times)
    {
        for (var frame = 0; frame < 2 * times; frame++)
        {
            Frame(TitleMain, StateAsking);
        }
    }

    /// <summary>Nothing is pressed: the opening plays, and the title screen comes back.</summary>
    public void ShowOpeningAndComeBack()
    {
        Frame(TitleMain, StateTimedOut);
        Frame(TitleMain, StateFadingOut);
        _application.None();
        _frames.Frame();
        for (var frame = 0; frame < 3; frame++)
        {
            Frame(OpeningMain, StateAsking);
        }

        Appear();
    }

    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        Frame(TitleMain, StatePressed);
        _frames.SetButtons(0, button, 0);
        Frame(TitleMain, StateFadingOut);
        _application.None();
        _frames.Frame();
    }

    private void Frame(uint main, uint state)
    {
        _application.Run(Overlay, main, state, _dataAddress);
        _frames.Frame();
    }
}
