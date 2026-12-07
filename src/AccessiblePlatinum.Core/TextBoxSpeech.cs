namespace AccessiblePlatinum.Core;

/// <summary>
/// Says each page of a text box as the game starts it, once, and whether it
/// interrupts what is being said; says the page on screen again when asked.
/// Keeps what it saw in the last frame.
/// </summary>
internal sealed class TextBoxSpeech
{
    // gSystem.pressedKeys (pret/pokeplatinum, include/system.h): A is bit 0, B is bit 1.
    private const ushort ButtonA = 1;
    private const ushort ButtonB = 2;
    private const int ButtonsSize = 2;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly SlotHistory[] _slots = new SlotHistory[TextPrinters.SlotCount];
    private readonly PageOnScreen _pageOnScreen = new();

    private ushort _previousButtons;
    private bool _previousWriting;
    private bool _wentOn;

    public TextBoxSpeech(IMemory memory, AddressTable addresses, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        for (var i = 0; i < _slots.Length; i++)
        {
            _slots[i] = new SlotHistory();
        }
    }

    /// <summary>Looks at the game after a frame and says the pages that started. False when one couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var buttons = ReadButtons();
        var pressedNow = (ushort)((buttons & ~_previousButtons) & (ButtonA | ButtonB));
        _previousButtons = buttons;

        // A press that finds nothing being written goes on; one that finds a page being written hurries it.
        if (pressedNow != 0 && !_previousWriting)
        {
            _wentOn = true;
        }

        var spoken = true;
        var writing = false;
        for (var slot = 0; slot < _slots.Length; slot++)
        {
            var view = TextPrinters.Read(_memory, _addresses, slot);
            var history = _slots[slot];
            if (view is null)
            {
                history.Forget();
                _pageOnScreen.PrinterGone(slot, _memory);
                continue;
            }

            if (view.Waiting)
            {
                continue;
            }

            writing = true;
            spoken &= SayIfNewPage(slot, history, view);
        }

        _previousWriting = writing;
        return spoken;
    }

    /// <summary>Says the page on screen again, interrupting. False when it couldn't be spoken; with no page, says nothing.</summary>
    public bool RepeatPage() => _pageOnScreen.Text is not { } text || _speech.Speak(text, interrupt: true);

    private bool SayIfNewPage(int slot, SlotHistory history, TextPrinterView view)
    {
        var page = GamePage.Holding(view.Characters, view.NextIndex);
        var isNew = history.IsNewPage(view.TextAddress, page.Start, view.NextIndex);
        history.Remember(view.TextAddress, page.Start, view.NextIndex);
        if (!isNew)
        {
            return true;
        }

        // What follows the text's last stop isn't a page: the page before stays on screen.
        if (page.Start >= view.Characters.Length)
        {
            return true;
        }

        var text = GameText.Speech(view.Characters, page.Start, page.End);
        var place = TextBoxPlace.Read(_memory, view.WindowAddress);
        if (text.Length == 0)
        {
            // Nothing was heard, so there is nothing to repeat either.
            _pageOnScreen.Started(slot, null, place);
            return true;
        }

        _pageOnScreen.Started(slot, text, place);

        var interrupt = _wentOn;
        _wentOn = false;
        return _speech.Speak(text, interrupt);
    }

    private ushort ReadButtons()
    {
        var bytes = new byte[ButtonsSize];
        return _memory.TryReadBytes(_addresses.PressedButtons, bytes)
            ? (ushort)(bytes[0] | (bytes[1] << 8))
            : _previousButtons;
    }

    /// <summary>What a slot showed in the last frames: whether it held a text printer, and where its last writing frame was.</summary>
    private sealed class SlotHistory
    {
        private bool _hasWriting;
        private uint _textAddress;
        private int _pageStart;
        private int _nextIndex;

        public void Forget()
        {
            _hasWriting = false;
        }

        /// <summary>
        /// A page is new when the slot was free before, or since its last writing
        /// frame the text, the page or the pointer's place went somewhere else. A
        /// waiting frame remembers nothing: its pointer is already at the next page.
        /// </summary>
        public bool IsNewPage(uint textAddress, int pageStart, int nextIndex) =>
            !_hasWriting || textAddress != _textAddress || pageStart != _pageStart || nextIndex < _nextIndex;

        public void Remember(uint textAddress, int pageStart, int nextIndex)
        {
            _hasWriting = true;
            _textAddress = textAddress;
            _pageStart = pageStart;
            _nextIndex = nextIndex;
        }
    }
}
