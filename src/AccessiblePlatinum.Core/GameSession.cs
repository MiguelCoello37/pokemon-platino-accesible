namespace AccessiblePlatinum.Core;

/// <summary>
/// The tool's run over one loaded game: what is said at the start, and what is
/// said after each frame.
/// </summary>
public sealed class GameSession
{
    private GameSession(string windowText) => WindowText = windowText;

    /// <summary>What the tool's window shows.</summary>
    public string WindowText { get; private set; }

    /// <summary>Says what the start says, and returns the session that goes on from there.</summary>
    public static GameSession Start(IMemory memory, ISpeech speech, string displayLanguage) =>
        new(Startup.Run(memory, speech, displayLanguage));

    /// <summary>Called once per emulated frame.</summary>
    public void AfterFrame()
    {
    }
}
