namespace AccessiblePlatinum.Core;

/// <summary>
/// Says each party gauge once, when the game shows it, the trainer's before the player's (ST-41). It never
/// interrupts: it waits for what is being spoken, as a battle text does.
/// </summary>
internal sealed class PartyGaugeSpeech : IHeardAfterFrame
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly TextBoxSpeech _textBoxes;
    private readonly PartyGaugeSentence _sentence;
    private uint _ours;
    private uint _theirs;

    public PartyGaugeSpeech(IMemory memory, AddressTable addresses, ISpeech speech, TextBoxSpeech textBoxes, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _textBoxes = textBoxes;
        _sentence = new PartyGaugeSentence(language);
    }

    /// <summary>Says the gauges that appeared in this frame. False when one couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        // No key asked, and the next frame tries again: a gauge that can't be read isn't marked as seen (plan core/st-41, D1).
        if (!PartyGauges.TryRead(_memory, _addresses, out var ours, out var theirs))
        {
            return true;
        }

        var spoken = Say(theirs, BattleSide.Opposing, ref _theirs);
        return Say(ours, BattleSide.Player, ref _ours) && spoken;
    }

    private bool Say(PartyGaugeView? gauge, BattleSide side, ref uint seen)
    {
        var address = gauge?.Address ?? 0;
        var isNew = address != seen;
        seen = address;
        if (gauge is null || !isNew)
        {
            return true;
        }

        _textBoxes.WaitForWhatIsSaid();
        return _speech.Speak(_sentence.Of(gauge, side), interrupt: false);
    }
}
