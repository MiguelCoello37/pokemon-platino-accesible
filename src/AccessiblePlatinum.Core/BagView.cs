namespace AccessiblePlatinum.Core;

/// <summary>What the Bag of the start menu shows: its list, when the game has one, and whether it is changing pocket.</summary>
internal sealed class BagView
{
    public BagView(BagList? list, bool changingPocket)
    {
        List = list;
        ChangingPocket = changingPocket;
    }

    /// <summary>The list on screen; null while the game has none, such as with an item's menu open.</summary>
    public BagList? List { get; }

    /// <summary>The player has changed pocket and the game hasn't shown the new one's list yet.</summary>
    public bool ChangingPocket { get; }
}
