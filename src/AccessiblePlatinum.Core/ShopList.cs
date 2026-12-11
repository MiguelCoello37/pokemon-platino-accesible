namespace AccessiblePlatinum.Core;

/// <summary>The list of items on sale: its selected entry and the item it sells, null for the entry that leaves it.</summary>
internal sealed class ShopList
{
    public ShopList(ListView list, int? item)
    {
        List = list;
        Item = item;
    }

    public ListView List { get; }

    public int? Item { get; }
}
