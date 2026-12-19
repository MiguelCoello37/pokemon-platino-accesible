using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What the moves page says (ST-57): its moves with their type and PP, and, with a move selected, what that move
/// does, or the move being marked to change its place. Null when a word can't be read.
/// </summary>
internal sealed class MovesPageSentence
{
    private const int TypeDatum = 1;
    private const int DescriptionDatum = 6;

    private readonly MoveSentence _moves;
    private readonly PokemonDataWords _words;
    private readonly string _language;

    public MovesPageSentence(MoveSentence moves, PokemonDataWords words, string language)
    {
        _moves = moves;
        _words = words;
        _language = language;
    }

    /// <summary>The whole page, or what the selection says; `beside` is what every page shows next to its own, asked only without a selection: a selected move is said alone.</summary>
    public string? Whole(PokemonDataView view, string title, Func<List<string>?> beside)
    {
        if (view.Selection is { } selection)
        {
            return Selected(view.Pokemon, selection)?.Whole;
        }

        return beside() is { } around && Options(view.Pokemon) is { Count: > 0 } options
            ? Say(MessageId.DataPage, title, Join(around), Sentences(options))
            : null;
    }

    /// <summary>The data one by one: the page's, or the selection's.</summary>
    public IReadOnlyList<string>? Data(PokemonDataView view, Func<List<string>?> beside)
    {
        if (view.Selection is { } selection)
        {
            return Selected(view.Pokemon, selection)?.Data;
        }

        return beside() is { } around && Options(view.Pokemon) is { } options ? around.Concat(options).ToList() : null;
    }

    private Spoken? Selected(PokemonDataFields pokemon, MoveSelection selection)
    {
        if (selection.OnLeaveEntry)
        {
            return _words.MoveCancel() is { } cancel ? new Spoken(new[] { cancel }, cancel) : null;
        }

        if (pokemon.Moves.FirstOrDefault(move => move.Place == selection.Cursor) is not { } move)
        {
            return null;
        }

        if (!selection.IsMarking)
        {
            return Sheet(move);
        }

        if (selection.Cursor == selection.Marked)
        {
            return _moves.Name(move.Number) is { } name ? Alone(Say(MessageId.MovingMove, name)) : null;
        }

        return Option(move) is { } option ? Alone(option) : null;
    }

    // Said all together the description follows a full stop; its data go one by one.
    private Spoken? Sheet(KnownMove move)
    {
        if (_moves.SheetData(move.Number, move.Left, move.Maximum) is not { } data)
        {
            return null;
        }

        var said = data.Select((datum, index) => index == TypeDatum ? Say(MessageId.MoveType, datum) : datum).ToList();
        return new Spoken(said, Say(MessageId.Sentences, Join(said.Take(DescriptionDatum)), said[DescriptionDatum]));
    }

    private string? Option(KnownMove move) => _moves.OptionParts(move.Number, move.Left, move.Maximum) is { } parts
        ? Join(new[] { parts.Name, Say(MessageId.MoveType, parts.Type), parts.Pp })
        : null;

    private List<string>? Options(PokemonDataFields pokemon)
    {
        var options = new List<string>();
        foreach (var move in pokemon.Moves)
        {
            if (Option(move) is not { } option)
            {
                return null;
            }

            options.Add(option);
        }

        return options;
    }

    private static Spoken Alone(string said) => new(new[] { said }, said);

    private string Say(MessageId id, params object[] arguments) => Messages.Text(id, _language, arguments);

    private string Join(IEnumerable<string> data) => data.Aggregate((first, second) => Say(MessageId.Joined, first, second));

    private string Sentences(IEnumerable<string> sentences) => sentences.Aggregate((first, second) => Say(MessageId.Sentences, first, second));

    private sealed record Spoken(IReadOnlyList<string> Data, string Whole);
}
