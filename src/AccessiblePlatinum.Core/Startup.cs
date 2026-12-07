using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What the start said, and what it found out.</summary>
public sealed class StartupOutcome
{
    public StartupOutcome(string windowText, RomVersion? version, string language)
    {
        WindowText = windowText;
        Version = version;
        Language = language;
    }

    /// <summary>The text said, or the "speech unavailable" text when it couldn't be spoken, for the window to show.</summary>
    public string WindowText { get; }

    /// <summary>The supported ROM version the game is; null when it can't be told or isn't supported.</summary>
    public RomVersion? Version { get; }

    /// <summary>The two-letter language the project's messages are in.</summary>
    public string Language { get; }
}

/// <summary>What the tool says when it starts.</summary>
public static class Startup
{
    /// <summary>
    /// Reads the ROM header and says the outcome, interrupting: the version is
    /// ready, or it can't be read, or it isn't supported.
    /// </summary>
    public static StartupOutcome Run(IMemory memory, ISpeech speech, string displayLanguage)
    {
        var header = RomHeader.Read(memory);
        if (header is null)
        {
            return Say(speech, displayLanguage, null, MessageId.MemoryUnreadable);
        }

        var version = RomVersions.Find(header.GameCode, header.Revision);
        if (version is null)
        {
            return Say(speech, displayLanguage, null, MessageId.VersionUnsupported, Spelled(header.GameCode), header.Revision);
        }

        var language = MessageLanguage.Choose(version.LanguageCode, displayLanguage);
        return Say(
            speech,
            language,
            version,
            MessageId.VersionReady,
            Messages.Text(version.GameName, language),
            Messages.Text(version.LanguageName, language));
    }

    private static StartupOutcome Say(ISpeech speech, string language, RomVersion? version, MessageId message, params object[] arguments)
    {
        var text = Messages.Text(message, language, arguments);
        var window = speech.Speak(text, interrupt: true) ? text : Messages.Text(MessageId.SpeechUnavailable, language);
        return new StartupOutcome(window, version, language);
    }

    /// <summary>The letters apart, so a screen reader spells them instead of reading a word.</summary>
    private static string Spelled(string gameCode) => string.Join(" ", gameCode.ToCharArray().Select(letter => letter.ToString()));
}
