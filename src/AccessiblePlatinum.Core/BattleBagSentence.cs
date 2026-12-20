namespace AccessiblePlatinum.Core;

/// <summary>
/// How the battle Bag is said: its buttons by their whole names, a pocket with how many items it holds, an entry with its
/// quantity and its place in the whole pocket, the page buttons, the page and an item's sheet.
/// </summary>
internal sealed class BattleBagSentence
{
    private readonly BattleBagWords _words;
    private readonly string _language;

    public BattleBagSentence(BattleBagWords words, string language)
    {
        _words = words;
        _language = language;
    }

    /// <summary>What the cursor is on, on the first screen: a pocket, the item used last or the arrow.</summary>
    public string FirstButton(int lastUsedItem, int position) => position switch
    {
        BattleBagView.LastUsedButton => LastUsed(lastUsedItem),
        BattleBagView.FirstScreenGoBack => _words.GoBack() ?? Unreadable(),
        _ => Pocket(position),
    };

    /// <summary>The pocket, its items and the selected entry: what is heard when the pocket appears.</summary>
    public string Opening(BattleBagView view, int? position) =>
        position is { } selected ? Messages.Text(MessageId.Sentences, _language, Heading(view.Pocket, view.ItemCount), PocketEntry(view, selected)) : Heading(view.Pocket, view.ItemCount);

    /// <summary>What the cursor is on, in a pocket: an entry with its place, an empty place, a page button or the arrow.</summary>
    public string PocketEntry(BattleBagView view, int position)
    {
        switch (position)
        {
            case BattleBagView.PreviousPageButton:
                return PageButton(view.LastPage, MessageId.PreviousPage);
            case BattleBagView.NextPageButton:
                return PageButton(view.LastPage, MessageId.NextPage);
            case BattleBagView.PocketGoBack:
                return _words.GoBack() ?? Unreadable();
        }

        var item = view.Items[position];
        if (item.IsEmpty)
        {
            return Messages.Text(MessageId.BattleBagEmptyPlace, _language);
        }

        var place = (view.Page * BattleBagView.PlacesPerPage) + position + 1;
        return Messages.Text(MessageId.ListOption, _language, NameAndUnits(item), place, view.ItemCount);
    }

    public string Page(int page, int lastPage) => Messages.Text(MessageId.PageOfPages, _language, page + 1, lastPage + 1);

    /// <summary>An item's sheet: its name and quantity, its description and, when a button is selected, the button.</summary>
    public string Sheet(BattleBagItem item, int? position)
    {
        var description = _words.ItemDescription(item.Number) ?? Unreadable();
        var details = position is { } selected
            ? Messages.Text(EndsASentence(description) ? MessageId.StoppedSentences : MessageId.Sentences, _language, description, SheetButton(selected))
            : description;
        return Messages.Text(MessageId.Sentences, _language, NameAndUnits(item), details);
    }

    public string SheetButton(int position) =>
        (position == BattleBagView.UseButton ? _words.Use() : _words.GoBack()) ?? Unreadable();

    private string Pocket(int pocket) => Messages.Text(PocketName(pocket), _language);

    private string Heading(int pocket, int itemCount) => itemCount == 1
        ? Messages.Text(MessageId.BagOneItem, _language, Pocket(pocket))
        : Messages.Text(MessageId.BagItemsCount, _language, Pocket(pocket), itemCount);

    private string LastUsed(int lastUsedItem)
    {
        var item = lastUsedItem == 0
            ? Messages.Text(MessageId.LastUsedItemNone, _language)
            : _words.ItemName(lastUsedItem) ?? Unreadable();
        return _words.LastUsedLabel() is { } label ? Messages.Text(MessageId.Joined, _language, label, item) : Unreadable();
    }

    private string PageButton(int lastPage, MessageId button)
    {
        var name = Messages.Text(button, _language);
        return lastPage == 0 ? Messages.Text(MessageId.Unavailable, _language, name) : name;
    }

    private string NameAndUnits(BattleBagItem item)
    {
        var name = _words.ItemName(item.Number) ?? Unreadable();
        var units = item.Quantity == 1
            ? Messages.Text(MessageId.BagOneUnit, _language)
            : Messages.Text(MessageId.BagUnits, _language, item.Quantity);
        return Messages.Text(MessageId.Joined, _language, name, units);
    }

    // The game's descriptions end in their own full stop; one that doesn't gets the tool's.
    private static bool EndsASentence(string text) => text.EndsWith(".", System.StringComparison.Ordinal) || text.EndsWith("!", System.StringComparison.Ordinal)
        || text.EndsWith("?", System.StringComparison.Ordinal);

    private static MessageId PocketName(int pocket) => pocket switch
    {
        0 => MessageId.BattlePocketRecoverHpPp,
        1 => MessageId.BattlePocketRecoverStatus,
        2 => MessageId.PocketPokeBalls,
        _ => MessageId.BattlePocketBattleItems,
    };

    private string Unreadable() => Messages.Text(MessageId.MemoryUnreadable, _language);
}
