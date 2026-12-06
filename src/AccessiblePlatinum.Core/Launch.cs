namespace AccessiblePlatinum.Core;

/// <summary>What the launcher does, in order, and what it says when a step fails.</summary>
public static class Launch
{
    /// <summary>
    /// Checks the emulator, asks for the ROM and starts the emulator with it.
    /// The first step that fails says its message, interrupting, and ends the
    /// launch; a good start says nothing, because the tool speaks next. Returns
    /// null, or the text that couldn't be spoken, for a window to show.
    /// </summary>
    public static string? Run(IEmulator emulator, IRomChooser romChooser, ISpeech speech, string languageCode)
    {
        var failure = StartOrExplain(emulator, romChooser, languageCode);
        return failure is null || speech.Speak(failure, interrupt: true) ? null : failure;
    }

    /// <summary>Returns null when the emulator started, or the text of what went wrong.</summary>
    private static string? StartOrExplain(IEmulator emulator, IRomChooser romChooser, string languageCode)
    {
        var version = emulator.FindVersion();
        if (version is null)
        {
            return Messages.Text(MessageId.EmulatorMissing, languageCode, emulator.RequiredVersion, emulator.Folder);
        }

        if (version != emulator.RequiredVersion)
        {
            return Messages.Text(MessageId.EmulatorWrongVersion, languageCode, version, emulator.RequiredVersion);
        }

        var rom = romChooser.ChooseRom(Messages.Text(MessageId.ChooseRom, languageCode));
        if (rom is null)
        {
            return Messages.Text(MessageId.RomNotChosen, languageCode);
        }

        return emulator.TryStart(rom) ? null : Messages.Text(MessageId.EmulatorNotStarted, languageCode);
    }
}
