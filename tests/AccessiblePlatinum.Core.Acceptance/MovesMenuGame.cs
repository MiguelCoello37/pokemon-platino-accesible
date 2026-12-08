using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's moves menu as the game keeps it: the running screen's data is the
/// `BattleSystem`, which points to its `BattleSubscreen`, which points back and holds
/// the moves, their PP, the menu's number and the cursor; and the words of the moves
/// in the cartridge. Plain numbers, as in every fake (plan core/st-20, section 1).
/// </summary>
public sealed class MovesMenuGame
{
    public const ushort ButtonRight = 0x10;
    public const ushort ButtonLeft = 0x20;

    /// <summary>The option of the button to go back, after the four slots.</summary>
    public const int GoBack = 4;

    private const uint ScreenDataAddress = 0x021BF880;
    private const uint BattleAddress = 0x02150000;
    private const uint SubscreenAddress = 0x02160000;
    private const uint BattleLength = 0x1A0;
    private const uint SubscreenLength = 0x6E0;
    private const byte Filler = 0xA5;
    private const byte MovesMenu = 11;
    private const byte ActionsMenu = 1;

    // The cartridge's files and banks in the Spanish Platinum.
    private const int TextsFile = 379;
    private const int MoveDataFile = 420;
    private const int BattleTextsBank = 368;
    private const int TypeNamesBank = 624;
    private const int MoveNamesBank = 647;
    private const int GoBackText = 929;

    // Move numbers for the scenarios' moves, one after another from here.
    private const int FirstMove = 16;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private readonly (string? Name, string? Type, int PpLeft, int PpMaximum)[] _slots = new (string?, string?, int, int)[4];
    private string _goBack = "Volver";

    /// <summary>The option the game shows selected; null when none.</summary>
    public int? Selected { get; private set; }

    public MovesMenuGame(FakeMemory memory, FakeRom rom, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _game = game;
        _frames = frames;
    }

    public static int Option(string name) => name switch
    {
        "top left" => 0,
        "top right" => 1,
        "bottom left" => 2,
        "bottom right" => 3,
        "go back" => GoBack,
        _ => throw new System.ArgumentException($"The moves menu has no option \"{name}\""),
    };

    public void SetSlot(int slot, string? name, string? type, int ppLeft, int ppMaximum) => _slots[slot] = (name, type, ppLeft, ppMaximum);

    public void SetPpLeft(int slot, int ppLeft) => _slots[slot] = _slots[slot] with { PpLeft = ppLeft };

    public void SetGoBack(string text) => _goBack = text;

    /// <summary>
    /// The menu appears as the game opens it with A: another menu first, then this one's number for
    /// two frames with nothing selected, then the option selected; with none, it stays so.
    /// </summary>
    public void Appear(int? option, bool keepPage)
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
        WriteWords();
        WriteBattle();
        WriteSubscreen(ActionsMenu, cursor: null);
        _frames.Frame();
        WriteSubscreen(MovesMenu, cursor: null);
        _frames.Frame();
        _frames.Frame();
        if (option is { } selected)
        {
            WriteSubscreen(MovesMenu, selected);
            _frames.Frame();
        }
    }

    /// <summary>A press that selects `option`, in the same frame, or leaves it where it was.</summary>
    public void Press(ushort button, int option)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        WriteSubscreen(MovesMenu, option);
        _frames.Frame();
    }

    /// <summary>Choosing or going back: the cursor is cleared in the frame of the press, and the menu's number stays.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        WriteSubscreen(MovesMenu, cursor: null);
        _frames.Frame();
        _frames.SetButtons(0, button, 0);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    // For the unit tests: raw bytes written into the subscreen as it is, for the next frame.

    public void PointSubscreenElsewhere() => _memory.WriteUInt32(SubscreenAddress, BattleAddress + 4);

    public void WriteMenuNumber(byte number) => _memory.Write(SubscreenAddress + 0x68B, number);

    public void WriteCursor(byte row, byte column)
    {
        _memory.Write(SubscreenAddress + 0x6DC, 1);
        _memory.Write(SubscreenAddress + 0x6DD, row);
        _memory.Write(SubscreenAddress + 0x6DE, column);
    }

    public void Frame() => _frames.Frame();

    private void WriteBattle()
    {
        for (uint offset = 0; offset < BattleLength; offset++)
        {
            _memory.Write(BattleAddress + offset, Filler);
        }

        _memory.WriteUInt32(BattleAddress + 0x19C, SubscreenAddress);
        _memory.WriteUInt32(ScreenDataAddress, BattleAddress);
    }

    private void WriteSubscreen(byte menu, int? cursor)
    {
        Selected = cursor;
        for (uint offset = 0; offset < SubscreenLength; offset++)
        {
            _memory.Write(SubscreenAddress + offset, Filler);
        }

        _memory.WriteUInt32(SubscreenAddress, BattleAddress);
        for (var slot = 0; slot < _slots.Length; slot++)
        {
            var move = _slots[slot].Name is null ? 0 : FirstMove + slot;
            _memory.WriteUInt16(SubscreenAddress + 0x1C + (2 * (uint)slot), (ushort)move);
            _memory.Write(SubscreenAddress + 0x24 + (uint)slot, (byte)_slots[slot].PpLeft);
            _memory.Write(SubscreenAddress + 0x28 + (uint)slot, (byte)_slots[slot].PpMaximum);
        }

        _memory.Write(SubscreenAddress + 0x68B, menu);
        if (cursor is { } option)
        {
            _memory.Write(SubscreenAddress + 0x6DC, 1);
            _memory.Write(SubscreenAddress + 0x6DD, (byte)(option == GoBack ? 2 : option / 2));
            // On the button, the cursor keeps the column it came from.
            _memory.Write(SubscreenAddress + 0x6DE, (byte)(option == GoBack ? 1 : option % 2));
        }
        else
        {
            _memory.Write(SubscreenAddress + 0x6DC, 0);
            _memory.Write(SubscreenAddress + 0x6DD, 0);
            _memory.Write(SubscreenAddress + 0x6DE, 0);
        }
    }

    private void WriteWords()
    {
        var types = _slots.Select(slot => slot.Type).Where(type => type is not null).Distinct().ToList();
        var names = new string?[FirstMove + _slots.Length];
        var data = new List<byte[]>();
        for (var move = 0; move < names.Length; move++)
        {
            var bytes = Enumerable.Repeat(Filler, 16).ToArray();
            if (move >= FirstMove && _slots[move - FirstMove].Name is { } name)
            {
                names[move] = name;
                bytes[4] = (byte)types.IndexOf(_slots[move - FirstMove].Type);
            }

            data.Add(bytes);
        }

        var battleTexts = new string?[GoBackText + 1];
        battleTexts[GoBackText] = _goBack;
        var banks = new byte[MoveNamesBank + 1][];
        for (var bank = 0; bank < banks.Length; bank++)
        {
            banks[bank] = bank switch
            {
                BattleTextsBank => FakeRom.Bank(battleTexts),
                TypeNamesBank => FakeRom.Bank(types),
                MoveNamesBank => FakeRom.Bank(names),
                _ => FakeRom.Bank(new string?[] { "Otro texto" }),
            };
        }

        _rom.SetFile(TextsFile, FakeRom.Archive(banks));
        _rom.SetFile(MoveDataFile, FakeRom.Archive(data));
    }
}
