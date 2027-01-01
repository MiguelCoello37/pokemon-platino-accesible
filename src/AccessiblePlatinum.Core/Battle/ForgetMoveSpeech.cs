namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the forget-move screen: the selected move of the list and its new option, the whole sheet, the sheet's
/// buttons, the warning of an HM move, and its data one by one with J, K and L; stops it when the screen closes.
/// Keeps what it last saw shown.
/// </summary>
internal sealed class ForgetMoveSpeech : IGoesThrough
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ForgetMoveSentence _sentence;
    private readonly ForgetMoveWords _screenWords;
    private readonly MoveWords _moveWords;
    private readonly ISpeech _speech;
    // Given only what this screen said: before that there is nothing of its own to stop, and it doesn't cut the question above.
    private readonly StopWhenGone _stop;
    private readonly string _language;
    private readonly DataCursor _data = new();

    // The last frame that showed the list or a sheet; a change between them shows neither.
    private ForgetMoveView? _shown;
    private bool _refusing;

    public ForgetMoveSpeech(IMemory memory, AddressTable addresses, ForgetMoveSentence sentence, ForgetMoveWords screenWords,
        MoveWords moveWords, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _screenWords = screenWords;
        _moveWords = moveWords;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the list or a sheet has been shown since the screen opened: it stays through the frames between them, which show neither.</summary>
    public bool OnScreen => _shown is not null;

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = ForgetMoveScreen.Find(_memory, _addresses);
        if (view is null || view.Closing)
        {
            Forget();
            return true;
        }

        var refused = view.Refusing && !_refusing;
        _refusing = view.Refusing;
        if (refused)
        {
            return Say(_screenWords.HmWarning(), interrupt: true);
        }

        if (view.Shown == ForgetMoveShown.Neither)
        {
            return true;
        }

        var previous = _shown;
        _shown = view;
        return view.Shown == ForgetMoveShown.List ? SayList(view, previous) : SaySheet(view, previous);
    }

    /// <summary>J, K or L: on a sheet says a datum of it, interrupting, false when it couldn't be spoken; on the list they aren't this screen's.</summary>
    public bool? Press(Direction direction) => _shown is { Shown: ForgetMoveShown.Sheet } sheet
        ? Say(_sentence.SheetData(sheet.Moves[sheet.Slot]) is { } data ? _data.Move(direction, data) : null, interrupt: true)
        : null;

    private bool SayList(ForgetMoveView view, ForgetMoveView? previous)
    {
        var appeared = previous?.Shown != ForgetMoveShown.List;
        if (view.Option is not { } option || (!appeared && option == previous!.Option))
        {
            return true;
        }

        if (option == ForgetMoveView.ContestPosition)
        {
            return true;
        }

        var words = option == ForgetMoveView.GoBackPosition ? _moveWords.GoBack() : _sentence.Option(view.Moves[option]);
        // The first option of the screen doesn't cut the question, whether it appears with the screen or with the cursor.
        return Say(words, interrupt: _stop.WasThere);
    }

    private bool SaySheet(ForgetMoveView view, ForgetMoveView? previous)
    {
        if (previous?.Shown != ForgetMoveShown.Sheet || previous.Slot != view.Slot)
        {
            _data.Reset();
            return Say(_sentence.Sheet(view.Moves[view.Slot]), interrupt: true);
        }

        if (view.Option == previous.Option)
        {
            return true;
        }

        return view.Option switch
        {
            ForgetMoveView.SheetConfirmPosition => Say(_screenWords.Confirm(view.Moves[view.Slot].IsNew), interrupt: true),
            ForgetMoveView.SheetGoBackPosition => Say(_moveWords.GoBack(), interrupt: true),
            _ => true,
        };
    }

    private void Forget()
    {
        _stop.See(false);
        _shown = null;
        _refusing = false;
    }

    private bool Say(string? words, bool interrupt)
    {
        _stop.See(true);
        return _speech.Speak(words ?? Messages.Text(MessageId.MemoryUnreadable, _language), interrupt);
    }
}
