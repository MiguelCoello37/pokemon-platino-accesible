namespace AccessiblePlatinum.Core;

/// <summary>
/// Says a shop's list of items on sale: the money and the selected entry when it is opened, the entry alone on the
/// way back from buying, each time the selection moves or the player presses past either end; stops it when the
/// list goes. T says the description of the selected item and N the money. Keeps the shop it saw in the last frame
/// (plan core/st-48, section 2).
/// </summary>
internal sealed class ShopSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ShopSentence _sentence;
    private readonly ItemWords _words;
    private readonly ISpeech _speech;
    private readonly string _language;
    private ShopView? _shop;

    public ShopSpeech(IMemory memory, AddressTable addresses, ShopSentence sentence, ItemWords words, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _words = words;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether the list of items on sale was on screen in the last frame.</summary>
    public bool OnScreen => _shop?.OnSale is not null;

    /// <summary>Looks at the game after a frame, given the buttons that went down in it. False when it couldn't be spoken.</summary>
    public bool AfterFrame(Buttons pressed)
    {
        var previous = _shop;
        _shop = ShopScreen.Find(_memory, _addresses);
        if (_shop?.OnSale is not { } onSale)
        {
            if (previous?.OnSale is not null)
            {
                _speech.Silence();
            }
            return true;
        }

        if (previous?.OnSale is not { } before)
        {
            var text = previous is { IsBuying: true } ? _sentence.Entry(onSale) : _sentence.Opening(_shop.Money, onSale);
            return _speech.Speak(text, interrupt: true);
        }

        var moved = onSale.List.Selected != before.List.Selected;
        var pastTheEnd = ((pressed & Buttons.Up) != 0 && onSale.List.IsAtEdge(Buttons.Up))
            || ((pressed & Buttons.Down) != 0 && onSale.List.IsAtEdge(Buttons.Down));
        return !(moved || pastTheEnd) || _speech.Speak(_sentence.Entry(onSale), interrupt: true);
    }

    /// <summary>
    /// Says the description of the selected item, interrupting; nothing on the entry that leaves, or with no list.
    /// False when it couldn't be spoken.
    /// </summary>
    public bool Repeat() => _shop?.OnSale?.Item is not { } item
        || _speech.Speak(_words.Description(item) ?? Messages.Text(MessageId.MemoryUnreadable, _language), interrupt: true);

    /// <summary>Says the money with the list on screen, interrupting. False when it couldn't be spoken; without it, says nothing.</summary>
    public bool Money() => _shop is not { OnSale: not null } shop
        || _speech.Speak(_sentence.Money(shop.Money), interrupt: true);
}
