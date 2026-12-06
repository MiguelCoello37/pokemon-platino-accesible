namespace AccessiblePlatinum.Core;

/// <summary>Asks the player for their ROM. Implemented by the launcher.</summary>
public interface IRomChooser
{
    /// <summary>Returns the ROM's path, or null when the player cancels.</summary>
    string? ChooseRom(string prompt);
}
