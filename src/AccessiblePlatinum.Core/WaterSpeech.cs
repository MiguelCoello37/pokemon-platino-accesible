namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the button and the level once the water of the Pastoria Gym stops, without interrupting (ST-78, criterion 3).
/// The saved game's byte changes as the water starts to move, and the task that moves it ends when the water stops
/// (plan core/st-78, D5).
/// </summary>
internal sealed class WaterSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private WaterLevel? _level;
    private GymButton? _pressed;

    public WaterSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether a press was seen and its water hasn't stopped yet.</summary>
    public bool Moving => _pressed is not null;

    /// <summary>False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        if (!Overworld.TryRead(_memory, _addresses, out var view) || view is null
            || !PastoriaGym.TryReadWater(view, out var read) || read is not { } level)
        {
            _level = null;
            _pressed = null;
            return true;
        }

        var before = _level;
        _level = level;
        // Only a press moves the water under a running task: a loaded state changes the level with none.
        if (before is { } last && last != level && view.Busy
            && PastoriaGym.ButtonAt(view, view.Player) is { } button && button.Colour == level)
        {
            _pressed = button;
        }

        // A state loaded while the water moves leaves another level: the press is gone with it.
        if (_pressed is not null && _pressed.Colour != level)
        {
            _pressed = null;
        }

        if (_pressed is null || view.Busy)
        {
            return true;
        }

        var sentence = Messages.Text(MessageId.Joined, _language, Messages.Text(_pressed.ColourName, _language), Messages.Text(_pressed.LevelName, _language));
        _pressed = null;
        return _speech.Speak(sentence, interrupt: false);
    }
}
