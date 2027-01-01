namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the battle's switch screen's words live in one ROM version's texts: the bank of the battle's party
/// screens, and the entries in it. <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class BattleSwitchTexts
{
    public BattleSwitchTexts(int bank, int question, int change, int data, int moves)
    {
        Bank = bank;
        Question = question;
        Change = change;
        Data = data;
        Moves = moves;
    }

    public int Bank { get; }

    /// <summary>What the game asks over the list.</summary>
    public int Question { get; }

    /// <summary>The big button of a Pokémon's menu, which sends it out.</summary>
    public int Change { get; }

    /// <summary>The small button that shows its data.</summary>
    public int Data { get; }

    /// <summary>The small button that shows its moves.</summary>
    public int Moves { get; }
}
