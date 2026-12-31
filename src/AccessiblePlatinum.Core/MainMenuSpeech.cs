namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of the main menu or New Game's warning, interrupting, when it appears, when the selection
/// moves and when a press goes past an end; stops it when the menu goes; says it again when asked. Keeps the last
/// thing it saw that wasn't between the two.
/// </summary>
internal sealed class MainMenuSpeech : IScreenSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly NewPresses _presses;
    private readonly MainMenuSentence _sentence;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private MainMenuView? _view;

    public MainMenuSpeech(IMemory memory, AddressTable addresses, NewPresses presses, MainMenuSentence sentence, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _presses = presses;
        _sentence = sentence;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    public bool OnScreen => _view is not null;

    public bool AfterFrame()
    {
        var view = MainMenuScreen.Find(_memory, _addresses);
        if (view is { Phase: MainMenuPhase.Between })
        {
            return true;
        }

        var previous = _view;
        _view = view;
        _stop.See(view is not null);
        if (view is null)
        {
            return true;
        }

        // Options are told by which one they are: one that appears above isn't a move.
        var changed = previous is null || previous.Phase != view.Phase
            || (view.Phase == MainMenuPhase.Option && (previous.Option != view.Option || PressPastAnEnd.In(_presses.Latest, up: view.Position == 1, down: view.Position == view.Count)));
        return !changed || Say(view);
    }

    public bool Repeat() => _view is null || Say(_view);

    private bool Say(MainMenuView view) =>
        _speech.Speak(view.Phase == MainMenuPhase.Warning ? _sentence.Warning() : _sentence.Option(view), interrupt: true);
}
