namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the Bag's pocket and selected entry when its list appears, and the entry alone each time
/// the selection moves or the player presses past either end; stops it when the list goes, which
/// is when the player changes pocket, chooses, moves an item or closes the Bag. T says the
/// description of the selected entry. Keeps the list it saw in the last frame (plan core/st-27, section 2).
/// </summary>
internal sealed class BagSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly BagSentence _sentence;
    private readonly ItemWords _words;
    private readonly ISpeech _speech;
    private readonly string _language;
    private BagList? _list;
    private bool _sayPocket = true;

    public BagSpeech(IMemory memory, AddressTable addresses, ItemWords words, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = new BagSentence(language);
        _words = words;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether the Bag's list was on screen in the last frame.</summary>
    public bool OnScreen => _list is not null;

    /// <summary>Looks at the game after a frame, given the buttons that went down in it. False when it couldn't be spoken.</summary>
    public bool AfterFrame(Buttons pressed)
    {
        var view = BagScreen.Find(_memory, _addresses);
        // Without the Bag, or while it changes pocket, the pocket is what the next list starts with.
        if (view is null || view.ChangingPocket)
        {
            _sayPocket = true;
        }

        var previous = _list;
        _list = view?.List;
        if (_list is null)
        {
            if (previous is not null)
            {
                _speech.Silence();
            }
            return true;
        }

        if (_sayPocket)
        {
            _sayPocket = false;
            return _speech.Speak(_sentence.Opening(_list), interrupt: true);
        }

        // A list with none before: the way back from an item's menu, a message or moving an item.
        if (previous is null || _list.Selected != previous.Selected)
        {
            return _speech.Speak(_sentence.Entry(_list), interrupt: true);
        }

        var pastTheEnd = ((pressed & Buttons.Up) != 0 && _list.SelectedIsFirst)
            || ((pressed & Buttons.Down) != 0 && _list.ClosesTheBag);
        return !pastTheEnd || _speech.Speak(_sentence.Entry(_list), interrupt: true);
    }

    /// <summary>Says the description of the selected entry, interrupting. False when it couldn't be spoken; with no list, says nothing.</summary>
    public bool Repeat()
    {
        if (_list is null)
        {
            return true;
        }

        var text = (_list.ClosesTheBag ? _words.CloseBagDescription() : _words.Description(_list.Item)) ?? Messages.Text(MessageId.MemoryUnreadable, _language);
        return _speech.Speak(text, interrupt: true);
    }
}
