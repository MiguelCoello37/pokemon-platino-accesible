namespace AccessiblePlatinum.Core;

/// <summary>Where the team screen's words are in a ROM version's texts file.</summary>
public sealed class PartyTexts
{
    public PartyTexts(int bank, int leaveEntry)
    {
        Bank = bank;
        LeaveEntry = leaveEntry;
    }

    /// <summary>The team screen's own bank.</summary>
    public int Bank { get; }

    /// <summary>The word of the button that leaves it.</summary>
    public int LeaveEntry { get; }
}
