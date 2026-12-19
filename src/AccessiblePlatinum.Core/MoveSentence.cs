using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What is said of a move, wherever the game lists it: as an option, and the data of its sheet one by one. The
/// PP are the Pokémon's own, since a move's PP change with use. Null when a word can't be read.
/// </summary>
internal sealed class MoveSentence
{
    // The screen shows dashes for these (src/battle_sub_menus/battle_party_text.c in pret/pokeplatinum).
    private const int NoPowerUpTo = 1;
    private const int NoAccuracy = 0;

    private readonly MoveWords _moves;
    private readonly string _language;

    public MoveSentence(MoveWords moves, string language)
    {
        _moves = moves;
        _language = language;
    }

    /// <summary>The move's own data: a move still to learn has all its PP.</summary>
    public MoveData? Data(int number) => _moves.Data(number);

    public string? Name(int number) => _moves.Name(number);

    public string? Option(int number, int left, int maximum) => OptionParts(number, left, maximum) is { } parts
        ? Messages.Text(MessageId.Move, _language, parts.Name, parts.Type, left, maximum)
        : null;

    /// <summary>The words of an option: the move's name and type, and its PP said.</summary>
    public (string Name, string Type, string Pp)? OptionParts(int number, int left, int maximum) =>
        _moves.Name(number) is { } name && _moves.TypeName(number) is { } type
            ? (name, type, Messages.Text(MessageId.MovePp, _language, left, maximum))
            : null;

    /// <summary>The data of the sheet's move, in order: name, type, class, power, accuracy, PP and description.</summary>
    public IReadOnlyList<string>? SheetData(int number, int left, int maximum)
    {
        if (_moves.Name(number) is not { } name || _moves.TypeName(number) is not { } type
            || _moves.Data(number) is not { } data || _moves.ClassName(data.Class) is not { } className
            || _moves.Description(number) is not { } description)
        {
            return null;
        }

        var power = data.Power <= NoPowerUpTo
            ? Messages.Text(MessageId.NoPower, _language)
            : Messages.Text(MessageId.MovePower, _language, data.Power);
        var accuracy = data.Accuracy == NoAccuracy
            ? Messages.Text(MessageId.NoAccuracy, _language)
            : Messages.Text(MessageId.MoveAccuracy, _language, data.Accuracy);
        return new[] { name, type, className, power, accuracy, Messages.Text(MessageId.MovePp, _language, left, maximum), description };
    }
}
