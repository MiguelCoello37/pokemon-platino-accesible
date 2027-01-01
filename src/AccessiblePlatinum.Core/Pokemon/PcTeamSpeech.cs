using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the PC's team window: the selected entry when the window appears and when the cursor moves, interrupting;
/// it stops when the window goes, and T says the entry again (ST-68). The game fills the preview of the selected
/// Pokémon in two steps after the cursor moves (traced on 2026-12-19: the item and species first, the level, gender
/// and name a frame later), so an entry is said once its sentence is the same in two frames in a row.
/// </summary>
internal sealed class PcTeamSpeech : ISaysAgain
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly PcTeamSentence _sentence;
    private readonly PcMenuSpeech _menu;
    private readonly Func<bool> _isCovered;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private PcTeamWindowView? _view;
    private (int Position, string Sentence)? _seen;
    private int? _spokenPosition;

    /// <param name="isCovered">Whether a Bag is open over the PC, which leaves its team window under it, still read (plan core/st-86, D4).</param>
    public PcTeamSpeech(IMemory memory, AddressTable addresses, PcTeamSentence sentence, PcMenuSpeech menu, ISpeech speech, Func<bool> isCovered)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _menu = menu;
        _isCovered = isCovered;
        _speech = speech;
        _stop = new StopWhenGone(speech);
    }

    /// <summary>Whether the team window was on screen in the last frame, with nothing over it.</summary>
    public bool OnScreen => _view is not null && !_isCovered();

    /// <summary>Looks at the game after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        _view = PcScreen.Find(_memory, _addresses);
        var menuSpoken = _menu.AfterFrame(_view);
        _stop.See(_view is not null);
        if (_view is null)
        {
            _seen = null;
            _spokenPosition = null;
            return menuSpoken;
        }

        // While a menu or one of its messages is up the window says nothing; the frame they go it says its entry again,
        // which is another Pokémon after a store or a release (plan core/st-70, D4).
        if (_menu.OnScreen)
        {
            _seen = null;
            _spokenPosition = null;
            return menuSpoken;
        }

        var now = (_view.Position, Sentence: _sentence.Entry(_view));
        var settled = _seen == now;
        _seen = now;
        if (!settled || _spokenPosition == now.Position)
        {
            return true;
        }

        _spokenPosition = now.Position;
        return _speech.Speak(now.Sentence, interrupt: true);
    }

    /// <summary>Says again the selected entry, interrupting; with no window, nothing. False when it couldn't be spoken.</summary>
    public bool? Repeat() =>
        _view is null || (_menu.OnScreen ? _menu.Repeat() : _speech.Speak(_sentence.Entry(_view), interrupt: true));
}
