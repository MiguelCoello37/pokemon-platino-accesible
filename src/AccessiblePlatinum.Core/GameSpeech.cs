namespace AccessiblePlatinum.Core;

/// <summary>
/// Everything said in a supported game, in order, after each frame and when the
/// player asks to hear it again; and the touch the player asks for.
/// </summary>
internal sealed class GameSpeech
{
    private readonly NewPresses _presses;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ListSpeech _lists;
    private readonly TouchSpeech _touch;

    public GameSpeech(IMemory memory, AddressTable addresses, ISpeech speech, ITouchScreen touchScreen, string language)
    {
        _presses = new NewPresses(memory, addresses);
        _textBoxes = new TextBoxSpeech(memory, addresses, speech);
        _lists = new ListSpeech(memory, addresses, speech, language);
        _touch = new TouchSpeech(memory, addresses, speech, touchScreen, language);
    }

    /// <summary>
    /// Looks at the game after a frame and says what started: the text boxes
    /// first, so a question goes before its option, and the prompt last. False
    /// when something couldn't be spoken.
    /// </summary>
    public bool AfterFrame()
    {
        // Whatever ended the wait, a button or the touch, the next page interrupts (plan core/st-10, D2).
        var waiting = _touch.IsWaiting;
        if (_touch.Waited && !waiting)
        {
            _textBoxes.GoOn();
        }

        var pressed = _presses.AfterFrame();
        var spoken = _textBoxes.AfterFrame(pressed);
        spoken &= _lists.AfterFrame(pressed);
        return _touch.AfterFrame(waiting) && spoken;
    }

    /// <summary>
    /// Says again what is on screen: the page, interrupting, then the selected
    /// option and the prompt. False when something couldn't be spoken; with
    /// nothing, says nothing.
    /// </summary>
    public bool Repeat()
    {
        var spoken = _textBoxes.RepeatPage();
        spoken &= _lists.Repeat();
        return _touch.Repeat() && spoken;
    }

    /// <summary>Touches where the game waits for a touch, or says there is nothing to touch. False when that couldn't be spoken.</summary>
    public bool Touch() => _touch.Touch();
}
