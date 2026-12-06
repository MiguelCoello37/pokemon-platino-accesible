namespace AccessiblePlatinum.Core;

/// <summary>The project's own messages; their text, per language, is in <see cref="Messages"/>.</summary>
public enum MessageId
{
    Ready,
    MemoryUnreadable,
    SpeechUnavailable,

    /// <summary>Arguments: the required version, the folder.</summary>
    EmulatorMissing,

    /// <summary>Arguments: the version found, the required version.</summary>
    EmulatorWrongVersion,
    ChooseRom,
    RomNotChosen,
    EmulatorNotStarted,
}
