using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The page to choose a move to forget outside a battle as each opener leaves it: the function that draws the Pokémon
/// data, their structure, its arguments in mode 2 and the last text the screen wrote. Plain numbers, as in every fake
/// (docs/implementation/pokemon-data-screen.md, "Choosing a move to forget").
/// </summary>
public sealed class LearnMoveGame
{
    public const int NewEntry = 4;
    public const byte BattleMovesPage = 3;
    public const byte ContestMovesPage = 5;

    private const uint DataDrawing = 0x0208C6A5;
    private const uint EvolutionDrawing = 0x0207C5C1;
    private const uint ArgumentsLength = 0x20;
    private const uint ApplicationLength = 0x6A8;
    private const int TextsFile = 379;
    private const int DataBank = 455;
    private const int WarningEntry = 156;
    private const int FirstMove = 40;
    private const int FadeFrames = 18;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly uint _application;
    private readonly uint _arguments;
    private readonly uint _evolution;
    private readonly uint _text;
    private readonly FakeSheetMove?[] _moves = new FakeSheetMove?[5];
    private string _warning = "Eso no se olvida.";
    private string _battleTitle = "Mov. Pelea";
    private string _contestTitle = "Mov. Fiesta";
    private bool _evolved;
    private bool _wantsToLearn;
    private int _cursor;

    public LearnMoveGame(FakeMemory memory, FakeRom rom, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _application = memory.Allocate(ApplicationLength);
        _arguments = memory.Allocate(ArgumentsLength);
        _evolution = memory.Allocate(0x70);
        _text = memory.Allocate(0x200);
    }

    public void SetMove(int slot, FakeSheetMove? move) => _moves[slot] = move;

    public void SetTitles(string battle, string contest) => (_battleTitle, _contestTitle) = (battle, contest);

    public int SlotOf(string name) =>
        Array.FindIndex(_moves, move => move?.Name == name) is var slot and >= 0
            ? slot
            : throw new ArgumentException($"The Pokémon has no move \"{name}\"");

    /// <summary>The page appears after an evolution or in the overworld, with or without a move to learn.</summary>
    public void Appear(bool evolved, bool wantsToLearn, int cursor)
    {
        _evolved = evolved;
        _wantsToLearn = wantsToLearn;
        _cursor = cursor;
        _frames.ReleaseButtons();
        WriteWords();
        WriteArguments();
        WriteApplication();
        WriteDescription(_cursor);
        RunningScreen.Show(_memory, _application, DataDrawing);
        _frames.Frame();
        _frames.Frame();
    }

    /// <summary>A press that moves the cursor: its description is written one frame after.</summary>
    public void MoveSelection(ushort button, int cursor)
    {
        _frames.ReleaseButtons();
        _cursor = cursor;
        _memory.Write(_application + 0x6A5, (byte)cursor);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        _frames.ReleaseButtons();
        WriteDescription(cursor);
        _frames.Frame();
    }

    /// <summary>Left or right: the page changes at once and its texts are written over the next frames.</summary>
    public void ChangePage(ushort button, byte page)
    {
        _frames.ReleaseButtons();
        _memory.Write(_application + 0x6A4, page);
        WriteLastText("Otro texto.");
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        _frames.ReleaseButtons();
        for (var frame = 0; frame < 3; frame++)
        {
            _frames.Frame();
        }

        WriteDescription(_cursor);
        _frames.Frame();
    }

    /// <summary>A save state is loaded: the cursor and the last text jump together, in one frame.</summary>
    public void LoadState(int cursor, string? warning)
    {
        _cursor = cursor;
        _memory.Write(_application + 0x6A5, (byte)cursor);
        if (warning is null)
        {
            WriteDescription(cursor);
        }
        else
        {
            _warning = warning;
            WriteWords();
            WriteLastText(warning);
        }

        _frames.Frame();
    }

    /// <summary>A on a move that can't be forgotten: the game writes its warning where the description was.</summary>
    public void Warn(string warning)
    {
        _warning = warning;
        WriteWords();
        _frames.Press(Pad.A);
        WriteLastText(warning);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    /// <summary>A or B on the warning: the description is back.</summary>
    public void DismissWarning()
    {
        _frames.Press(Pad.A);
        WriteDescription(_cursor);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    /// <summary>B: the page stays through its fade, then no screen draws, then the evolution does.</summary>
    public void Close()
    {
        _frames.Press(Pad.B);
        _frames.ReleaseButtons();
        for (var frame = 0; frame < FadeFrames; frame++)
        {
            _frames.Frame();
        }

        RunningScreen.Show(_memory, _application, drawing: 0);
        _frames.Frame();
        RunningScreen.Show(_memory, _evolution, EvolutionDrawing);
        _frames.Frame();
    }

    private void WriteDescription(int cursor)
    {
        // On the entry that leaves, the last text stays.
        if (_moves[cursor] is { } move && (cursor != NewEntry || _wantsToLearn))
        {
            WriteLastText(move.Description);
        }
    }

    // The screen has one String and writes every text into it.
    private void WriteLastText(string text)
    {
        FakeStrings.WriteInto(_memory, _text, text);
        _memory.WriteUInt32(_application + 0x694, _text);
    }

    // PokemonSummary: data type at 0x11, mode 0x12, count 0x13, the place of the Pokémon shown 0x14, the move 0x18.
    private void WriteArguments()
    {
        _memory.Fill(_arguments, ArgumentsLength);
        _memory.Write(_arguments + 0x11, (byte)(_evolved ? 0 : 1));
        _memory.Write(_arguments + 0x12, 2);
        _memory.Write(_arguments + 0x13, 1);
        _memory.Write(_arguments + 0x14, (byte)(_evolved ? 0 : 4));
        _memory.WriteUInt16(_arguments + 0x18, (ushort)(_wantsToLearn ? FirstMove + NewEntry : 0));
    }

    // PokemonSummaryScreen: the arguments at 0x24C, the Pokémon's fields from 0x250, the page and the cursor.
    private void WriteApplication()
    {
        _memory.Fill(_application, ApplicationLength);
        _memory.WriteUInt32(_application + 0x24C, _arguments);
        var fields = _application + 0x250;
        for (var slot = 0; slot < NewEntry; slot++)
        {
            var move = _moves[slot];
            _memory.WriteUInt16(fields + 0x34 + (uint)(2 * slot), (ushort)(move is null ? 0 : FirstMove + slot));
            _memory.Write(fields + 0x3C + (uint)slot, (byte)(move?.PpLeft ?? 0));
            _memory.Write(fields + 0x40 + (uint)slot, (byte)(move?.PpMaximum ?? 0));
        }

        _memory.Write(_application + 0x6A4, BattleMovesPage);
        _memory.Write(_application + 0x6A5, (byte)_cursor);
    }

    private void WriteWords()
    {
        var moves = _moves.Select((move, slot) => (Number: FirstMove + slot, Move: move))
            .Where(each => each.Move is not null)
            .Select(each => (each.Number, Move: each.Move!))
            .ToList();
        FakeMoveWords.WriteSheetMoves(_rom, moves, new Dictionary<int, string>());
        FakeMoveWords.WriteForgetMoveScreen(_rom, "Olvidar", "Dejar", warning: null);
        _rom.AddText(TextsFile, DataBank, 128, _battleTitle);
        _rom.AddText(TextsFile, DataBank, 146, "Cancelar");
        _rom.AddText(TextsFile, DataBank, WarningEntry, _warning);
        _rom.AddText(TextsFile, DataBank, 157, _contestTitle);
    }
}
