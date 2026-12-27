namespace AccessiblePlatinum.Core;

/// <summary>
/// What the Bag shows: its list, when the game has one, whether it is changing pocket, and whether the Poffins
/// the player has are on screen.
/// </summary>
internal sealed class BagView
{
    public BagView(BagList? list, bool changingPocket, bool showsPoffins, SavedGame savedGame)
    {
        List = list;
        ChangingPocket = changingPocket;
        ShowsPoffins = showsPoffins;
        SavedGame = savedGame;
    }

    /// <summary>The list on screen; null while the game has none, such as with an item's menu open.</summary>
    public BagList? List { get; }

    /// <summary>The player has changed pocket and the game hasn't shown the new one's list yet.</summary>
    public bool ChangingPocket { get; }

    public bool ShowsPoffins { get; }

    public SavedGame SavedGame { get; }
}
