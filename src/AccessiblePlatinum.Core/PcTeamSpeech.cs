namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the PC's team window: the selected entry when the window appears and when the cursor moves, interrupting;
/// it stops when the window goes, and T says the entry again (ST-68).
/// </summary>
internal sealed class PcTeamSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly PcTeamSentence _sentence;
    private readonly ISpeech _speech;
    private PcTeamWindowView? _view;

    public PcTeamSpeech(IMemory memory, AddressTable addresses, PcTeamSentence sentence, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
    }

    /// <summary>Whether the team window was on screen in the last frame.</summary>
    public bool OnScreen => _view is not null;

    /// <summary>Looks at the game after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _view;
        _view = PcScreen.Find(_memory, _addresses);
        if (_view is null)
        {
            if (previous is not null)
            {
                _speech.Silence();
            }

            return true;
        }

        return previous?.Position == _view.Position || _speech.Speak(_sentence.Entry(_view), interrupt: true);
    }

    /// <summary>Says again the selected entry, interrupting; with no window, nothing. False when it couldn't be spoken.</summary>
    public bool Repeat() => _view is null || _speech.Speak(_sentence.Entry(_view), interrupt: true);
}
