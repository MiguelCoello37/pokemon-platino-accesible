using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What is said of the selected entry of the page to choose a move to forget. Null when a word can't be read.</summary>
internal sealed class LearnMoveSentence
{
    private readonly SheetSentence _sheets;
    private readonly MoveSentence _moves;
    private readonly PokemonDataWords _words;
    private readonly string _language;

    public LearnMoveSentence(MoveSentence moves, PokemonDataWords words, string language)
    {
        _sheets = new SheetSentence(moves, language);
        _moves = moves;
        _words = words;
        _language = language;
    }

    public Spoken? Entry(LearnMoveView view)
    {
        if (view.Cursor != LearnMoveView.FifthEntry)
        {
            return view.Moves.FirstOrDefault(move => move.Place == view.Cursor) is { } known
                ? Move(view.Page, known.Number, known.Left, known.Maximum)
                : null;
        }

        if (view.ToLearn == 0)
        {
            return _words.MoveCancel() is { } cancel ? new Spoken(new[] { cancel }, cancel) : null;
        }

        // A move still to learn has all its PP.
        return _moves.Data(view.ToLearn) is { } data && Move(view.Page, view.ToLearn, data.Pp, data.Pp) is { } spoken
            ? spoken with { Whole = Say(MessageId.NewMove, spoken.Whole) }
            : null;
    }

    /// <summary>The selected entry after the page's title, as a change of page says it.</summary>
    public string? Titled(LearnMoveView view) =>
        _words.Title(view.Page) is { } title && Entry(view) is { } entry ? Say(MessageId.Sentences, title, entry.Whole) : null;

    public string? Warning() => _words.HmWarning();

    private Spoken? Move(PokemonDataPage page, int number, int left, int maximum)
    {
        if (page == PokemonDataPage.Moves)
        {
            return _sheets.Of(number, left, maximum);
        }

        if (_moves.Name(number) is not { } name)
        {
            return null;
        }

        var pp = Say(MessageId.MovePp, left, maximum);
        return new Spoken(new[] { name, pp }, Say(MessageId.Joined, name, pp));
    }

    private string Say(MessageId id, params object[] arguments) => Messages.Text(id, _language, arguments);
}
