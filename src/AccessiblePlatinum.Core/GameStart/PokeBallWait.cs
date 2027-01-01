namespace AccessiblePlatinum.Core;

/// <summary>
/// While the game waits for a touch on the Poké Ball: the prompt that names the
/// touch key, and the touch the player asks for. Keeps whether the last frame waited.
/// </summary>
internal sealed class PokeBallWait
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly ITouchScreen _touchScreen;
    private readonly string _touchKey;
    private readonly string _language;
    private bool _waited;
    private bool _waiting;

    public PokeBallWait(IMemory memory, AddressTable addresses, ISpeech speech, ITouchScreen touchScreen, string touchKey, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _touchScreen = touchScreen;
        _touchKey = touchKey;
        _language = language;
    }

    /// <summary>
    /// Looks at the game after a frame; true when the wait has just ended. Memory
    /// that can't be read counts as no wait: nothing is said in a frame.
    /// </summary>
    public bool Ended()
    {
        _waiting = RowanBall.Read(_memory, _addresses) == TouchWait.Waiting;
        return _waited && !_waiting;
    }

    /// <summary>
    /// After <see cref="Ended"/> and what else the frame said: the prompt, without
    /// interrupting, when the wait begins. False when it couldn't be spoken.
    /// </summary>
    public bool AfterFrame()
    {
        var began = _waiting && !_waited;
        _waited = _waiting;
        return !began || SayPrompt();
    }

    /// <summary>The prompt, without interrupting, if the game waits now (plan core/st-10, D3). False when it couldn't be spoken.</summary>
    public bool Repeat() => RowanBall.Read(_memory, _addresses) != TouchWait.Waiting || SayPrompt();

    /// <summary>
    /// Touches the ball once, saying nothing, if the game waits now; otherwise says
    /// why nothing was touched, interrupting. False when that couldn't be spoken.
    /// </summary>
    public bool Touch()
    {
        switch (RowanBall.Read(_memory, _addresses))
        {
            case TouchWait.Waiting:
                _touchScreen.Touch(RowanBall.X, RowanBall.Y);
                return true;
            case TouchWait.Unknown:
                return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
            default:
                return Say(Messages.Text(MessageId.NothingToTouch, _language));
        }
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);

    private bool SayPrompt() => _speech.Speak(Prompts.Text(PromptId.TouchBall, _language, _touchKey), interrupt: false);
}
