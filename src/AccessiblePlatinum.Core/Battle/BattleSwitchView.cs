using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What the switch screen shows: the list of Pokémon, the menu of the chosen one, a message, or nothing of these;
/// or a frame that can't be read, which is neither the screen going away nor anything new on it.
/// </summary>
internal enum BattleSwitchShown
{
    Unreadable,
    Neither,
    List,
    Menu,
    Message,
}

/// <summary>One of the Pokémon of the list, as the screen shows it, and whether it is one of those fighting.</summary>
internal sealed class BattleSwitchMember
{
    public BattleSwitchMember(TeamMemberView view, bool isFighting)
    {
        View = view;
        IsFighting = isFighting;
    }

    public TeamMemberView View { get; }

    public bool IsFighting { get; }
}

/// <summary>
/// The battle's switch screen as the tool reads it from memory (docs/implementation/battle-switch-screen.md): what is
/// shown, whether it is closing, the cursor and the Pokémon of the list in the order the screen lays them out.
/// </summary>
internal sealed class BattleSwitchView
{
    /// <summary>On the list, the position after the Pokémon is the button to go back.</summary>
    public const int ListGoBackPosition = 6;

    // On the menu: the big button, the two small ones and the arrow.
    public const int ChangeButton = 0;
    public const int DataButton = 1;
    public const int MovesButton = 2;
    public const int MenuGoBackPosition = 3;

    public BattleSwitchView(BattleSwitchShown shown, bool closing, int? cursor, IReadOnlyList<BattleSwitchMember> members)
    {
        Shown = shown;
        Closing = closing;
        Cursor = cursor;
        Members = members;
    }

    public BattleSwitchShown Shown { get; }

    public bool Closing { get; }

    /// <summary>The position the cursor is on; null while it is hidden or nothing shows it.</summary>
    public int? Cursor { get; }

    public IReadOnlyList<BattleSwitchMember> Members { get; }
}
