namespace AccessiblePlatinum.Core;

/// <summary>What is said of a shop's list of items on sale: the money and the selected entry with its price and position.</summary>
internal sealed class ShopSentence
{
    private readonly ItemPrices _prices;
    private readonly string _language;

    public ShopSentence(ItemPrices prices, string language)
    {
        _prices = prices;
        _language = language;
    }

    public string Money(uint money) => Messages.Text(MessageId.Money, _language, money);

    /// <summary>The money and the selected entry: what is heard when the list is opened.</summary>
    public string Opening(uint money, ShopList onSale) =>
        Messages.Text(MessageId.Sentences, _language, Money(money), Entry(onSale));

    /// <summary>The selected entry: an item with its price, or the game's word to leave, and its position.</summary>
    public string Entry(ShopList onSale)
    {
        var list = onSale.List;
        var name = GameText.Speech(list.SelectedCharacters, 0, list.SelectedCharacters.Length);
        if (onSale.Item is { } item)
        {
            if (_prices.Price(item) is not { } price)
            {
                return Messages.Text(MessageId.MemoryUnreadable, _language);
            }

            // Shops sell no HM, which comes after the TMs.
            var label = item >= ItemNumbers.FirstTm && item < ItemNumbers.FirstHm
                ? Messages.Text(MessageId.BagTm, _language, item - ItemNumbers.FirstTm + 1, name)
                : name;
            name = Messages.Text(MessageId.ItemOnSale, _language, label, price);
        }

        return Messages.Text(MessageId.ListOption, _language, name, list.Selected + 1, list.Count);
    }
}
