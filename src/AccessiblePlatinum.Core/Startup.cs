using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What the tool says when it starts.</summary>
public static class Startup
{
    /// <summary>
    /// Reads the ROM header and says the outcome, interrupting: the version is
    /// ready, or it can't be read, or it isn't supported. Returns the text
    /// said, or the "speech unavailable" text when it couldn't be spoken, for
    /// the window to show.
    /// </summary>
    public static string Run(IMemory memory, ISpeech speech, string displayLanguage)
    {
        var header = RomHeader.Read(memory);
        if (header is null)
        {
            return Say(speech, displayLanguage, MessageId.MemoryUnreadable);
        }

        var version = RomVersions.Find(header.GameCode, header.Revision);
        if (version is null)
        {
            return Say(speech, displayLanguage, MessageId.VersionUnsupported, Spelled(header.GameCode), header.Revision);
        }

        var language = MessageLanguage.Choose(version.LanguageCode, displayLanguage);
        return Say(
            speech,
            language,
            MessageId.VersionReady,
            Messages.Text(version.GameName, language),
            Messages.Text(version.LanguageName, language));
    }

    private static string Say(ISpeech speech, string language, MessageId message, params object[] arguments)
    {
        var text = Messages.Text(message, language, arguments);
        return speech.Speak(text, interrupt: true)
            ? text
            : Messages.Text(MessageId.SpeechUnavailable, language);
    }

    /// <summary>The letters apart, so a screen reader spells them instead of reading a word.</summary>
    private static string Spelled(string gameCode) => string.Join(" ", gameCode.ToCharArray().Select(letter => letter.ToString()));
}
