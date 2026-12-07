namespace AccessiblePlatinum.Core;

/// <summary>
/// Everything said in a supported game, in order, after each frame and when the
/// player asks to hear it again.
/// </summary>
internal sealed class GameSpeech
{
    private readonly NewPresses _presses;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ListSpeech _lists;

    public GameSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _presses = new NewPresses(memory, addresses);
        _textBoxes = new TextBoxSpeech(memory, addresses, speech);
        _lists = new ListSpeech(memory, addresses, speech, language);
    }

    /// <summary>
    /// Looks at the game after a frame and says what started: the text boxes
    /// first, so a question goes before its option. False when something couldn't be spoken.
    /// </summary>
    public bool AfterFrame()
    {
        var pressed = _presses.AfterFrame();
        var spoken = _textBoxes.AfterFrame(pressed);
        return _lists.AfterFrame(pressed) && spoken;
    }

    /// <summary>
    /// Says again what is on screen: the page, interrupting, then the selected
    /// option. False when something couldn't be spoken; with nothing, says nothing.
    /// </summary>
    public bool Repeat()
    {
        var spoken = _textBoxes.RepeatPage();
        return _lists.Repeat() && spoken;
    }
}
