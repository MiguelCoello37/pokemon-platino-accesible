namespace AccessiblePlatinum.Core;

/// <summary>
/// An item's price, read from the cartridge's item data each time it is asked for (plan core/st-48, D3 and D4):
/// a member per item, which starts with the price. Items 113 to 134 have none, so the members after them are
/// 22 behind their item (docs/implementation/shop-menu.md).
/// </summary>
internal sealed class ItemPrices
{
    private const int LastBeforeTheGap = 112;
    private const int FirstAfterTheGap = 135;
    private const int Gap = FirstAfterTheGap - LastBeforeTheGap - 1;
    private const int PriceLength = 2;

    private readonly IRom _rom;
    private readonly int _file;

    public ItemPrices(IRom rom, int itemDataFile)
    {
        _rom = rom;
        _file = itemDataFile;
    }

    /// <summary>The price of an item; null when it has no data or it can't be read.</summary>
    public int? Price(int item)
    {
        if (item > LastBeforeTheGap && item < FirstAfterTheGap)
        {
            return null;
        }

        var member = item <= LastBeforeTheGap ? item : item - Gap;
        var price = new byte[PriceLength];
        return RomArchive.TryFindMember(_rom, _file, member, out var offset, out var length)
            && length >= PriceLength && _rom.TryReadBytes(offset, price)
            ? LittleEndian.UInt16(price, 0)
            : null;
    }
}
