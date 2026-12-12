namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected entry of the team screen when the screen appears and when the
/// cursor moves, and stops it when the screen goes. T says it again (ST-52).
/// </summary>
internal sealed class TeamSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly TeamSentence _sentence;
    private readonly ISpeech _speech;
    private TeamScreenView? _view;

    public TeamSpeech(IMemory memory, AddressTable addresses, TeamSentence sentence, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
    }

    /// <summary>Whether the team screen was on screen in the last frame.</summary>
    public bool OnScreen => _view is not null;

    /// <summary>Looks at the game after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _view;
        _view = TeamScreen.Find(_memory, _addresses);
        if (_view is null)
        {
            if (previous is not null)
            {
                _speech.Silence();
            }

            return true;
        }

        return previous?.Cursor == _view.Cursor || _speech.Speak(_sentence.Entry(_view), interrupt: true);
    }

    /// <summary>Says the selected entry again, interrupting. False when it couldn't be spoken; with no screen, says nothing.</summary>
    public bool Repeat() => _view is null || _speech.Speak(_sentence.Entry(_view), interrupt: true);
}
