namespace AccessiblePlatinum.Core;

/// <summary>
/// Everything said in a supported game, in order, after each frame and when the
/// player asks to hear it again.
/// </summary>
internal sealed class GameSpeech
{
    private readonly NewPresses _presses;
    private readonly TextBoxSpeech _textBoxes;

    public GameSpeech(IMemory memory, AddressTable addresses, ISpeech speech)
    {
        _presses = new NewPresses(memory, addresses);
        _textBoxes = new TextBoxSpeech(memory, addresses, speech);
    }

    /// <summary>Looks at the game after a frame and says what started. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var pressed = _presses.AfterFrame();
        return _textBoxes.AfterFrame(pressed);
    }

    /// <summary>Says again what is on screen, interrupting. False when it couldn't be spoken; with nothing, says nothing.</summary>
    public bool Repeat() => _textBoxes.RepeatPage();
}
