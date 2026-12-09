namespace AccessiblePlatinum.Core;

/// <summary>
/// Whether the next page of a text box interrupts what is being said: after a press that went on, or
/// when the game went on by itself. Decides what a press of A or B meant from what the text printers
/// did in the frame before (plan core/st-22, section 2).
/// </summary>
internal sealed class PageInterruption
{
    private bool _wentOn;

    /// <summary>The game went on by itself, or the player's touch did: the next page interrupts, as after a press.</summary>
    public void GoOn() => _wentOn = true;

    /// <summary>A text the game wrote at once: no press that came before makes the next page interrupt.</summary>
    public void Forget() => _wentOn = false;

    /// <summary>A frame went by, with the buttons that went down in it and what the text printers did in the one before.</summary>
    public void AfterFrame(Buttons pressed, PressMeaning meaning, bool wasWriting, bool wasWaiting)
    {
        if ((pressed & (Buttons.A | Buttons.B)) == 0)
        {
            return;
        }

        // Outside a battle, a press that finds nothing being written goes on; one that finds a page being written hurries it.
        _wentOn |= meaning switch
        {
            PressMeaning.GoesOn => true,
            PressMeaning.GoesOnIfAPrinterWaited => wasWaiting,
            _ => !wasWriting,
        };
    }

    /// <summary>Whether the page that starts now interrupts; the next one doesn't, unless the game goes on again.</summary>
    public bool Take()
    {
        var interrupt = _wentOn;
        _wentOn = false;
        return interrupt;
    }
}
