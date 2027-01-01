namespace AccessiblePlatinum.Core;

/// <summary>
/// The Bag's list on screen: the pocket and how many items it holds, and the selected
/// entry, which is an item or the one that closes the Bag, after the last item.
/// </summary>
internal sealed class BagList
{
    public BagList(Pocket pocket, int itemCount, int selected, int item, int quantity, bool isRegistered, ushort[] name)
    {
        Pocket = pocket;
        ItemCount = itemCount;
        Selected = selected;
        Item = item;
        Quantity = quantity;
        IsRegistered = isRegistered;
        Name = name;
    }

    public Pocket Pocket { get; }

    public int ItemCount { get; }

    /// <summary>The selected entry, from 0: the first item is 0 and the entry that closes the Bag is <see cref="ItemCount"/>.</summary>
    public int Selected { get; }

    /// <summary>The selected item's number; 0 when the entry closes the Bag.</summary>
    public int Item { get; }

    public int Quantity { get; }

    /// <summary>Whether the selected item is the key item on the Y button.</summary>
    public bool IsRegistered { get; }

    /// <summary>The selected item's name in the game's characters, from the list; for a TM or an HM, its move's.</summary>
    public ushort[] Name { get; }

    public bool ClosesTheBag => Selected == ItemCount;

    public bool SelectedIsFirst => Selected == 0;

    /// <summary>The entry that closes the Bag counts in the position and in the total, not in the items.</summary>
    public int Total => ItemCount + 1;
}
