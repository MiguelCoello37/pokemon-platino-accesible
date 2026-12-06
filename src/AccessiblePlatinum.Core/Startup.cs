namespace AccessiblePlatinum.Core;

/// <summary>What the tool says when it starts.</summary>
public static class Startup
{
    /// <summary>
    /// Checks the memory and says the result, interrupting. Returns the text
    /// said, or the "speech unavailable" text when it couldn't be spoken, for
    /// the window to show.
    /// </summary>
    public static string Run(IMemory memory, ISpeech speech, string languageCode)
    {
        var text = Messages.Text(MemoryCheck.Run(memory).Message, languageCode);
        return speech.Speak(text, interrupt: true)
            ? text
            : Messages.Text(MessageId.SpeechUnavailable, languageCode);
    }
}
