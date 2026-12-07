namespace AccessiblePlatinum.Core;

/// <summary>
/// The prompt for the touch key while the game waits for a touch on the Poké Ball,
/// and the touch the player asks for. Keeps whether the last frame waited.
/// </summary>
internal sealed class TouchSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly ITouchScreen _touchScreen;
    private readonly string _language;

    public TouchSpeech(IMemory memory, AddressTable addresses, ISpeech speech, ITouchScreen touchScreen, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _touchScreen = touchScreen;
        _language = language;
    }

    /// <summary>Whether the game waited for the touch in the last frame.</summary>
    public bool Waited { get; private set; }

    /// <summary>Whether the game waits for the touch now.</summary>
    public bool IsWaiting => RowanBall.IsWaiting(_memory, _addresses);

    /// <summary>
    /// After a frame, given whether the game waits in it: says the prompt, without
    /// interrupting, when the wait begins. False when it couldn't be spoken.
    /// </summary>
    public bool AfterFrame(bool waiting)
    {
        var began = waiting && !Waited;
        Waited = waiting;
        return !began || SayPrompt();
    }

    /// <summary>Says the prompt, without interrupting, if the game waits now (plan core/st-10, D3). False when it couldn't be spoken.</summary>
    public bool Repeat() => !IsWaiting || SayPrompt();

    /// <summary>
    /// Touches the ball once, saying nothing, if the game waits now; otherwise says
    /// there is nothing to touch, interrupting. False when that couldn't be spoken.
    /// </summary>
    public bool Touch()
    {
        if (!IsWaiting)
        {
            return _speech.Speak(Messages.Text(MessageId.NothingToTouch, _language), interrupt: true);
        }

        _touchScreen.Touch(RowanBall.X, RowanBall.Y);
        return true;
    }

    private bool SayPrompt() =>
        _speech.Speak(Messages.Text(MessageId.PromptTouchBall, _language, ShortcutLetters.TouchScreen), interrupt: false);
}
