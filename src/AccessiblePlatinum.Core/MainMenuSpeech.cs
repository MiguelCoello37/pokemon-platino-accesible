namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of the main menu or New Game's warning, interrupting, when it appears, when the selection
/// moves and when a press goes past an end; stops it when the menu goes; says it again when asked. Keeps the last
/// thing it saw that wasn't between the two.
/// </summary>
internal sealed class MainMenuSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly MainMenuSentence _sentence;
    private readonly ISpeech _speech;
    private MainMenuView? _view;

    public MainMenuSpeech(IMemory memory, AddressTable addresses, MainMenuSentence sentence, ISpeech speech)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
    }

    public bool OnScreen => _view is not null;

    public bool AfterFrame(Buttons pressed)
    {
        var view = MainMenuScreen.Find(_memory, _addresses);
        if (view is { Phase: MainMenuPhase.Between })
        {
            return true;
        }

        var previous = _view;
        _view = view;
        if (view is null)
        {
            if (previous is not null)
            {
                _speech.Silence();
            }

            return true;
        }

        // Options are told by which one they are: one that appears above isn't a move.
        var changed = previous is null || previous.Phase != view.Phase
            || (view.Phase == MainMenuPhase.Option && (previous.Option != view.Option || PressedPastAnEnd(view.Position, view.Count, pressed)));
        return !changed || Say(view);
    }

    public bool Repeat() => _view is null || Say(_view);

    private static bool PressedPastAnEnd(int position, int count, Buttons pressed) =>
        ((pressed & Buttons.Up) != 0 && position == 1) || ((pressed & Buttons.Down) != 0 && position == count);

    private bool Say(MainMenuView view) =>
        _speech.Speak(view.Phase == MainMenuPhase.Warning ? _sentence.Warning() : _sentence.Option(view), interrupt: true);
}
