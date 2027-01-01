using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>A selected move with all it does, as the Pokémon data say it (ST-57). Null when a word can't be read.</summary>
internal sealed class SheetSentence
{
    private const int TypeDatum = 1;
    private const int DescriptionDatum = 6;

    private readonly MoveSentence _moves;
    private readonly string _language;

    public SheetSentence(MoveSentence moves, string language)
    {
        _moves = moves;
        _language = language;
    }

    // Said all together the description follows a full stop; its data go one by one.
    public Spoken? Of(int number, int left, int maximum)
    {
        if (_moves.SheetData(number, left, maximum) is not { } data)
        {
            return null;
        }

        var said = data.Select((datum, index) => index == TypeDatum ? Say(MessageId.MoveType, datum) : datum).ToList();
        var joined = said.Take(DescriptionDatum).Aggregate((first, second) => Say(MessageId.Joined, first, second));
        return new Spoken(said, Say(MessageId.Sentences, joined, said[DescriptionDatum]));
    }

    private string Say(MessageId id, params object[] arguments) => Messages.Text(id, _language, arguments);
}
