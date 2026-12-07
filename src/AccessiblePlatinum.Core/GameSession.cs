namespace AccessiblePlatinum.Core;

/// <summary>
/// The tool's run over one loaded game: what is said at the start, and what is
/// said after each frame.
/// </summary>
public sealed class GameSession
{
    private readonly GameSpeech? _speech;
    private readonly string _language;

    private GameSession(StartupOutcome start, GameSpeech? speech)
    {
        WindowText = start.WindowText;
        _language = start.Language;
        _speech = speech;
    }

    /// <summary>What the tool's window shows: the start's text, until a page or an option can't be spoken.</summary>
    public string WindowText { get; private set; }

    /// <summary>
    /// Says what the start says, and returns the session that goes on from there.
    /// With a version that isn't supported, the session says nothing more.
    /// </summary>
    public static GameSession Start(IMemory memory, ISpeech speech, string displayLanguage)
    {
        var start = Startup.Run(memory, speech, displayLanguage);
        var gameSpeech = start.Version is null ? null : new GameSpeech(memory, start.Version.Addresses, speech, start.Language);
        return new GameSession(start, gameSpeech);
    }

    /// <summary>
    /// Says the page on screen again, interrupting, and then the selected option of
    /// the list on screen, without interrupting; with neither, says nothing. It can
    /// be called at any moment between two frames, also with the game paused.
    /// </summary>
    public void RepeatPage()
    {
        if (_speech is not null && !_speech.Repeat())
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }

    /// <summary>Called once per emulated frame.</summary>
    public void AfterFrame()
    {
        if (_speech is not null && !_speech.AfterFrame())
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }
}
