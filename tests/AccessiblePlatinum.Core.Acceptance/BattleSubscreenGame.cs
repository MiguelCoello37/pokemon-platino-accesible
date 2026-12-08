namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's touch screen as the game keeps it: the running screen's data is the
/// `BattleSystem`, which points to its `BattleSubscreen`, which points back and holds
/// the menu's number and the cursor. The fakes of its two menus write the rest.
/// Plain numbers, as in every fake (plans core/st-20 and core/st-21, section 1).
/// </summary>
public sealed class BattleSubscreenGame
{
    public const uint BattleAddress = 0x02150000;
    public const uint SubscreenAddress = 0x02160000;

    private const uint ScreenDataAddress = 0x021BF880;
    private const uint BattleLength = 0x1A0;
    private const uint SubscreenLength = 0x6E4;
    private const byte Filler = 0xA5;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;

    public BattleSubscreenGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _game = game;
        _frames = frames;
    }

    /// <summary>The battle runs, and the text box of its last page closes or stays on screen.</summary>
    public void Start(uint battleType, bool keepPage)
    {
        if (keepPage)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }
        else if (_game.IsWriting)
        {
            _game.CloseTextBox();
        }

        _frames.ReleaseButtons();
        for (uint offset = 0; offset < BattleLength; offset++)
        {
            _memory.Write(BattleAddress + offset, Filler);
        }

        _memory.WriteUInt32(BattleAddress + 0x2C, battleType);
        _memory.WriteUInt32(BattleAddress + 0x19C, SubscreenAddress);
        _memory.WriteUInt32(ScreenDataAddress, BattleAddress);
    }

    /// <summary>The subscreen with this menu; with no cursor, nothing is selected, and `showsByItself` says whether the game will show it without a button.</summary>
    public void Write(byte menu, (int Row, int Column)? cursor, bool showsByItself = true, bool goBackButton = false)
    {
        for (uint offset = 0; offset < SubscreenLength; offset++)
        {
            _memory.Write(SubscreenAddress + offset, Filler);
        }

        _memory.WriteUInt32(SubscreenAddress, BattleAddress);
        WriteMenuNumber(menu);
        _memory.Write(SubscreenAddress + 0x68F, (byte)(goBackButton ? 1 : 0));
        _memory.Write(SubscreenAddress + 0x6DC, (byte)(cursor is null ? 0 : 1));
        _memory.Write(SubscreenAddress + 0x6DD, (byte)(cursor?.Row ?? 0));
        _memory.Write(SubscreenAddress + 0x6DE, (byte)(cursor?.Column ?? 0));
        _memory.WriteUInt32(SubscreenAddress + 0x6E0, showsByItself ? 1u : 0u);
    }

    // For the unit tests: raw bytes written into the subscreen as it is, for the next frame.

    public void PointElsewhere() => _memory.WriteUInt32(SubscreenAddress, BattleAddress + 4);

    public void WriteMenuNumber(byte number) => _memory.Write(SubscreenAddress + 0x68B, number);

    public void WriteCursor(byte row, byte column)
    {
        _memory.Write(SubscreenAddress + 0x6DC, 1);
        _memory.Write(SubscreenAddress + 0x6DD, row);
        _memory.Write(SubscreenAddress + 0x6DE, column);
    }
}
