namespace AccessiblePlatinum.Core;

/// <summary>Says "Pulsa Start" when the title screen starts asking for it, stops it when it stops, and says it again when asked.</summary>
internal sealed class TitleScreenSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly string _language;

    public TitleScreenSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
    }

    /// <summary>Whether the title screen was asking for Start in the last frame.</summary>
    public bool OnScreen { get; private set; }

    public bool AfterFrame()
    {
        var was = OnScreen;
        OnScreen = TitleScreen.IsAsking(_memory, _addresses);
        _stop.See(OnScreen);

        // Nothing but the tool's own message can be before it, so it doesn't cut it (plan core/st-13, D2).
        return was || !OnScreen || Say(interrupt: false);
    }

    public bool Repeat() => !OnScreen || Say(interrupt: true);

    private bool Say(bool interrupt) => _speech.Speak(Messages.Text(MessageId.PressStart, _language), interrupt);
}
