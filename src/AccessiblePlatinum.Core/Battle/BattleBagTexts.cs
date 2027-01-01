namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the battle Bag's own words live in one ROM version's texts: the bank of the Bag's screens and the entries of
/// the button that uses an item and of the label of the button of the item used last.
/// <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class BattleBagTexts
{
    public BattleBagTexts(int bank, int use, int lastUsed)
    {
        Bank = bank;
        Use = use;
        LastUsed = lastUsed;
    }

    public int Bank { get; }

    /// <summary>The wide button of an item's sheet.</summary>
    public int Use { get; }

    /// <summary>The label of the button of the item used last.</summary>
    public int LastUsed { get; }
}
