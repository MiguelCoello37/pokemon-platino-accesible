using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What the team screen shows: the team, in order, where the cursor is, and what the player is doing on it.</summary>
internal sealed class TeamScreenView
{
    // A menu with this many options or more wraps at its ends (pret/pokeplatinum: src/applications/party_menu, loopAround).
    private const int OptionsToWrap = 4;

    public TeamScreenView(IReadOnlyList<TeamMemberView> members, int cursor, TeamMode mode, ushort[]? question, ListView? menu, WordedPanel? panel)
    {
        Members = members;
        Cursor = cursor;
        Mode = mode;
        Question = question;
        Menu = menu;
        Panel = panel;
    }

    public TeamMode Mode { get; }

    /// <summary>What the game asks over the menu, while moving or, but from the start menu, for a Pokémon, in its characters; null when it can't be read.</summary>
    public ushort[]? Question { get; }

    /// <summary>The open menu; null outside <see cref="TeamMode.Menu"/> and while it can't be read.</summary>
    public ListView? Menu { get; }

    /// <summary>The selected Pokémon's panel when it shows a word and not the HP; null otherwise, and on the button that leaves.</summary>
    public WordedPanel? Panel { get; }

    public bool MenuWraps => Menu is { } menu && menu.Count >= OptionsToWrap;

    public IReadOnlyList<TeamMemberView> Members { get; }

    /// <summary>The selected member's place in the team, from 0; past the last one, the button that leaves.</summary>
    public int Cursor { get; }

    public bool OnLeaveButton => Cursor >= Members.Count;
}

/// <summary>What the player is doing on the team screen.</summary>
internal enum TeamMode
{
    /// <summary>Choosing a Pokémon or the button that leaves.</summary>
    Choosing,

    /// <summary>With the menu of a Pokémon or of its item open, or the list of its moves.</summary>
    Menu,

    /// <summary>Choosing where to move a Pokémon.</summary>
    Moving,

    /// <summary>Anything else: a message the screen wrote, the two rows sliding.</summary>
    Other,
}

/// <summary>What the team screen's row shows of a Pokémon.</summary>
internal sealed class TeamMemberView
{
    public TeamMemberView(ushort[]? name, int level, int hp, int maximumHp, PokemonGender gender, TeamCondition condition, bool holdsItem, bool isEgg)
    {
        Name = name;
        Level = level;
        Hp = hp;
        MaximumHp = maximumHp;
        Gender = gender;
        Condition = condition;
        HoldsItem = holdsItem;
        IsEgg = isEgg;
    }

    /// <summary>The name, in the game's characters; null when it can't be read.</summary>
    public ushort[]? Name { get; }

    public int Level { get; }

    public int Hp { get; }

    public int MaximumHp { get; }

    /// <summary>None when the row shows no gender of its own.</summary>
    public PokemonGender Gender { get; }

    public TeamCondition Condition { get; }

    public bool HoldsItem { get; }

    public bool IsEgg { get; }
}

/// <summary>The status icon of a row, numbered as the game's screen numbers it.</summary>
internal enum TeamCondition
{
    Paralyzed = 1,
    Frozen = 2,
    Asleep = 3,
    Poisoned = 4,
    Burned = 5,
    Fainted = 6,
    None = 7,
}
