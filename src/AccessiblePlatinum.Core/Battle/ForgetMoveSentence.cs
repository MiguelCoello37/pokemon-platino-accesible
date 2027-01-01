using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What is said of a move of the forget-move screen: as an option of the list, and the data of its sheet, one
/// by one and all together. Null when a word can't be read.
/// </summary>
internal sealed class ForgetMoveSentence
{
    private readonly MoveSentence _moves;
    private readonly string _language;

    public ForgetMoveSentence(MoveSentence moves, string language)
    {
        _moves = moves;
        _language = language;
    }

    public string? Option(ForgetMove move) => Pp(move) is { } pp && _moves.Option(move.Number, pp.Left, pp.Maximum) is { } option
        ? AsNew(option, move)
        : null;

    /// <summary>The data of the sheet's move, in order: name, type, class, power, accuracy, PP and description.</summary>
    public IReadOnlyList<string>? SheetData(ForgetMove move) => Pp(move) is { } pp
        ? _moves.SheetData(move.Number, pp.Left, pp.Maximum)
        : null;

    public string? Sheet(ForgetMove move) => SheetData(move) is { } data
        ? AsNew(Messages.Text(MessageId.MoveSheet, _language, data.Cast<object>().ToArray()), move)
        : null;

    // The new move has all its PP.
    private (int Left, int Maximum)? Pp(ForgetMove move)
    {
        if (move.PpLeft is { } left && move.PpMaximum is { } maximum)
        {
            return (left, maximum);
        }

        return _moves.Data(move.Number) is { } data ? (move.PpLeft ?? data.Pp, move.PpMaximum ?? data.Pp) : null;
    }

    private string AsNew(string sentence, ForgetMove move) =>
        move.IsNew ? Messages.Text(MessageId.NewMove, _language, sentence) : sentence;
}
