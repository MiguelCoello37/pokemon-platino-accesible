namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the screen of a Pokémon's data: the whole page when the data appear and when the page or the Pokémon
/// changes, again with T, and its data one by one with J, K and L; stops it when the data close (ST-54).
/// </summary>
internal sealed class PokemonDataSpeech : ISaysAgain, IGoesThrough
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly PokemonDataSentence _sentence;
    private readonly ISpeech _speech;
    // Given only what this screen said: one that closes before saying anything has nothing of its own to stop.
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private readonly DataCursor _data = new();
    private PokemonDataView? _previous;
    private PokemonDataView? _said;

    public PokemonDataSpeech(IMemory memory, AddressTable addresses, PokemonDataSentence sentence, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the data were on screen in the last frame.</summary>
    public bool OnScreen => _previous is not null;

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = PokemonDataScreen.Find(_memory, _addresses);
        if (view is null || view.Closing)
        {
            _stop.See(false);
            _previous = null;
            _said = null;
            return true;
        }

        var previous = _previous;
        _previous = view;
        // A change of Pokémon writes the screen over two frames: a page is said once two in a row read the same (plan core/st-54, D1).
        if (previous is null || !previous.SameReading(view) || (_said is not null && _said.SameSubject(view)))
        {
            return true;
        }

        _said = view;
        _stop.See(true);
        _data.Reset();
        return _speech.Speak(_sentence.Page(view), interrupt: true);
    }

    /// <summary>Says the whole page again, interrupting. False when it couldn't be spoken; before it was first said, says nothing.</summary>
    public bool? Repeat() => _said is null || _speech.Speak(_sentence.Page(_said), interrupt: true);

    /// <summary>J, K or L: says a datum of the page, interrupting; nothing on a page without data. False when it couldn't be spoken.</summary>
    public bool? Press(Direction direction)
    {
        if (_said is null)
        {
            return true;
        }

        var data = _sentence.Data(_said);
        if (data is { Count: 0 })
        {
            return true;
        }

        var words = data is null ? Messages.Text(MessageId.MemoryUnreadable, _language) : _data.Move(direction, data);
        return _speech.Speak(words, interrupt: true);
    }
}
