namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the battle menus' words live in one ROM version's texts: the bank of the
/// battle's texts, and the entries in it. <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class BattleTexts
{
    public BattleTexts(int bank, int fight, int bag, int pokemon, int run, int actionsGoBack, int movesGoBack, int ball, int bait, int mud)
    {
        Bank = bank;
        Fight = fight;
        Bag = bag;
        Pokemon = pokemon;
        Run = run;
        ActionsGoBack = actionsGoBack;
        MovesGoBack = movesGoBack;
        Ball = ball;
        Bait = bait;
        Mud = mud;
    }

    public int Bank { get; }

    public int Fight { get; }

    public int Bag { get; }

    public int Pokemon { get; }

    public int Run { get; }

    /// <summary>The actions menu's button to go back to the first Pokémon's menu, in a double battle.</summary>
    public int ActionsGoBack { get; }

    /// <summary>The moves menu's button to go back (`BattleStrings_Text_Cancel2`).</summary>
    public int MovesGoBack { get; }

    /// <summary>The Safari Zone's, as the two that follow.</summary>
    public int Ball { get; }

    public int Bait { get; }

    public int Mud { get; }
}
