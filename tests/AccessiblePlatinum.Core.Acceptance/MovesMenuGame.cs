using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's moves menu as the game keeps it: the battle's touch screen also holds
/// the moves and their PP. The moves' words go in the cartridge. Plain numbers, as in every fake (plan core/st-20, section 1).
/// </summary>
public sealed class MovesMenuGame : IMenuGame
{
    /// <summary>The option of the button to go back, after the four slots.</summary>
    public const int GoBack = 4;

    private const byte MovesMenu = 11;
    private const byte ActionsMenu = 1;

    // Not 0: a slot read as a move number would be heard as another move.
    private const int FirstMove = 16;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly BattleSubscreenGame _subscreen;
    private readonly BattleSystem _battle;
    private readonly GameFrames _frames;
    private readonly (string? Name, string? Type, int PpLeft, int PpMaximum)[] _slots = new (string?, string?, int, int)[4];
    private string _goBack = "Volver";

    /// <summary>The option the game shows selected; null when none.</summary>
    public int? Selected { get; private set; }

    public MovesMenuGame(FakeMemory memory, FakeRom rom, BattleSubscreenGame subscreen, BattleSystem battle, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _subscreen = subscreen;
        _battle = battle;
        _frames = frames;
    }

    private static readonly string[] Names = ["top left", "top right", "bottom left", "bottom right", "go back"];

    /// <summary>Whether the menu is on screen, as far as the scenario has gone.</summary>
    public bool IsOnScreen { get; private set; }

    string? IMenuGame.Selected => Selected is { } option ? Names[option] : null;

    void IMenuGame.Appear(string? selected, bool keepPage) => Appear(selected is null ? null : Option(selected), keepPage);

    void IMenuGame.Press(ushort button, string selected) => Press(button, Option(selected));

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
        WriteWords();
        _subscreen.Start(keepPage);
        IsOnScreen = true;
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
        IsOnScreen = false;
    }

    public void Frame() => _frames.Frame();

    private void WriteSubscreen(byte menu, int? cursor)
    {
        Selected = cursor;
        // On the button, the cursor keeps the column it came from.
        _subscreen.Write(menu, cursor is { } option ? (option / 2, option == GoBack ? 1 : option % 2) : null);
        for (var slot = 0; slot < _slots.Length; slot++)
        {
            var move = _slots[slot].Name is null ? 0 : FirstMove + slot;
            _memory.WriteUInt16(_battle.SubscreenAddress + 0x1C + (2 * (uint)slot), (ushort)move);
            _memory.Write(_battle.SubscreenAddress + 0x24 + (uint)slot, (byte)_slots[slot].PpLeft);
            _memory.Write(_battle.SubscreenAddress + 0x28 + (uint)slot, (byte)_slots[slot].PpMaximum);
        }
    }

    private void WriteWords()
    {
        var moves = new List<(int, string, string)>();
        for (var slot = 0; slot < _slots.Length; slot++)
        {
            if (_slots[slot] is { Name: { } name, Type: { } type })
            {
                moves.Add((FirstMove + slot, name, type));
            }
        }

        FakeMoveWords.Write(_rom, moves, new Dictionary<int, string> { [FakeMoveWords.MovesGoBackText] = _goBack });
    }
}
