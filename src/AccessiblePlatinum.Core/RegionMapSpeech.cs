namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the region map: the square of the cursor when the map appears and when the cursor moves to one that sounds
/// different, again with T; stops on a square with no name and when the map closes (ST-75). The buttons aren't read:
/// a press that moves no cursor says nothing.
/// </summary>
internal sealed class RegionMapSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly RegionMapSentence _sentence;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;

    // The last square the game had finished writing, and what it sounds like: null for one with no name.
    private RegionMapSquare? _square;
    private string? _words;

    public RegionMapSpeech(IMemory memory, AddressTable addresses, RegionMapSentence sentence, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    /// <summary>Whether the map was on screen in the last frame.</summary>
    public bool OnScreen { get; private set; }

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = RegionMapScreen.Find(_memory, _addresses);
        OnScreen = view is not null;
        _stop.See(OnScreen);
        if (view is null)
        {
            _square = null;
            _words = null;
            return true;
        }

        // A square whose name couldn't be read is looked at again, so T doesn't keep the error once it can.
        if (view.Square is not { } square || (_square is { NameIsUnreadable: false } && _square.IsAt(square)))
        {
            return true;
        }

        var previous = _square;
        var previousWords = _words;
        _square = square;
        _words = _sentence.Square(square, view.IsFly);
        if (_words is null)
        {
            _speech.Silence();
            return true;
        }

        if (previous is null)
        {
            return Say(view.IsFly ? _sentence.FlyOpening(_words) : _words);
        }

        return _words == previousWords || Say(_words);
    }

    /// <summary>Says the square again, without the question. False when it couldn't be spoken; with no name, says nothing.</summary>
    public bool Repeat() => _words is null || Say(_words);

    private bool Say(string words) => _speech.Speak(words, interrupt: true);
}
