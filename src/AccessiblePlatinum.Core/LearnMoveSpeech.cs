using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the page to choose a move to forget: its selected entry when it appears and as the selection moves, the
/// title too when the page changes, and the warning of an HM move while it is on; stops it when the page closes (ST-85).
/// </summary>
internal sealed class LearnMoveSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly LearnMoveSentence _sentence;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly DataCursor _data = new();
    private LearnMoveView? _previous;
    private string? _warning;

    public LearnMoveSpeech(IMemory memory, AddressTable addresses, LearnMoveSentence sentence, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _sentence = sentence;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether the page was on screen in the last frame.</summary>
    public bool OnScreen => _previous is not null;

    /// <summary>Looks at the game after a frame. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var view = LearnMoveScreen.Find(_memory, _addresses);
        var previous = _previous;
        _previous = view;
        if (view is null)
        {
            if (previous is not null)
            {
                _speech.Silence();
            }

            _warning = null;
            return true;
        }

        if (previous is null)
        {
            _data.Reset();
            return Say(_sentence.Entry(view)?.Whole);
        }

        if (view.Page != previous.Page)
        {
            _data.Reset();
            return Say(_sentence.Titled(view));
        }

        if (view.Cursor != previous.Cursor)
        {
            _data.Reset();
            return Say(_sentence.Entry(view)?.Whole);
        }

        if (Same(view.LastText, previous.LastText))
        {
            return true;
        }

        var warned = _warning;
        _warning = WarningIn(view.LastText);
        if (_warning == warned)
        {
            return true;
        }

        return Say(_warning ?? _sentence.Entry(view)?.Whole);
    }

    /// <summary>Says the warning while it is on, otherwise the selected entry, interrupting. False when it couldn't be spoken.</summary>
    public bool Repeat() => _previous is null || Say(_warning ?? _sentence.Entry(_previous)?.Whole);

    /// <summary>J, K or L: says a datum of the selected entry, interrupting. False when it couldn't be spoken.</summary>
    public bool Press(Direction direction) =>
        _previous is null || Say(_sentence.Entry(_previous) is { } entry ? _data.Move(direction, entry.Data) : null);

    private string? WarningIn(ushort[]? text) =>
        text is not null && _sentence.Warning() is { } warning && GameText.Speech(text, 0, text.Length) == warning ? warning : null;

    private static bool Same(ushort[]? one, ushort[]? other) =>
        one is null || other is null ? one == other : one.SequenceEqual(other);

    private bool Say(string? words) => _speech.Speak(words ?? Messages.Text(MessageId.MemoryUnreadable, _language), interrupt: true);
}
