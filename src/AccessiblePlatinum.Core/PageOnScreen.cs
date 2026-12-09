namespace AccessiblePlatinum.Core;

/// <summary>
/// The page the player would hear again: the last one said, while its text box
/// is on screen. Once forgotten it doesn't come back.
/// </summary>
internal sealed class PageOnScreen
{
    private const int NoSlot = -1;

    private int _slot;
    private TextBoxPlace? _place;
    private bool _writtenByAPrinter;

    /// <summary>The page's text, as it was said; null when there is none.</summary>
    public string? Text { get; private set; }

    /// <summary>A page started in the slot, replacing the one before. A null text leaves nothing to repeat.</summary>
    public void Started(int slot, string? text, TextBoxPlace? place)
    {
        _slot = slot;
        Text = text;
        _place = place;
        _writtenByAPrinter = text is not null;
    }

    /// <summary>A page the game wrote at once, with no text printer, replacing the one before.</summary>
    public void ShownAtOnce(string text, TextBoxPlace? place)
    {
        _writtenByAPrinter = _writtenByAPrinter && Text == text;
        _slot = NoSlot;
        Text = text;
        _place = place;
    }

    /// <summary>Whether a text printer wrote this text, and it is the page on screen.</summary>
    public bool WrittenByAPrinter(string text) => _writtenByAPrinter && Text == text;

    /// <summary>
    /// Called in each frame in which the slot has no text printer: the page is
    /// forgotten unless its text box is still on screen.
    /// </summary>
    public void PrinterGone(int slot, IMemory memory)
    {
        if (Text is null || (_slot != NoSlot && slot != _slot) || (_place is not null && _place.IsOnScreen(memory)))
        {
            return;
        }

        Text = null;
        _place = null;
    }
}
