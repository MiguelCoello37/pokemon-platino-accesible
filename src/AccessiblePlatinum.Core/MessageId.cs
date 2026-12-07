namespace AccessiblePlatinum.Core;

/// <summary>The project's own messages; their text, per language, is in <see cref="Messages"/>.</summary>
public enum MessageId
{
    MemoryUnreadable,
    SpeechUnavailable,

    /// <summary>Arguments: the required version, the folder.</summary>
    EmulatorMissing,

    /// <summary>Arguments: the version found, the required version.</summary>
    EmulatorWrongVersion,
    ChooseRom,
    RomNotChosen,
    EmulatorNotStarted,

    /// <summary>Arguments: the game's name, the language's name.</summary>
    VersionReady,

    /// <summary>Arguments: the game code, spelled letter by letter; the revision.</summary>
    VersionUnsupported,
    GamePlatinum,
    LanguageSpanish,

    /// <summary>Arguments: the option's text, its position from 1, how many options the list has.</summary>
    ListOption,

    /// <summary>A prompt, not a message: what the player can do while the game waits for a touch on the Poké Ball. Arguments: the key.</summary>
    PromptTouchBall,
    NothingToTouch,
}
