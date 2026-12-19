namespace AccessiblePlatinum.Core;

internal enum MoveSelectionMode
{
    Selected,
    Marking,
}

/// <summary>
/// The moves page with a move selected, or marked to change its place (docs/implementation/pokemon-data-screen.md).
/// The cursor is a place from 0 to 3, or the entry that leaves; the marked move only counts while marking.
/// </summary>
internal sealed class MoveSelection
{
    public const int LeaveEntry = 4;

    public MoveSelection(MoveSelectionMode mode, int cursor, int marked)
    {
        Mode = mode;
        Cursor = cursor;
        Marked = mode == MoveSelectionMode.Marking ? marked : 0;
    }

    public MoveSelectionMode Mode { get; }

    public int Cursor { get; }

    /// <summary>The place of the move marked to change its place; 0 when none is.</summary>
    public int Marked { get; }

    public bool OnLeaveEntry => Cursor == LeaveEntry;

    public bool SameAs(MoveSelection? other) => other is not null && Mode == other.Mode && Cursor == other.Cursor && Marked == other.Marked;
}

/// <summary>A move the Pokémon knows, in its place on the page, with its own PP.</summary>
internal sealed record KnownMove(int Place, int Number, int Left, int Maximum);
