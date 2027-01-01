namespace AccessiblePlatinum.Core;

/// <summary>What is said of the Bag: its pocket with how many items it holds, and its selected entry with its position.</summary>
internal sealed class BagSentence
{
    // Items are numbered the same in every ROM version (plan core/st-27, section 1).
    private const int HmCount = 8;
    private const int FirstBerry = 149;

    private readonly string _language;

    public BagSentence(string language) => _language = language;

    /// <summary>The pocket, its items and the selected entry: what is heard when the Bag appears.</summary>
    public string Opening(BagList list) =>
        Messages.Text(MessageId.Sentences, _language, Pocket(list), Entry(list));

    public string Poffins(int count) => count == 1
        ? Messages.Text(MessageId.OnePoffin, _language, SavedGame.PoffinSlots)
        : Messages.Text(MessageId.Poffins, _language, count, SavedGame.PoffinSlots);

    /// <summary>The selected entry, with its position among the pocket's and the entry that closes the Bag.</summary>
    public string Entry(BagList list)
    {
        var option = list.ClosesTheBag ? Messages.Text(MessageId.BagClose, _language) : Item(list);
        return Messages.Text(MessageId.ListOption, _language, option, list.Selected + 1, list.Total);
    }

    private string Pocket(BagList list)
    {
        var name = Messages.Text(PocketName(list.Pocket), _language);
        return list.ItemCount == 1
            ? Messages.Text(MessageId.BagOneItem, _language, name)
            : Messages.Text(MessageId.BagItemsCount, _language, name, list.ItemCount);
    }

    private string Item(BagList list)
    {
        var name = GameText.Speech(list.Name, 0, list.Name.Length);
        var isHm = list.Item >= ItemNumbers.FirstHm && list.Item < ItemNumbers.FirstHm + HmCount;
        var label = list.Pocket == Core.Pocket.TmsAndHms && list.Item >= ItemNumbers.FirstTm
            ? isHm
                ? Messages.Text(MessageId.BagHm, _language, list.Item - ItemNumbers.FirstHm + 1, name)
                : Messages.Text(MessageId.BagTm, _language, list.Item - ItemNumbers.FirstTm + 1, name)
            : name;
        if (list.Pocket == Core.Pocket.Berries)
        {
            // The full stop keeps the berry's number from sounding like a quantity.
            label = Messages.Text(MessageId.Sentences, _language, list.Item - FirstBerry + 1, label);
        }

        if (list.Pocket != Core.Pocket.KeyItems && !isHm)
        {
            label = Messages.Text(MessageId.Joined, _language, label, Units(list.Quantity));
        }

        return list.IsRegistered
            ? Messages.Text(MessageId.Joined, _language, label, Messages.Text(MessageId.BagRegistered, _language))
            : label;
    }

    private string Units(int quantity) => quantity == 1
        ? Messages.Text(MessageId.BagOneUnit, _language)
        : Messages.Text(MessageId.BagUnits, _language, quantity);

    private static MessageId PocketName(Pocket pocket) => pocket switch
    {
        Core.Pocket.Items => MessageId.PocketItems,
        Core.Pocket.Medicine => MessageId.PocketMedicine,
        Core.Pocket.PokeBalls => MessageId.PocketPokeBalls,
        Core.Pocket.TmsAndHms => MessageId.PocketTmsAndHms,
        Core.Pocket.Berries => MessageId.PocketBerries,
        Core.Pocket.Mail => MessageId.PocketMail,
        Core.Pocket.BattleItems => MessageId.PocketBattleItems,
        _ => MessageId.PocketKeyItems,
    };
}
