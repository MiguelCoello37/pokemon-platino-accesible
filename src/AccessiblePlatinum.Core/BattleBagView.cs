using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What the battle's Bag shows: its first screen of buttons, a pocket's page of items, an item's sheet, a message over
/// the sheet, or nothing of these; or a frame that can't be read, which is neither the screen going away nor anything new.
/// </summary>
internal enum BattleBagShown
{
    Unreadable,
    Neither,
    First,
    Pocket,
    Sheet,
    Message,
}

/// <summary>An item of a pocket's page: its number and quantity. Number 0 is a place with no item.</summary>
internal readonly record struct BattleBagItem(int Number, int Quantity)
{
    public bool IsEmpty => Number == 0;
}

/// <summary>
/// The battle's Bag as the tool reads it from memory (docs/implementation/battle-bag-screen.md): what is shown, whether
/// it is closing, the cursor, the pocket with its page, and what each screen needs of the items.
/// </summary>
internal sealed class BattleBagView
{
    // On the first screen: the four pockets are 0 to 3, then the button of the item used last and the arrow.
    public const int PocketCount = 4;
    public const int LastUsedButton = 4;
    public const int FirstScreenGoBack = 5;

    // In a pocket: the six places of a page are 0 to 5, then the page before, the page after and the arrow.
    public const int PlacesPerPage = 6;
    public const int PreviousPageButton = 6;
    public const int NextPageButton = 7;
    public const int PocketGoBack = 8;

    // On a sheet: the button that uses the item, then the arrow.
    public const int UseButton = 0;
    public const int SheetGoBack = 1;

    public BattleBagView(BattleBagShown shown, bool closing, int? cursor, int pocket, int page, int lastPage, int itemCount,
        IReadOnlyList<BattleBagItem> items, BattleBagItem sheetItem, int lastUsedItem)
    {
        Shown = shown;
        Closing = closing;
        Cursor = cursor;
        Pocket = pocket;
        Page = page;
        LastPage = lastPage;
        ItemCount = itemCount;
        Items = items;
        SheetItem = sheetItem;
        LastUsedItem = lastUsedItem;
    }

    public BattleBagShown Shown { get; }

    public bool Closing { get; }

    /// <summary>The position the cursor is on; null while it is hidden or nothing shows it.</summary>
    public int? Cursor { get; }

    /// <summary>The pocket shown: 0 to 3, in the order of the first screen's buttons.</summary>
    public int Pocket { get; }

    /// <summary>The page of the pocket, from 0.</summary>
    public int Page { get; }

    /// <summary>The pocket's last page, from 0: a pocket of one page, or none, is 0.</summary>
    public int LastPage { get; }

    /// <summary>How many different items the pocket holds.</summary>
    public int ItemCount { get; }

    /// <summary>The six places of the page, in the order the screen lays them out.</summary>
    public IReadOnlyList<BattleBagItem> Items { get; }

    /// <summary>On a sheet, the item it shows.</summary>
    public BattleBagItem SheetItem { get; }

    /// <summary>The number of the item used last; 0 while none has been used.</summary>
    public int LastUsedItem { get; }
}
