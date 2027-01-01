namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the forget-move screen's words live in one ROM version's texts: the bank of the battle's party
/// screens, and the entries in it. <see cref="RomVersions"/> cites where they come from.
/// </summary>
public sealed class ForgetMoveTexts
{
    public ForgetMoveTexts(int bank, int physical, int status, int special, int confirm, int confirmNew, int hmWarning)
    {
        Bank = bank;
        Physical = physical;
        Status = status;
        Special = special;
        Confirm = confirm;
        ConfirmNew = confirmNew;
        HmWarning = hmWarning;
    }

    public int Bank { get; }

    /// <summary>The names of the classes, as the two that follow.</summary>
    public int Physical { get; }

    public int Status { get; }

    public int Special { get; }

    /// <summary>The button that forgets a known move.</summary>
    public int Confirm { get; }

    /// <summary>The button that gives up the new move.</summary>
    public int ConfirmNew { get; }

    /// <summary>What the game says when the move can't be forgotten.</summary>
    public int HmWarning { get; }
}
