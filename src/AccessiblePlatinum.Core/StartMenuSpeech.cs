namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of the start menu, interrupting, when the menu appears
/// and each time the selection moves; stops it when the menu goes; says it again
/// when asked. Keeps the menu it saw in the last frame.
/// </summary>
internal sealed class StartMenuSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private StartMenuView? _menu;

    public StartMenuSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the start menu was on screen in the last frame.</summary>
    public bool OnScreen => _menu is not null;

    /// <summary>Looks at the game after a frame. False when the option couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _menu;
        _menu = StartMenu.Find(_memory, _addresses);
        // Closing or choosing: the option stops, and the closing itself is never said.
        _stop.See(_menu is not null);
        if (_menu is null)
        {
            return true;
        }

        // The menu goes round, so every press moves the selection: no press leaves it still.
        return (previous is not null && _menu.Selected == previous.Selected) || Say(_menu);
    }

    /// <summary>Says the selected option again, interrupting. False when it couldn't be spoken; with no menu, says nothing.</summary>
    public bool Repeat() => _menu is null || Say(_menu);

    private bool Say(StartMenuView menu)
    {
        var option = GameText.Speech(menu.SelectedCharacters, 0, menu.SelectedCharacters.Length);
        var text = menu.SelectedIsTrainerCard ? Messages.Text(MessageId.TrainerCardOption, _language, option) : option;
        return _speech.Speak(text, interrupt: true);
    }
}
