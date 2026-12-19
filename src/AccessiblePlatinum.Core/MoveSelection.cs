namespace AccessiblePlatinum.Core;

/// <summary>
/// The moves page with a move selected, or marked to change its place (docs/implementation/pokemon-data-screen.md).
/// The cursor is a place from 0 to 3, or the entry that leaves.
/// </summary>
internal sealed class MoveSelection
{
    // The place after the four moves.
    public const int LeaveEntry = 4;

    private MoveSelection(int cursor, int? marked)
    {
        Cursor = cursor;
        Marked = marked;
    }

    public int Cursor { get; }

    /// <summary>The place of the move marked to change its place; null while none is.</summary>
    public int? Marked { get; }

    public bool IsMarking => Marked is not null;

    public bool OnLeaveEntry => Cursor == LeaveEntry;

    public static MoveSelection Selected(int cursor) => new(cursor, null);

    public static MoveSelection Marking(int cursor, int marked) => new(cursor, marked);

    public bool SameAs(MoveSelection? other) => other is not null && Cursor == other.Cursor && Marked == other.Marked;
}
