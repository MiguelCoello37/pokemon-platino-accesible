using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The moves page as the screen keeps it: the Pokémon's moves among its fields, and the cursors of the selection
/// (docs/implementation/pokemon-data-screen.md, "The moves page: selection and marking").
/// </summary>
internal static class MovesPageReader
{
    // Two nibbles after the page byte: the cursor and the move marked. Outside the two steps below the byte keeps the
    // last cursor, so only then is there a selection to read.
    internal const uint CursorOffset = 0x6A5;
    private const uint MoveSelectedState = 7;
    private const uint MoveMarkedState = 8;
    private const int CursorMask = 0x0F;
    private const int MarkedShift = 4;

    // Within the fields the screen reads from 0x250: the four moves, their PP and their maximum PP.
    private const int MovesOffset = 0x34;
    private const int PpOffset = 0x3C;
    private const int MaximumPpOffset = 0x40;
    private const int MovePlaces = 4;

    public static MoveSelection? ReadSelection(IMemory memory, OverworldApplication screen)
    {
        if (screen.State is not (MoveSelectedState or MoveMarkedState)
            || !memory.TryReadByte(screen.Data + CursorOffset, out var cursors)
            || (cursors & CursorMask) > MoveSelection.LeaveEntry)
        {
            return null;
        }

        var cursor = cursors & CursorMask;
        return screen.State == MoveMarkedState
            ? MoveSelection.Marking(cursor, cursors >> MarkedShift)
            : MoveSelection.Selected(cursor);
    }

    public static IReadOnlyList<KnownMove> ReadMoves(byte[] fields)
    {
        var moves = new List<KnownMove>();
        for (var place = 0; place < MovePlaces; place++)
        {
            var number = LittleEndian.UInt16(fields, MovesOffset + (2 * place));
            if (number != 0)
            {
                moves.Add(new KnownMove(place, number, fields[PpOffset + place], fields[MaximumPpOffset + place]));
            }
        }

        return moves;
    }
}
