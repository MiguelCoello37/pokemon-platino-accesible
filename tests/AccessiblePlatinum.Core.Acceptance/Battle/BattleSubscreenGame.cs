using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's touch screen as the game keeps it: the running screen's data is the
/// `BattleSystem`, which points to its `BattleSubscreen`, which points back and holds
/// the menu's number and the cursor. The fakes of its two menus write the rest.
/// It writes the subscreen, the text window's pointer, the question, the seed and the turn into the
/// blocks of the one <see cref="BattleSystem"/>.
/// Plain numbers, as in every fake (plans core/st-20 and core/st-21, section 1).
/// </summary>
public sealed class BattleSubscreenGame
{
    private const uint QuestionLength = 0x400;
    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private readonly BattleSystem _battle;
    private readonly uint _questionAddress;
    private IReadOnlyList<ushort> _question = [];
    private uint _turn;
    private uint _seed = 0x5EED5EED;

    public BattleSubscreenGame(FakeMemory memory, TextBoxGame game, GameFrames frames, BattleSystem battle)
    {
        _memory = memory;
        _game = game;
        _frames = frames;
        _battle = battle;
        _questionAddress = memory.Allocate(QuestionLength);
    }

    /// <summary>The battle runs, and the text box of its last page closes or stays on screen.</summary>
    public void Start(bool keepPage)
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
        _battle.Show();
        WriteTopScreen();
    }

    /// <summary>The game writes the battle's question into the battle's string, as the next turn's menu opens.</summary>
    public void WriteQuestion(IReadOnlyList<ushort> characters)
    {
        _question = characters;
        WriteTopScreen();
    }

    /// <summary>Another battle starts, with the same turn: the game gives it its own seed.</summary>
    public void NewBattle()
    {
        _seed++;
        WriteTopScreen();
    }

    /// <summary>The turn goes up by one.</summary>
    public void NextTurn()
    {
        _turn++;
        WriteTopScreen();
    }

    // The text box is the first of the battle's windows, the level-up window the second, which isn't there.
    private void WriteTopScreen()
    {
        _memory.WriteUInt32(_battle.Address + 0x08, _game.WindowAddress);
        _memory.WriteUInt32(_game.WindowAddress + 0x10, 0);
        _memory.WriteUInt32(_battle.ContextAddress + 0x150, _turn);
        _memory.WriteUInt32(_battle.Address + 0x244C, _seed);
        _memory.WriteUInt32(_battle.Address + 0x18, _question.Count == 0 ? 0 : _questionAddress);
        if (_question.Count == 0)
        {
            return;
        }

        _memory.WriteUInt16(_questionAddress, 1024);
        _memory.WriteUInt16(_questionAddress + 2, (ushort)_question.Count);
        _memory.WriteUInt16(_questionAddress + 4, Integrity1);
        _memory.WriteUInt16(_questionAddress + 6, Integrity2);
        for (var i = 0; i < _question.Count; i++)
        {
            _memory.WriteUInt16(_questionAddress + 8 + (2 * (uint)i), _question[i]);
        }
    }

    /// <summary>The level-up window is there: the game waits for ever, with no text printer.</summary>
    public void ShowLevelUpWindow()
    {
        _memory.WriteUInt32(_game.WindowAddress + 0x10, 1);
        _frames.Frame();
    }

    /// <summary>The battle runs with its touch screen showing no menu, as in the animations.</summary>
    public void StartAnimating()
    {
        Start(keepPage: false);
        Write(menu: 0, cursor: null);
        _frames.Frame();
    }

    /// <summary>The text printer ends, if there is one, and the text box stays drawn.</summary>
    public void EndPrinter()
    {
        if (_game.IsWriting)
        {
            _game.EndPrinterKeepingTheBox();
        }
        else
        {
            _game.OpenEmptyTextBox();
        }
    }

    /// <summary>The subscreen with this menu; with no cursor, nothing is selected, and `showsByItself` says whether the game will show it without a button.</summary>
    public void Write(byte menu, (int Row, int Column)? cursor, bool showsByItself = true, bool goBackButton = false)
    {
        var subscreen = _battle.SubscreenAddress;
        _memory.Fill(subscreen, BattleSystem.SubscreenLength);

        _battle.LinkSubscreen();
        WriteMenuNumber(menu);
        _memory.Write(subscreen + 0x68F, (byte)(goBackButton ? 1 : 0));
        _memory.Write(subscreen + 0x6DC, (byte)(cursor is null ? 0 : 1));
        _memory.Write(subscreen + 0x6DD, (byte)(cursor?.Row ?? 0));
        _memory.Write(subscreen + 0x6DE, (byte)(cursor?.Column ?? 0));
        _memory.WriteUInt32(subscreen + 0x6E0, showsByItself ? 1u : 0u);
    }

    // For the unit tests: raw bytes written into the subscreen as it is, for the next frame.

    public void PointElsewhere() => _memory.WriteUInt32(_battle.SubscreenAddress, _battle.Address + 4);

    public void WriteMenuNumber(byte number) => _memory.Write(_battle.SubscreenAddress + 0x68B, number);

    public void WriteCursor(byte row, byte column)
    {
        _memory.Write(_battle.SubscreenAddress + 0x6DC, 1);
        _memory.Write(_battle.SubscreenAddress + 0x6DD, row);
        _memory.Write(_battle.SubscreenAddress + 0x6DE, column);
    }
}
