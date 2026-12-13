namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The tool's run in a scenario or a fixture: the fakes it runs on and the session it starts,
/// shared by the steps. The one place that builds the session, so a new argument of
/// <see cref="GameSession.Start"/> changes only this file.
/// </summary>
public sealed class ToolSession
{
    // The touch key's name the tool gives, as the scenarios hear it in the prompt.
    private const string TouchKey = "C";

    public ToolSession(FakeMemory memory, FakeRom rom, FakeSpeech speech, FakeTouchScreen touchScreen, FakePad pad, DisplayLanguage language)
    {
        Pad = pad;
        Memory = memory;
        Rom = rom;
        Speech = speech;
        TouchScreen = touchScreen;
        Language = language;
    }

    public FakeMemory Memory { get; }

    public FakeRom Rom { get; }

    public FakeSpeech Speech { get; }

    public FakeTouchScreen TouchScreen { get; }

    public DisplayLanguage Language { get; }

    public FakePad Pad { get; }

    public GameSession? Game { get; private set; }

    /// <summary>What the tool's window shows, as the real tool shows it after every frame and press: empty before the tool starts.</summary>
    public string WindowText => Game?.WindowText ?? string.Empty;

    /// <summary>How many things the player had heard when the tool finished starting.</summary>
    public int MessagesAtStart { get; private set; }

    /// <summary>For a fixture: new fakes, a Spanish Platinum's header and the display language Spanish.</summary>
    public static ToolSession WithNewFakes()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        return new ToolSession(memory, new FakeRom(), new FakeSpeech(), new FakeTouchScreen(), new FakePad(), new DisplayLanguage { Code = "es" });
    }

    public GameSession Start()
    {
        Game = GameSession.Start(Memory, Rom, Speech, TouchScreen, Pad, TouchKey, Language.Code);
        MessagesAtStart = Speech.Said.Count;
        return Game;
    }

    /// <summary>The player presses a shortcut; `held` is true when the key was already down.</summary>
    public void Press(Shortcut shortcut, bool held) => Game!.Press(shortcut, held);
}
