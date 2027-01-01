namespace AccessiblePlatinum.Core;

/// <summary>What is said of a square of the region map, with the game's name and question.</summary>
internal sealed class RegionMapSentence
{
    private readonly RegionMapTexts _texts;
    private readonly RomWords _words;
    private readonly string _language;

    public RegionMapSentence(RegionMapTexts texts, RomWords words, string language)
    {
        _texts = texts;
        _words = words;
        _language = language;
    }

    /// <summary>The square; null when there is nothing to say of it.</summary>
    public string? Square(RegionMapSquare square, bool inFlyMap)
    {
        if (!square.HasName)
        {
            return square.PlayerIsHere ? Messages.Text(MessageId.RegionMapYouAreHereUnnamed, _language) : null;
        }

        if (square.Name is null)
        {
            return Messages.Text(MessageId.MemoryUnreadable, _language);
        }

        var words = GameText.Speech(square.Name, 0, square.Name.Length);
        if (square.Destination is { IsSquareOfARoute: false, CanFly: false })
        {
            words = Messages.Text(MessageId.RegionMapNotVisited, _language, words);
        }
        else if (inFlyMap && square.Destination is { IsSquareOfARoute: true, CanFly: true })
        {
            words = Messages.Text(MessageId.RegionMapCanFly, _language, words);
        }

        // Last, whatever else is said of the square (plan core/st-75, D2).
        return square.PlayerIsHere ? Messages.Text(MessageId.RegionMapYouAreHere, _language, words) : words;
    }

    /// <summary>What Fly's map says when it appears: the game's question and the square.</summary>
    public string FlyOpening(string square) =>
        _words.Text(_texts.Bank, _texts.FlyQuestion) is { } question
            ? Messages.Text(MessageId.StoppedSentences, _language, question, square)
            : Messages.Text(MessageId.MemoryUnreadable, _language);
}
