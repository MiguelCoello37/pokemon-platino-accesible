namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of a battle's actions menu: when the menu appears, once
/// what is being spoken ends; when the player's press shows or moves the selection,
/// interrupting. Stops it when the player chooses. The option waits here, not in the
/// speech engine's queue, where T would lose it (plan core/st-21, D1).
/// </summary>
internal sealed class ActionsMenuSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ActionWords _words;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private ActionsMenuView? _menu;
    private bool _waiting;

    public ActionsMenuSpeech(IMemory memory, AddressTable addresses, ActionWords words, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _words = words;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the menu was on screen in the last frame, with an option selected or not.</summary>
    public bool OnScreen => _menu is not null;

    /// <summary>Looks at the game after a frame. False when the option couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _menu;
        _menu = ActionsMenu.Find(_memory, _addresses);
        // Also the battle's text, when the option was still waiting for it to end (plan core/st-21, D3).
        _stop.See(_menu?.Selected is not null);
        if (_menu?.Selected is not { } place)
        {
            _waiting = false;
            return true;
        }

        var shownByTheGame = previous?.Selected is null && previous is not { WaitsForButton: true };
        if (!shownByTheGame && previous?.Selected != place)
        {
            _waiting = false;
            return Say(_menu, place, interrupt: true);
        }

        _waiting |= shownByTheGame;
        if (!_waiting || _speech.IsSpeaking)
        {
            return true;
        }
        _waiting = false;
        return Say(_menu, place, interrupt: false);
    }

    private bool Say(ActionsMenuView menu, ActionPlace place, bool interrupt) =>
        _speech.Speak(_words.Word(menu, place) ?? Messages.Text(MessageId.MemoryUnreadable, _language), interrupt);
}
