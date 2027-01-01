namespace AccessiblePlatinum.Core;

/// <summary>Where the team screen's words are in a ROM version's texts file.</summary>
public sealed class TeamTexts
{
    public TeamTexts(int bank, int leaveEntry, int ableEntry, int unableEntry, int learnedEntry, int stoneWorksEntry, int stoneFailsEntry)
    {
        Bank = bank;
        LeaveEntry = leaveEntry;
        AbleEntry = ableEntry;
        UnableEntry = unableEntry;
        LearnedEntry = learnedEntry;
        StoneWorksEntry = stoneWorksEntry;
        StoneFailsEntry = stoneFailsEntry;
    }

    /// <summary>The team screen's own bank.</summary>
    public int Bank { get; }

    /// <summary>The word of the button that leaves it.</summary>
    public int LeaveEntry { get; }

    /// <summary>A panel's word when the Pokémon can learn the move.</summary>
    public int AbleEntry { get; }

    /// <summary>A panel's word when it can't.</summary>
    public int UnableEntry { get; }

    /// <summary>A panel's word when it knows the move already.</summary>
    public int LearnedEntry { get; }

    /// <summary>A panel's word when the evolution stone works on the Pokémon.</summary>
    public int StoneWorksEntry { get; }

    /// <summary>A panel's word when it doesn't.</summary>
    public int StoneFailsEntry { get; }
}
