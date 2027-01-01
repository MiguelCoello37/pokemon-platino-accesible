namespace AccessiblePlatinum.Core;

/// <summary>What a press of A or B means for the next page of a text box.</summary>
internal enum PressMeaning
{
    /// <summary>The rule outside battles: it goes on when nothing was being written.</summary>
    AsOutsideBattles,

    /// <summary>The game was waiting for the press, whatever the text printer says.</summary>
    GoesOn,

    /// <summary>It goes on only when a text printer was waiting for it.</summary>
    GoesOnIfAPrinterWaited,
}

/// <summary>
/// Tells what a press of A or B meant in a battle, judging it by what the frame before showed: in a
/// battle most presses hurry an animation or a text and go on nothing (plan core/st-22, section 2).
/// Keeps what it saw in the last frame.
/// </summary>
internal sealed class BattlePresses
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private bool _hadTextBox;
    private bool _hadLevelUpWindow;
    private bool _showedCursor;
    private bool _wasInBattle;

    public BattlePresses(IMemory memory, AddressTable addresses)
    {
        _memory = memory;
        _addresses = addresses;
    }

    /// <summary>Looks at the game after a frame, given the buttons that went down in it.</summary>
    public PressMeaning AfterFrame(Buttons pressed)
    {
        var subscreen = BattleSubscreen.Find(_memory, _addresses);
        var top = subscreen is null ? null : BattleTopScreen.Find(_memory, subscreen);
        var showsCursor = subscreen?.ShowsCursor ?? false;

        var meaning = Meaning(showsCursor);
        _wasInBattle = subscreen is not null;
        _hadTextBox = top?.HasTextBox ?? false;
        _hadLevelUpWindow = top?.HasLevelUpWindow ?? false;
        _showedCursor = showsCursor;
        return (pressed & (Buttons.A | Buttons.B)) == 0 ? PressMeaning.AsOutsideBattles : meaning;
    }

    private PressMeaning Meaning(bool showsCursor)
    {
        if (!_wasInBattle || !_hadTextBox)
        {
            return PressMeaning.AsOutsideBattles;
        }

        // The level-up window waits for ever, with no text printer.
        if (_hadLevelUpWindow || (_showedCursor && !showsCursor))
        {
            return PressMeaning.GoesOn;
        }

        return PressMeaning.GoesOnIfAPrinterWaited;
    }
}
