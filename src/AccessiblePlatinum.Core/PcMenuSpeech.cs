using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the menus and messages the PC draws over its team window (ST-70): the option when a menu appears (under the
/// message it is for, when the story has that heard) and when its selection or a mark changes, interrupting; a message
/// the PC writes with no menu. When both go it stops. What is on screen is told by the game's own flags, which the
/// trace found to change on the frame the menu or message does (docs/implementation/pc-boxes.md).
/// </summary>
internal sealed class PcMenuSpeech
{
    private readonly PcMenuSentence _sentence;
    private readonly ISpeech _speech;
    private readonly string _language;
    private PcMenuView? _menu;
    private PcMessageView? _message;

    public PcMenuSpeech(PcMenuSentence sentence, ISpeech speech, string language)
    {
        _sentence = sentence;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether a menu or a message the player hears was on screen in the last frame.</summary>
    public bool OnScreen => _menu is not null || _message is not null;

    /// <summary>Looks at the window's view after a frame. False when it couldn't be spoken.</summary>
    public bool AfterFrame(PcTeamWindowView? view)
    {
        var menu = view?.Menu;
        var message = view?.Message is { } written && PcMenuSentence.IsHeard(written.Id) ? written : null;
        var (previousMenu, previousMessage) = (_menu, _message);
        (_menu, _message) = (menu, message);
        if (menu is null && message is null)
        {
            if (previousMenu is not null || previousMessage is not null)
            {
                _speech.Silence();
            }

            return true;
        }

        if (menu is not null)
        {
            return Changed(previousMenu, menu) ? Say(menu, previousMenu?.Kind == menu.Kind ? null : message) : true;
        }

        return previousMenu is not null || !Same(previousMessage, message!) ? SayMessage(message!) : true;
    }

    /// <summary>Says again the selected option, or the message written without a menu, interrupting. False when it couldn't be spoken.</summary>
    public bool Repeat() =>
        _menu is { } menu ? Say(menu, null) : _message is { } message ? SayMessage(message) : true;

    // A menu says itself when it appears, when it is another kind, when the selection moves and when its marks change.
    private static bool Changed(PcMenuView? before, PcMenuView now) =>
        before is null || before.Kind != now.Kind || before.Selected != now.Selected || before.Marks != now.Marks;

    private static bool Same(PcMessageView? before, PcMessageView now) =>
        before is not null && before.Id == now.Id && (before.Text is null ? now.Text is null : now.Text is not null && before.Text.SequenceEqual(now.Text));

    private bool Say(PcMenuView menu, PcMessageView? message)
    {
        var option = _sentence.Option(menu);
        var written = message is null ? null : _sentence.Message(message);
        if (option is null || (message is not null && written is null))
        {
            return _speech.Speak(Messages.Text(MessageId.MemoryUnreadable, _language), interrupt: true);
        }

        return _speech.Speak(written is null ? option : _sentence.Asked(written, option), interrupt: true);
    }

    private bool SayMessage(PcMessageView message) =>
        _speech.Speak(_sentence.Message(message) ?? Messages.Text(MessageId.MemoryUnreadable, _language), interrupt: true);
}
