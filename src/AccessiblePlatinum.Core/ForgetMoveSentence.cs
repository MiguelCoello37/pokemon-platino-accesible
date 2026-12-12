using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What is said of a move of the forget-move screen: as an option of the list, and the data of its sheet, one
/// by one and all together. Null when a word can't be read.
/// </summary>
internal sealed class ForgetMoveSentence
{
    // The screen shows dashes for these (src/battle_sub_menus/battle_party_text.c in pret/pokeplatinum).
    private const int NoPowerUpTo = 1;
    private const int NoAccuracy = 0;

    private readonly MoveWords _moves;
    private readonly ForgetMoveWords _screen;
    private readonly string _language;

    public ForgetMoveSentence(MoveWords moves, ForgetMoveWords screen, string language)
    {
        _moves = moves;
        _screen = screen;
        _language = language;
    }

    public string? Option(ForgetMoveView view, int slot)
    {
        var move = view.Moves[slot];
        if (_moves.Name(move.Number) is not { } name || _moves.TypeName(move.Number) is not { } type
            || _moves.Data(move.Number) is not { } data)
        {
            return null;
        }

        var (left, maximum) = Pp(move, data);
        var sentence = Messages.Text(MessageId.Move, _language, name, type, left, maximum);
        return AsNew(sentence, slot);
    }

    /// <summary>The data of the sheet's move, in order: name, type, class, power, accuracy, PP and description.</summary>
    public IReadOnlyList<string>? SheetData(ForgetMoveView view)
    {
        var move = view.Moves[view.Slot];
        if (_moves.Name(move.Number) is not { } name || _moves.TypeName(move.Number) is not { } type
            || _moves.Data(move.Number) is not { } data || _screen.ClassName(data.Class) is not { } className
            || _moves.Description(move.Number) is not { } description)
        {
            return null;
        }

        var power = data.Power <= NoPowerUpTo
            ? Messages.Text(MessageId.NoPower, _language)
            : Messages.Text(MessageId.MovePower, _language, data.Power);
        var accuracy = data.Accuracy == NoAccuracy
            ? Messages.Text(MessageId.NoAccuracy, _language)
            : Messages.Text(MessageId.MoveAccuracy, _language, data.Accuracy);
        var (left, maximum) = Pp(move, data);
        return new[] { name, type, className, power, accuracy, Messages.Text(MessageId.MovePp, _language, left, maximum), description };
    }

    public string? Sheet(ForgetMoveView view) => SheetData(view) is { } data
        ? AsNew(Messages.Text(MessageId.MoveSheet, _language, data.Cast<object>().ToArray()), view.Slot)
        : null;

    // The new move has all its PP.
    private static (int Left, int Maximum) Pp(ForgetMove move, MoveData data) =>
        (move.PpLeft ?? data.Pp, move.PpMaximum ?? data.Pp);

    private string AsNew(string sentence, int slot) =>
        slot == ForgetMoveView.NewMoveSlot ? Messages.Text(MessageId.NewMove, _language, sentence) : sentence;
}
