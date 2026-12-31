namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the Bag's pocket and selected entry when its list appears, and the entry alone each time
/// the selection moves or the player presses past either end; stops it when the list goes, which
/// is when the player changes pocket, chooses, moves an item or closes the Bag. T says the
/// description of the selected entry, and N the Poffins in the Bag that shows them. Keeps the Bag it saw
/// in the last frame (plan core/st-27, section 2; plan core/st-86).
/// </summary>
internal sealed class BagSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly NewPresses _presses;
    private readonly BagSentence _sentence;
    private readonly ItemWords _words;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private BagView? _view;
    private bool _sayPocket = true;

    public BagSpeech(IMemory memory, AddressTable addresses, NewPresses presses, ItemWords words, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _presses = presses;
        _sentence = new BagSentence(language);
        _words = words;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the Bag was on screen in the last frame, with its list or not.</summary>
    public bool IsOpen => _view is not null;

    /// <summary>Whether the Bag's list was on screen in the last frame.</summary>
    public bool OnScreen => _view?.List is not null;

    /// <summary>Looks at the game after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = BagScreen.Find(_memory, _addresses);
        // Without the Bag, or while it changes pocket, the pocket is what the next list starts with.
        if (view is null || view.ChangingPocket)
        {
            _sayPocket = true;
        }

        var previous = _view?.List;
        _view = view;
        var list = view?.List;
        _stop.See(list is not null);
        if (list is null)
        {
            return true;
        }

        if (_sayPocket)
        {
            _sayPocket = false;
            return _speech.Speak(_sentence.Opening(list), interrupt: true);
        }

        // A list with none before: the way back from an item's menu, a message or moving an item.
        if (previous is null || list.Selected != previous.Selected)
        {
            return _speech.Speak(_sentence.Entry(list), interrupt: true);
        }

        var pastTheEnd = PressPastAnEnd.In(_presses.Latest, up: list.SelectedIsFirst, down: list.ClosesTheBag);
        return !pastTheEnd || _speech.Speak(_sentence.Entry(list), interrupt: true);
    }

    /// <summary>Says the description of the selected entry, interrupting. False when it couldn't be spoken; with no list, says nothing.</summary>
    public bool Repeat()
    {
        if (_view?.List is not { } list)
        {
            return true;
        }

        var text = (list.ClosesTheBag ? _words.CloseBagDescription() : _words.Description(list.Item)) ?? Messages.Text(MessageId.MemoryUnreadable, _language);
        return _speech.Speak(text, interrupt: true);
    }

    /// <summary>Says how many Poffins the player has, interrupting. False when it couldn't be spoken; in a Bag that doesn't show them, says nothing.</summary>
    public bool Poffins()
    {
        if (_view is not { ShowsPoffins: true } view)
        {
            return true;
        }

        var text = view.SavedGame.ReadPoffinCount() is { } count
            ? _sentence.Poffins(count)
            : Messages.Text(MessageId.MemoryUnreadable, _language);
        return _speech.Speak(text, interrupt: true);
    }
}
