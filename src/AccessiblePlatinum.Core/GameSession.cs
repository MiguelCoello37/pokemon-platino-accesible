namespace AccessiblePlatinum.Core;

/// <summary>
/// The tool's run over one loaded game: what is said at the start, and what is
/// said after each frame.
/// </summary>
public sealed class GameSession
{
    private readonly TextBoxSpeech? _textBoxes;
    private readonly string _language;

    private GameSession(StartupOutcome start, TextBoxSpeech? textBoxes)
    {
        WindowText = start.WindowText;
        _language = start.Language;
        _textBoxes = textBoxes;
    }

    /// <summary>What the tool's window shows: the start's text, until a page can't be spoken.</summary>
    public string WindowText { get; private set; }

    /// <summary>
    /// Says what the start says, and returns the session that goes on from there.
    /// With a version that isn't supported, the session says nothing more.
    /// </summary>
    public static GameSession Start(IMemory memory, ISpeech speech, string displayLanguage)
    {
        var start = Startup.Run(memory, speech, displayLanguage);
        var textBoxes = start.Version is null ? null : new TextBoxSpeech(memory, start.Version.Addresses, speech);
        return new GameSession(start, textBoxes);
    }

    /// <summary>
    /// Says the page on screen again, interrupting; with none, says nothing. It can
    /// be called at any moment between two frames, also with the game paused.
    /// </summary>
    public void RepeatPage()
    {
        if (_textBoxes is not null && !_textBoxes.RepeatPage())
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }

    /// <summary>Called once per emulated frame.</summary>
    public void AfterFrame()
    {
        if (_textBoxes is not null && !_textBoxes.AfterFrame())
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }
}
