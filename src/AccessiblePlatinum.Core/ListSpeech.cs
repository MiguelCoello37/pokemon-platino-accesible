using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of a list on screen and its position, when the list
/// appears and each time the selection moves or the player presses past either
/// end; says it again when asked. Keeps the list it saw in the last frame.
/// </summary>
internal sealed class ListSpeech
{
    private readonly Func<ListView?> _find;
    private readonly NewPresses _presses;
    private readonly ISpeech _speech;
    private readonly StopWhenGone _stop;
    private readonly bool _stopsWhenClosed;
    private readonly string _language;
    private ListView? _list;

    /// <param name="find">Where the list is: the one on screen, or null.</param>
    /// <param name="presses">What the player pressed in the last frame.</param>
    /// <param name="speech">Where the option is said.</param>
    /// <param name="language">The language it is said in.</param>
    /// <param name="stopsWhenClosed">False for a list whose next page already interrupts it.</param>
    public ListSpeech(Func<ListView?> find, NewPresses presses, ISpeech speech, string language, bool stopsWhenClosed = true)
    {
        _find = find;
        _presses = presses;
        _speech = speech;
        _stop = new StopWhenGone(speech);
        _language = language;
        _stopsWhenClosed = stopsWhenClosed;
    }

    /// <summary>
    /// Stops the option being spoken when the list seen in the last frame has
    /// closed. Called before the text boxes, so it never cuts the page that follows.
    /// </summary>
    public void StopIfClosed()
    {
        // With no list in the last frame there is nothing to stop, and the memory isn't read for it.
        if (_stopsWhenClosed && _list is not null)
        {
            _stop.See(_find() is not null);
        }
    }

    /// <summary>Looks at the game after a frame. False when the option couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var previous = _list;
        _list = _find();
        if (_list is null)
        {
            return true;
        }

        _stop.See(true);

        // A list that has just appeared doesn't cut the question above it.
        if (previous is null)
        {
            return Say(_list, interrupt: false);
        }

        // Held, the game moves the selection with no new press: the selection tells a move.
        if (_list.Selected != previous.Selected)
        {
            return Say(_list, interrupt: true);
        }

        // A press where the game doesn't move: the same option again.
        return !PressPastAnEnd.In(_presses.Latest, _list) || Say(_list, interrupt: true);
    }

    /// <summary>Says the selected option again, after whatever was repeated before it. False when it couldn't be spoken; with no list, says nothing.</summary>
    public bool Repeat() => _list is null || Say(_list, interrupt: false);

    private bool Say(ListView list, bool interrupt)
    {
        var option = GameText.Speech(list.SelectedCharacters, 0, list.SelectedCharacters.Length);
        var sentence = list.Columns > 1
            ? Messages.Text(MessageId.OptionInColumns, _language, option, list.Row, list.Column)
            : Messages.Text(MessageId.ListOption, _language, option, list.Selected + 1, list.Count);
        return _speech.Speak(sentence, interrupt);
    }
}
