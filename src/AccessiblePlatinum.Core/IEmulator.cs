namespace AccessiblePlatinum.Core;

/// <summary>The emulator the launcher starts. Implemented by the launcher; the core doesn't know which one it is.</summary>
public interface IEmulator
{
    /// <summary>The name of the folder, next to the launcher, where the player puts the emulator.</summary>
    string Folder { get; }

    /// <summary>The only version the tool works with, as "major.minor.build".</summary>
    string RequiredVersion { get; }

    /// <summary>The version in <see cref="Folder"/>, as "major.minor.build"; null when the emulator isn't there.</summary>
    string? FindVersion();

    /// <summary>
    /// Starts the emulator with the ROM and the tool loaded. Returns false when
    /// it couldn't be started, which is an expected outcome, not an error.
    /// </summary>
    bool TryStart(string romPath);
}
