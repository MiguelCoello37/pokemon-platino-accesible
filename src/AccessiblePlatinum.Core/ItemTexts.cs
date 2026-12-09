namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the Bag's words live in one ROM version's texts: the bank of the items'
/// descriptions, by item number, and the Bag's own bank with the entry shown for the
/// entry that closes it. <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class ItemTexts
{
    public ItemTexts(int descriptionsBank, int bagBank, int closeBagEntry)
    {
        DescriptionsBank = descriptionsBank;
        BagBank = bagBank;
        CloseBagEntry = closeBagEntry;
    }

    /// <summary>The bank of the items' descriptions: one entry for each item number.</summary>
    public int DescriptionsBank { get; }

    /// <summary>The bank of the Bag's own texts.</summary>
    public int BagBank { get; }

    /// <summary>The entry of <see cref="BagBank"/> the Bag shows as the description of the entry that closes it.</summary>
    public int CloseBagEntry { get; }
}
