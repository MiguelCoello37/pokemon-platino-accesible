namespace AccessiblePlatinum.Core;

/// <summary>What the moves menu shows selected: a slot, with its move and PP, or the button to go back.</summary>
internal sealed class MovesMenuView
{
    /// <summary>The option of the button to go back, under the four slots.</summary>
    public const int GoBackOption = 4;

    public MovesMenuView(int option, int move, int ppLeft, int ppMaximum)
    {
        Option = option;
        Move = move;
        PpLeft = ppLeft;
        PpMaximum = ppMaximum;
    }

    /// <summary>The selected option: the slot from 0 to 3, row by row, or <see cref="GoBackOption"/>.</summary>
    public int Option { get; }

    /// <summary>The move number in the selected slot; 0 for an empty slot.</summary>
    public int Move { get; }

    public int PpLeft { get; }

    public int PpMaximum { get; }
}
