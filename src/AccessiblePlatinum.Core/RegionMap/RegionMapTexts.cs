namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the region map's words live in one ROM version's texts: the bank of the map and the entry of Fly's question.
/// <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class RegionMapTexts
{
    public RegionMapTexts(int bank, int flyQuestion)
    {
        Bank = bank;
        FlyQuestion = flyQuestion;
    }

    public int Bank { get; }

    public int FlyQuestion { get; }
}
