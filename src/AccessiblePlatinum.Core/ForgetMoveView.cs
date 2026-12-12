using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What the forget-move screen shows: the list, a sheet, or neither, as while it changes.</summary>
internal enum ForgetMoveShown
{
    Neither,
    List,
    Sheet,
}

/// <summary>A move of the forget-move screen: its number and the PP left of a known one, null for the new one.</summary>
internal sealed class ForgetMove
{
    public ForgetMove(int number, int? ppLeft, int? ppMaximum)
    {
        Number = number;
        PpLeft = ppLeft;
        PpMaximum = ppMaximum;
    }

    public int Number { get; }

    public int? PpLeft { get; }

    public int? PpMaximum { get; }

    /// <summary>The move the Pokémon wants to learn: it has no PP of its own yet.</summary>
    public bool IsNew => PpLeft is null;
}

/// <summary>The forget-move screen in one frame.</summary>
internal sealed class ForgetMoveView
{
    /// <summary>The slot, and the list's position, of the new move; the four known ones come before it.</summary>
    public const int NewMoveSlot = 4;

    /// <summary>The list's positions after the moves: the contest data's button and the one to go back.</summary>
    public const int ContestPosition = 5;
    public const int GoBackPosition = 6;

    /// <summary>A sheet's positions: the button that confirms, the contest data's and the one to go back.</summary>
    public const int SheetConfirmPosition = 0;
    public const int SheetGoBackPosition = 2;

    public ForgetMoveView(ForgetMoveShown shown, bool closing, int? option, int slot, IReadOnlyList<ForgetMove> moves, bool refusing)
    {
        Shown = shown;
        Closing = closing;
        Option = option;
        Slot = slot;
        Moves = moves;
        Refusing = refusing;
    }

    public ForgetMoveShown Shown { get; }

    public bool Closing { get; }

    /// <summary>The position the cursor is on, in the list or on the sheet; null while it is hidden.</summary>
    public int? Option { get; }

    /// <summary>The slot of the move of the sheet; on the list it means nothing.</summary>
    public int Slot { get; }

    /// <summary>The five moves: the four known ones, then the new one.</summary>
    public IReadOnlyList<ForgetMove> Moves { get; }

    /// <summary>The game is refusing to forget the sheet's move, an HM's.</summary>
    public bool Refusing { get; }
}
