namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the battle's Bag: the selected button of its first screen, a pocket with its items and the selected entry, the
/// page when it changes, an item's sheet and the button it moves to; stops when the Bag closes. The game's message over the
/// sheet is the text boxes'. Keeps what it last saw shown.
/// </summary>
internal sealed class BattleBagSpeech : ISaysAgain
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly BattleBagSentence _sentence;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ISpeech _speech;
    // Given only what this screen said: one that closes before saying anything has nothing of its own to stop.
    private readonly StopWhenGone _stop;

    // The last frame that showed one of the three screens or the message; the frames between them show neither.
    private BattleBagView? _shown;

    // The last frame, whatever it showed: what the player asks to hear again.
    private BattleBagView? _latest;

    // Whether the sheet on screen was opened with the button of the item used last: its way back leads to the item's pocket.
    private bool _sheetFromLastUsed;

    public BattleBagSpeech(IMemory memory, AddressTable addresses, BattleBagSentence sentence, TextBoxSpeech textBoxes, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _textBoxes = textBoxes;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    /// <summary>One of the screens or its message is shown, so T says it; between them it is the others' turn.</summary>
    public bool OnScreen => _latest is { Shown: not BattleBagShown.Neither };

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = BattleBagScreen.Find(_memory, _addresses);
        if (view is null || view.Closing)
        {
            Forget();
            return true;
        }

        if (view.Shown == BattleBagShown.Unreadable)
        {
            return true;
        }

        _latest = view;
        if (view.Shown == BattleBagShown.Neither)
        {
            return true;
        }

        var previous = _shown;
        _shown = view;
        return view.Shown switch
        {
            BattleBagShown.First => SayFirst(view, previous),
            BattleBagShown.Pocket => SayPocket(view, previous),
            BattleBagShown.Sheet => SaySheet(view, previous),
            _ => true,
        };
    }

    /// <summary>The player asked to hear it again: the button or the entry, or over a message its page. False when it couldn't be spoken.</summary>
    public bool? Repeat() => _latest switch
    {
        { Shown: BattleBagShown.First, Cursor: { } position } => Say(_sentence.FirstButton(_latest.LastUsedItem, position)),
        { Shown: BattleBagShown.Pocket, Cursor: { } position } => Say(_sentence.PocketEntry(_latest, position)),
        { Shown: BattleBagShown.Sheet, Cursor: { } position } => Say(_sentence.SheetButton(position)),
        { Shown: BattleBagShown.Message } => _textBoxes.RepeatPage(),
        _ => true,
    };

    private bool SayFirst(BattleBagView view, BattleBagView? previous)
    {
        if (view.Cursor is not { } position || (previous?.Shown == BattleBagShown.First && previous.Cursor == position))
        {
            return true;
        }

        return Say(_sentence.FirstButton(view.LastUsedItem, position));
    }

    private bool SayPocket(BattleBagView view, BattleBagView? previous)
    {
        var comesBackFromSheet = previous?.Shown == BattleBagShown.Sheet && !_sheetFromLastUsed;
        if (previous is { Shown: BattleBagShown.Pocket } && previous.Pocket == view.Pocket)
        {
            // The cursor stays on the page button, so the page is all there is to say.
            if (previous.Page != view.Page)
            {
                return Say(_sentence.Page(view.Page, view.LastPage));
            }

            return view.Cursor is { } position && previous.Cursor != position ? Say(_sentence.PocketEntry(view, position)) : true;
        }

        _sheetFromLastUsed = false;
        if (comesBackFromSheet)
        {
            return view.Cursor is { } position ? Say(_sentence.PocketEntry(view, position)) : true;
        }

        return Say(_sentence.Opening(view, view.Cursor));
    }

    private bool SaySheet(BattleBagView view, BattleBagView? previous)
    {
        if (previous is { Shown: BattleBagShown.Sheet or BattleBagShown.Message })
        {
            // A message over the sheet, or a press that moves the cursor: only the button.
            return view.Cursor is { } position && (previous.Shown == BattleBagShown.Message || previous.Cursor != position)
                ? Say(_sentence.SheetButton(position))
                : true;
        }

        _sheetFromLastUsed = previous?.Shown == BattleBagShown.First;
        return Say(_sentence.Sheet(view.SheetItem, view.Cursor));
    }

    private void Forget()
    {
        _stop.See(false);

        _shown = null;
        _latest = null;
        _sheetFromLastUsed = false;
    }

    private bool Say(string words)
    {
        _stop.See(true);
        return _speech.Speak(words, interrupt: true);
    }
}
