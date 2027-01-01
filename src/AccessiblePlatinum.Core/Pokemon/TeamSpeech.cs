namespace AccessiblePlatinum.Core;

/// <summary>
/// Says what the team screen starts showing: when it appears, what it asks a Pokémon for, if it does, and the selected
/// entry; the entry alone when the cursor moves or choosing comes back; the menu of a Pokémon with its question, and its options as they are selected; the
/// question of the change of order. It stops when the screen goes, and T says it again (ST-52, ST-53, ST-87).
/// </summary>
internal sealed class TeamSpeech : ISaysAgain
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly NewPresses _presses;
    private readonly TeamSentence _sentence;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ListSpeech _yesNo;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private TeamScreenView? _view;

    public TeamSpeech(IMemory memory, AddressTable addresses, NewPresses presses, TeamSentence sentence, TextBoxSpeech textBoxes, ListSpeech yesNo, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _presses = presses;
        _sentence = sentence;
        _textBoxes = textBoxes;
        _yesNo = yesNo;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    /// <summary>Whether the team screen was on screen in the last frame.</summary>
    public bool OnScreen => _view is not null;

    /// <summary>Looks at the game after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _view;
        _view = TeamScreen.Find(_memory, _addresses);
        _stop.See(_view is not null);
        if (_view is null)
        {
            return true;
        }

        return Started(previous, _view) is not { } said || _speech.Speak(said, interrupt: true);
    }

    /// <summary>
    /// Says again what is selected: the option of the menu, or the entry; over anything else, such as a
    /// message of the screen, the page on screen, and after it the answer of its Yes/No, if there is one.
    /// False when something couldn't be spoken; with nothing, says nothing.
    /// </summary>
    public bool? Repeat()
    {
        var repeated = RepeatSelected();
        return _yesNo.Repeat() && repeated;
    }

    private bool RepeatSelected() => _view switch
    {
        null => true,
        { Mode: TeamMode.Choosing or TeamMode.Moving } view => _speech.Speak(_sentence.Entry(view), interrupt: true),
        { Mode: TeamMode.Menu, Menu: { } menu } => _speech.Speak(_sentence.Option(menu), interrupt: true),
        { Mode: TeamMode.Menu } => true,
        _ => _textBoxes.RepeatPage(),
    };

    // Two Pokémon change places under a still cursor and a menu closes without moving it: the mode tells (plan core/st-53, D2).
    private string? Started(TeamScreenView? previous, TeamScreenView view)
    {
        // One that appears writing something, as after giving an item, says the entry once choosing comes back.
        if (previous is null)
        {
            return view switch
            {
                { Mode: TeamMode.Other } => null,
                { Mode: TeamMode.Choosing, Question: { } question } => _sentence.AskedEntry(question, view),
                _ => _sentence.Entry(view),
            };
        }

        return view.Mode switch
        {
            TeamMode.Menu => InMenu(previous.Menu, view),
            TeamMode.Moving when previous.Mode != TeamMode.Moving =>
                view.Question is { } question ? _sentence.Question(question) : null,
            TeamMode.Moving => previous.Cursor == view.Cursor ? null : _sentence.Entry(view),
            TeamMode.Choosing => previous.Mode == TeamMode.Choosing && previous.Cursor == view.Cursor ? null : _sentence.Entry(view),
            _ => null,
        };
    }

    private string? InMenu(ListView? previous, TeamScreenView view)
    {
        if (view is not { Menu: { } menu, Question: { } question })
        {
            return null;
        }

        if (previous is null || previous.WindowAddress != menu.WindowAddress)
        {
            return _sentence.Asked(question, menu);
        }

        var pressedPastAnEnd = !view.MenuWraps && PressPastAnEnd.In(_presses.Latest, menu);
        return previous.Selected != menu.Selected || pressedPastAnEnd ? _sentence.Option(menu) : null;
    }
}
