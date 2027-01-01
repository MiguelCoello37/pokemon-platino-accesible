namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the words of a Pokémon's stats page are in a ROM version: its labels, which are entries of the data screen's own
/// bank, and the banks of the abilities' names and descriptions (docs/implementation/pokemon-data-screen.md).
/// </summary>
public sealed class SkillsTexts
{
    public SkillsTexts(int labelFirstEntry, int abilityNamesBank, int abilityDescriptionsBank)
    {
        LabelFirstEntry = labelFirstEntry;
        AbilityNamesBank = abilityNamesBank;
        AbilityDescriptionsBank = abilityDescriptionsBank;
    }

    /// <summary>The label of the HP; Attack, Defense, Special Attack, Special Defense and Speed follow it, and then the ability's.</summary>
    public int LabelFirstEntry { get; }

    /// <summary>The abilities' names, by the ability's number.</summary>
    public int AbilityNamesBank { get; }

    /// <summary>The abilities' descriptions, by the ability's number.</summary>
    public int AbilityDescriptionsBank { get; }
}
