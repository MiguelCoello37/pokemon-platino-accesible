using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>One of the five moves of the forget-move screen: its name, type and data, as the cartridge and the party keep them.</summary>
public sealed record FakeSheetMove(string Name, string Type, string Class, int Power, int Accuracy, int PpLeft, int PpMaximum, string Description);

/// <summary>
/// The forget-move screen as the game keeps it: a task of the main task manager whose argument is the battle's
/// `BattleParty`, over a battle whose touch screen is gone. The moves' words go in the cartridge. Plain numbers,
/// as in every fake (docs/implementation/forget-move-screen.md).
/// </summary>
public sealed class ForgetMoveGame : IMenuGame
{
    public const int NewMove = 4;
    public const int GoBack = 6;

    // On a sheet.
    public const int SheetConfirm = 0;
    public const int SheetGoBack = 2;

    private const uint TaskManagerPointer = 0x021BF894;
    private const int MaximumTasks = 160;
    private const int PartySlot = 2;
    private const byte LearningMode = 3;
    private const byte ListState = 19;
    private const byte SheetState = 20;
    private const byte ChangingState = 22;
    private const byte SetUpListState = 11;
    private const byte SetUpSheetState = 12;
    private const byte FirstClosingState = 25;
    private const byte LastClosingState = 26;
    private const byte ListScreen = 6;
    private const byte SheetScreen = 7;

    // Not 0: a slot read as a move number would be heard as another move.
    private const int FirstMove = 40;

    private static readonly string[] Options = ["top left", "top right", "bottom left", "bottom right", "new", "contest", "go back"];

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly BattleSubscreenGame _subscreen;
    private readonly BattleSystem _battle;
    private readonly TextBoxGame _textBox;
    private readonly GameFrames _frames;
    private readonly FakeSheetMove?[] _moves = new FakeSheetMove?[5];
    private readonly uint _manager;
    private readonly uint[] _tasks = new uint[3];
    private readonly uint _party;
    private readonly uint _context;
    private readonly uint _cursor;
    private string _goBack = "Volver";
    private string _confirm = "Fuera";
    private string _confirmNew = "No, gracias";
    private string? _warning;
    private int _sheetSlot;

    public ForgetMoveGame(FakeMemory memory, FakeRom rom, BattleSubscreenGame subscreen, BattleSystem battle, TextBoxGame textBox, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _subscreen = subscreen;
        _battle = battle;
        _textBox = textBox;
        _frames = frames;
        _manager = memory.Allocate(0x40);
        for (var i = 0; i < _tasks.Length; i++)
        {
            _tasks[i] = memory.Allocate(0x20);
        }

        _party = memory.Allocate(0x2090);
        _context = memory.Allocate(0x40);
        _cursor = memory.Allocate(0x10);
    }

    public bool IsOnScreen { get; private set; }

    /// <summary>The position the cursor is on; null while it is hidden.</summary>
    public int? Cursor { get; private set; }

    /// <summary>Whether a sheet is shown, rather than the list.</summary>
    public bool OnSheet { get; private set; }

    string? IMenuGame.Selected => Cursor is { } position && !OnSheet ? Options[position] : null;

    void IMenuGame.Appear(string? selected, bool keepPage) => Appear(selected is null ? null : Option(selected));

    void IMenuGame.Press(ushort button, string selected) => Press(button, Option(selected));

    void IMenuGame.Close(ushort button) => Close();

    public static int Option(string name) =>
        Array.IndexOf(Options, name) is var option and >= 0 ? option : throw new ArgumentException($"The forget-move screen has no option \"{name}\"");

    public void SetMove(int slot, FakeSheetMove move) => _moves[slot] = move;

    public void SetGoBack(string text) => _goBack = text;

    public void SetConfirms(string known, string @new) => (_confirm, _confirmNew) = (known, @new);

    /// <summary>The battle asks which move to forget: its page is written and stays, and the battle's touch screen goes.</summary>
    public void Ask(string question)
    {
        _subscreen.Start(keepPage: false);
        _textBox.StartPage(TextBoxGame.Page(question), written: 1);
        _textBox.KeepPageOnScreenUnderAMenu();
        _memory.WriteUInt32(_battle.Address + 0x19C, 0);
    }

    /// <summary>The list appears, with the cursor on a position or hidden.</summary>
    public void Appear(int? position)
    {
        WriteWords();
        WriteStructures();
        LinkTasks(withScreen: true);
        IsOnScreen = true;
        Step(SetUpListState, SetUpListState);
        ShowList(position);
    }

