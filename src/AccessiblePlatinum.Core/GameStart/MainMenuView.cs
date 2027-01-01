namespace AccessiblePlatinum.Core;

/// <summary>The main menu's options, numbered as the game numbers them (include/main_menu/ov97_02235D18.h and src/main_menu/main_menu.c).</summary>
internal enum MainMenuOption
{
    Continue,
    NewGame,
    MysteryGift,
    Ranger,
    AdvanceGame,
    ConnectToWii,
    WfcSettings,
    WiiMessages,
}

/// <summary>The Game Boy Advance games, numbered as the game does.</summary>
internal enum AdvanceGame
{
    None,
    Ruby,
    Sapphire,
    LeafGreen,
    FireRed,
    Emerald,
}

internal enum MainMenuPhase
{
    /// <summary>The menu takes keys: an option is selected.</summary>
    Option,

    /// <summary>New Game's warning.</summary>
    Warning,

    /// <summary>Between the two, or under a notice: nothing new is on screen.</summary>
    Between,
}

/// <summary>
/// What the main menu shows. The option, its place among those shown (from 1) and how many there are only mean
/// something in the Option phase; the data's address is the application's.
/// </summary>
internal sealed record MainMenuView(MainMenuPhase Phase, uint Data, MainMenuOption Option = default, AdvanceGame Advance = default, int Position = 0, int Count = 0);
