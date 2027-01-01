namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of a battle's moves menu, interrupting, when the game
/// shows it and each time the selection moves; stops it when the menu goes. Keeps
/// the option it saw in the last frame.
/// </summary>
internal sealed class MovesMenuSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly MoveWords _words;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private MovesMenuView? _menu;

    public MovesMenuSpeech(IMemory memory, AddressTable addresses, MoveWords words, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _words = words;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the menu was on screen in the last frame.</summary>
    public bool OnScreen => _menu is not null;

    /// <summary>Looks at the game after a frame. False when the option couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _menu;
        _menu = MovesMenu.Find(_memory, _addresses);
        // Choosing or going back: the option stops, also a page asked for with T (plan core/st-20, D4).
        _stop.See(_menu is not null);
        if (_menu is null)
        {
            return true;
        }
        // The menu doesn't go round: a press at an edge leaves the option as it was, and says nothing.
        return (previous is not null && _menu.Option == previous.Option) || Say(_menu);
    }

    private bool Say(MovesMenuView menu)
    {
        var text = Words(menu) ?? Messages.Text(MessageId.MemoryUnreadable, _language);
        return _speech.Speak(text, interrupt: true);
    }

    private string? Words(MovesMenuView menu)
    {
        if (menu.Option == MovesMenuView.GoBackOption)
        {
            return _words.GoBack();
        }
        if (menu.Move == 0)
        {
            return Messages.Text(MessageId.EmptyMoveSlot, _language);
        }
        return _words.Name(menu.Move) is { } name && _words.TypeName(menu.Move) is { } type
            ? Messages.Text(MessageId.Move, _language, name, type, menu.PpLeft, menu.PpMaximum)
            : null;
    }
}
