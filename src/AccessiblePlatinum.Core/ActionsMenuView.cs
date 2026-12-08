namespace AccessiblePlatinum.Core;

/// <summary>What the actions menu shows: the place selected, and which of its words it has.</summary>
internal sealed class ActionsMenuView
{
    public ActionsMenuView(ActionPlace? selected, bool waitsForButton, bool safariZone, bool goBackButton)
    {
        Selected = selected;
        WaitsForButton = waitsForButton;
        SafariZone = safariZone;
        GoBackButton = goBackButton;
    }

    /// <summary>The place selected; null when the menu shows nothing selected.</summary>
    public ActionPlace? Selected { get; }

    /// <summary>Whether nothing is selected until the player presses a button; false when the game is about to show it by itself.</summary>
    public bool WaitsForButton { get; }

    /// <summary>Whether it is the Safari Zone's menu: Ball, Bait and Mud.</summary>
    public bool SafariZone { get; }

    /// <summary>Whether the button to go back to the first Pokémon's menu is where Run was.</summary>
    public bool GoBackButton { get; }
}
