using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The page to choose a move to forget, as the game keeps it in a frame.</summary>
internal sealed class LearnMoveView
{
    /// <summary>The entry below the four moves: the new one, or the one to leave.</summary>
    public const int FifthEntry = 4;

    public LearnMoveView(PokemonDataPage page, int cursor, IReadOnlyList<KnownMove> moves, int toLearn, ushort[]? lastText)
    {
        Page = page;
        Cursor = cursor;
        Moves = moves;
        ToLearn = toLearn;
        LastText = lastText;
    }

    public PokemonDataPage Page { get; }

    public int Cursor { get; }

    public IReadOnlyList<KnownMove> Moves { get; }

    /// <summary>The number of the move to learn; 0 for none, as at the move deleter.</summary>
    public int ToLearn { get; }

    /// <summary>The last text the screen wrote: the description of a move, or the warning of an HM one. Null when it can't be read.</summary>
    public ushort[]? LastText { get; }
}
