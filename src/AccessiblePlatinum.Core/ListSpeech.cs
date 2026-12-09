using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the selected option of a list on screen and its position, when the list
/// appears and each time the selection moves or the player presses past either
/// end; says it again when asked. Keeps the list it saw in the last frame.
/// </summary>
internal sealed class ListSpeech
{
    private readonly Func<ListView?> _find;
    private readonly ISpeech _speech;
    private readonly string _language;
    private ListView? _list;

    /// <param name="find">Where the list is: the one on screen, or null.</param>
    public ListSpeech(Func<ListView?> find, ISpeech speech, string language)
    {
        _find = find;
        _speech = speech;
        _language = language;
    }

    /// <summary>
    /// Stops the option being spoken when the list seen in the last frame has
    /// closed. Called before the text boxes, so it never cuts the page that follows.
    /// </summary>
    public void StopIfClosed()
    {
        if (_list is not null && _find() is null)
        {
            _speech.Silence();
        }
    }

    /// <summary>
    /// Looks at the game after a frame, given the buttons that went down in it.
    /// False when the option couldn't be spoken.
    /// </summary>
    public bool AfterFrame(Buttons pressed)
    {
        var previous = _list;
        _list = _find();
        if (_list is null)
        {
            return true;
        }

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
        return !PressedPastAnEdge(_list, pressed) || Say(_list, interrupt: true);
    }

    /// <summary>Says the selected option again, after whatever was repeated before it. False when it couldn't be spoken; with no list, says nothing.</summary>
    public bool Repeat() => _list is null || Say(_list, interrupt: false);

    private static bool PressedPastAnEdge(ListView list, Buttons pressed) =>
        new[] { Buttons.Up, Buttons.Down, Buttons.Left, Buttons.Right }.Any(direction => (pressed & direction) != 0 && list.IsAtEdge(direction));

    private bool Say(ListView list, bool interrupt)
    {
        var option = GameText.Speech(list.SelectedCharacters, 0, list.SelectedCharacters.Length);
        var sentence = list.Columns > 1
            ? Messages.Text(MessageId.OptionInColumns, _language, option, list.Row, list.Column)
            : Messages.Text(MessageId.ListOption, _language, option, list.Selected + 1, list.Count);
        return _speech.Speak(sentence, interrupt);
    }
}
