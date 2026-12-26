namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the main menu's own words live in one ROM version's texts: the bank and the entry of New Game's warning.
/// <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class MainMenuTexts
{
    public MainMenuTexts(int bank, int warning)
    {
        Bank = bank;
        Warning = warning;
    }

    public int Bank { get; }

    public int Warning { get; }
}
