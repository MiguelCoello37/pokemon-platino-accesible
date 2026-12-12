using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What the team screen shows: the team, in order, and where the cursor is.</summary>
internal sealed class PartyScreenView
{
    public PartyScreenView(IReadOnlyList<PartyMemberView> members, int cursor)
    {
        Members = members;
        Cursor = cursor;
    }

    public IReadOnlyList<PartyMemberView> Members { get; }

    /// <summary>The selected member's place in the team, from 0; past the last one, the button that leaves.</summary>
    public int Cursor { get; }

    public bool OnLeaveButton => Cursor >= Members.Count;
}

/// <summary>What the team screen's row shows of a Pokémon.</summary>
internal sealed class PartyMemberView
{
    public PartyMemberView(ushort[]? name, int level, int hp, int maximumHp, PokemonGender gender, PartyCondition condition, bool holdsItem, bool isEgg)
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

    public PartyCondition Condition { get; }

    public bool HoldsItem { get; }

    public bool IsEgg { get; }
}

/// <summary>The status icon of a row, numbered as the game's screen numbers it.</summary>
internal enum PartyCondition
{
    Paralyzed = 1,
    Frozen = 2,
    Asleep = 3,
    Poisoned = 4,
    Burned = 5,
    Fainted = 6,
    None = 7,
}
