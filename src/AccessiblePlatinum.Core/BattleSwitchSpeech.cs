namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the battle's switch screen: its question and the selected Pokémon when it appears, the Pokémon the cursor
/// moves to, the buttons of the chosen Pokémon's menu, and the Pokémon again when the list comes back; stops when
/// the screen closes. The messages are the text boxes'. Keeps what it last saw shown.
/// </summary>
internal sealed class BattleSwitchSpeech : ISaysAgain
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly BattleSwitchSentence _sentence;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ISpeech _speech;
    // Given only what this screen said: one that closes before saying anything has nothing of its own to stop.
    private readonly StopWhenGone _stop;

    // The last frame that showed the list, the menu or a message; the frames between them show neither.
    private BattleSwitchView? _shown;

    // The last frame, whatever it showed: what the player asks to hear again.
    private BattleSwitchView? _latest;

    public BattleSwitchSpeech(IMemory memory, AddressTable addresses, BattleSwitchSentence sentence, TextBoxSpeech textBoxes, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _textBoxes = textBoxes;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    // The question was said with the cursor hidden: the first entry waits behind it instead of cutting it.
    private bool _entryFollowsQuestion;

    /// <summary>The list, the menu or a message is shown, so T says it; between them it is the others' turn.</summary>
    public bool OnScreen => _latest is { Shown: not BattleSwitchShown.Neither };

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = BattleSwitchScreen.Find(_memory, _addresses);
        if (view is null || view.Closing)
        {
            Forget();
            return true;
        }

        if (view.Shown == BattleSwitchShown.Unreadable)
        {
            return true;
        }

        _latest = view;
        if (view.Shown == BattleSwitchShown.Neither)
        {
            // Another screen over the menu (the Pokémon's data or moves): its button is said again when the menu is back.
            if (_shown?.Shown == BattleSwitchShown.Menu)
            {
                _shown = new BattleSwitchView(BattleSwitchShown.Menu, false, null, []);
            }

            return true;
        }

        var previous = _shown;
        _shown = view;
        return view.Shown switch
        {
            BattleSwitchShown.List => SayList(view, previous),
            BattleSwitchShown.Menu => SayMenu(view, previous),
            _ => true,
        };
    }

    /// <summary>The player asked to hear it again: the entry, the button or, over a message, its page. False when it couldn't be spoken.</summary>
    public bool? Repeat() => _latest?.Shown switch
    {
        BattleSwitchShown.List when _latest.Cursor is { } position => Say(_sentence.Entry(_latest, position), interrupt: true),
        BattleSwitchShown.Menu when _latest.Cursor is { } position => Say(_sentence.Button(position), interrupt: true),
        BattleSwitchShown.Message => _textBoxes.RepeatPage(),
        _ => true,
    };

    private bool SayList(BattleSwitchView view, BattleSwitchView? previous)
    {
        var spoken = true;
        if (previous is null)
        {
            // The first thing of the screen goes after the question without cutting it, and so does the entry.
            spoken = Say(_sentence.Question(), interrupt: false);
            _entryFollowsQuestion = view.Cursor is null;
            return view.Cursor is { } first ? spoken & Say(_sentence.Entry(view, first), interrupt: false) : spoken;
        }

        if (view.Cursor is not { } position || (previous.Shown == BattleSwitchShown.List && previous.Cursor == position))
        {
            return true;
        }

        var interrupt = !_entryFollowsQuestion;
        _entryFollowsQuestion = false;
        return Say(_sentence.Entry(view, position), interrupt);
    }

    private bool SayMenu(BattleSwitchView view, BattleSwitchView? previous)
    {
        if (view.Cursor is not { } position || (previous?.Shown == BattleSwitchShown.Menu && previous.Cursor == position))
        {
            return true;
        }

        return Say(_sentence.Button(position), interrupt: true);
    }

    private void Forget()
    {
        _stop.See(false);

        _shown = null;
        _latest = null;
        _entryFollowsQuestion = false;
    }

    private bool Say(string words, bool interrupt)
    {
        _stop.See(true);
        return _speech.Speak(words, interrupt);
    }
}