    /// <summary>A press that moves the cursor to `position`, in the same frame, or leaves it where it was.</summary>
    public void Press(ushort button, int position)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        WriteCursor(position);
        _frames.Frame();
    }

    /// <summary>A on a move of the list: the game changes to its sheet over a few frames.</summary>
    public void OpenSheet(int slot)
    {
        if (!IsOnScreen)
        {
            Appear(slot);
        }

        if (Cursor != slot)
        {
            Press(Pad.Right, slot);
        }

        _sheetSlot = slot;
        _memory.Write(_context + 0x34, (byte)slot);
        Button(Pad.A);
        Step(ChangingState, SetUpSheetState);
        Step(SetUpSheetState, SetUpSheetState);
        OnSheet = true;
        _memory.Write(_party + 0x207A, SheetScreen);
        WriteCursor(SheetConfirm);
        Step(SheetState, SetUpSheetState);
        _frames.ReleaseButtons();
    }

    /// <summary>Confirming an HM move: the game stays on the sheet and shows the warning.</summary>
    public void Refuse(string warning)
    {
        _warning = warning;
        WriteWords();
        Button(Pad.A);
        // The game stays changing for some frames.
        Step(ChangingState, SheetState);
        Step(ChangingState, SheetState);
        Step(SheetState, SheetState);
        _frames.ReleaseButtons();
    }

    /// <summary>B on a sheet: the game changes back to the list.</summary>
    public void GoBackToTheList()
    {
        Button(Pad.B);
        Step(ChangingState, SetUpListState);
        Step(SetUpListState, SetUpListState);
        ShowList(_sheetSlot);
        _frames.ReleaseButtons();
    }

    public void Close()
    {
        Button(Pad.B);
        Step(ChangingState, FirstClosingState);
        Step(FirstClosingState, FirstClosingState);
        Step(LastClosingState, FirstClosingState);
        LinkTasks(withScreen: false);
        IsOnScreen = false;
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    // For the unit tests: what the screen's task may hold instead, written as it is for the next frame.

    public void WriteMode(byte mode) => _memory.Write(_context + 0x35, mode);

    public void WriteAnotherBattle() => _memory.WriteUInt32(_context + 0x08, _battle.Address + 4);

    public void LoopTheTasksBeforeTheScreen() => _memory.WriteUInt32(_tasks[1] + 0x08, _tasks[0]);

    private void Button(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
    }

    private void ShowList(int? position)
    {
        OnSheet = false;
        _memory.Write(_party + 0x207A, ListScreen);
        WriteCursor(position);
        Step(ListState, SetUpListState);
    }

    private void Step(byte state, byte next)
    {
        _memory.Write(_party + 0x2078, state);
        _memory.Write(_party + 0x2079, next);
        _frames.Frame();
    }

    private void WriteCursor(int? position)
    {
        Cursor = position;
        _memory.Write(_cursor + 0x08, (byte)(position is null ? 0 : 1));
        _memory.Write(_cursor + 0x09, (byte)(position ?? 0));
    }

    private void WriteStructures()
    {
        _memory.WriteUInt32(TaskManagerPointer, _manager);
        _memory.WriteUInt16(_manager, MaximumTasks);

        _memory.WriteUInt32(_party, _context);
        _memory.WriteUInt32(_party + 0x2088, _cursor);
        _memory.WriteUInt32(_context + 0x08, _battle.Address);
        _memory.Write(_context + 0x11, PartySlot);
        _memory.WriteUInt16(_context + 0x24, (ushort)(FirstMove + NewMove));
        _memory.Write(_context + 0x35, LearningMode);
        for (var slot = 0; slot < NewMove; slot++)
        {
            var address = _party + 0x04 + (PartySlot * 0x50) + 0x30 + (uint)(slot * 8);
            _memory.WriteUInt16(address, (ushort)(FirstMove + slot));
            _memory.Write(address + 2, (byte)(_moves[slot]?.PpLeft ?? 0));
            _memory.Write(address + 3, (byte)(_moves[slot]?.PpMaximum ?? 0));
        }
    }

    // Two other tasks of the battle first: one with no argument, one whose argument isn't the screen's.
    private void LinkTasks(bool withScreen)
    {
        var sentinel = _manager + 0x04;
        var linked = withScreen ? _tasks : _tasks[..2];
        var previous = sentinel;
        foreach (var task in linked)
        {
            _memory.WriteUInt32(previous + 0x08, task);
            previous = task;
        }

        _memory.WriteUInt32(previous + 0x08, sentinel);
        _memory.WriteUInt32(_tasks[0] + 0x10, 0);
        _memory.WriteUInt32(_tasks[1] + 0x10, _battle.ContextAddress);
        _memory.WriteUInt32(_tasks[2] + 0x10, _party);
    }

    private void WriteWords()
    {
        var moves = _moves.Select((move, slot) => (Number: FirstMove + slot, Move: move))
            .Where(each => each.Move is not null)
            .Select(each => (each.Number, Move: each.Move!))
            .ToList();
        var texts = new Dictionary<int, string> { [FakeMoveWords.MovesGoBackText] = _goBack };
        FakeMoveWords.WriteSheetMoves(_rom, moves, texts);
        FakeMoveWords.WriteForgetMoveScreen(_rom, _confirm, _confirmNew, _warning);
    }
}
