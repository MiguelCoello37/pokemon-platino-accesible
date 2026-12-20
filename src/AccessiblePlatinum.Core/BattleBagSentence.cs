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
    public string FirstButton(BattleBagView view, int position) => position switch
    {
        BattleBagView.LastUsedButton => LastUsed(view),
        BattleBagView.FirstScreenGoBack => _words.GoBack() ?? Unreadable(),
        _ => Pocket(position),
    };

    /// <summary>The pocket, its items and the selected entry: what is heard when the pocket appears.</summary>
    public string Opening(BattleBagView view, int? position) =>
        position is { } selected ? Messages.Text(MessageId.Sentences, _language, Heading(view), PocketEntry(view, selected)) : Heading(view);

    /// <summary>What the cursor is on, in a pocket: an entry with its place, an empty place, a page button or the arrow.</summary>
    public string PocketEntry(BattleBagView view, int position)
    {
        switch (position)
        {
            case BattleBagView.PreviousPageButton:
                return PageButton(view, MessageId.PreviousPage);
            case BattleBagView.NextPageButton:
                return PageButton(view, MessageId.NextPage);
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

    public string Page(BattleBagView view) => Messages.Text(MessageId.PageOfPages, _language, view.Page + 1, view.LastPage + 1);

    /// <summary>An item's sheet: its name and quantity, its description and, when a button is selected, the button.</summary>
    public string Sheet(BattleBagView view, int? position)
    {
        var description = _words.ItemDescription(view.SheetItem.Number) ?? Unreadable();
        var details = position is { } selected
            ? Messages.Text(EndsASentence(description) ? MessageId.StoppedSentences : MessageId.Sentences, _language, description, SheetButton(selected))
            : description;
        return Messages.Text(MessageId.Sentences, _language, NameAndUnits(view.SheetItem), details);
    }

    public string SheetButton(int position) =>
        (position == BattleBagView.UseButton ? _words.Use() : _words.GoBack()) ?? Unreadable();

    private string Pocket(int pocket) => Messages.Text(PocketName(pocket), _language);

    private string Heading(BattleBagView view) => view.ItemCount == 1
        ? Messages.Text(MessageId.BagOneItem, _language, Pocket(view.Pocket))
        : Messages.Text(MessageId.BagItemsCount, _language, Pocket(view.Pocket), view.ItemCount);

    private string LastUsed(BattleBagView view)
    {
        var item = view.LastUsedItem == 0
            ? Messages.Text(MessageId.LastUsedItemNone, _language)
            : _words.ItemName(view.LastUsedItem) ?? Unreadable();
        return _words.LastUsedLabel() is { } label ? Messages.Text(MessageId.Joined, _language, label, item) : Unreadable();
    }

    private string PageButton(BattleBagView view, MessageId button)
    {
        var name = Messages.Text(button, _language);
        return view.LastPage == 0 ? Messages.Text(MessageId.Unavailable, _language, name) : name;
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
