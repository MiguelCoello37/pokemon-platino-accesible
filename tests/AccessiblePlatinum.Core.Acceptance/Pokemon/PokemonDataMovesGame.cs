using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The moves page of the data: the moves, their PP and the selection, as the game keeps them
/// (docs/implementation/pokemon-data-screen.md, "The moves page").
/// </summary>
public sealed partial class PokemonDataGame
{
    private const int MovesAddress = 0x284;
    private const int PpAddress = 0x28C;
    private const int MaximumPpAddress = 0x290;
    private const int CursorAddress = 0x6A5;
    private const int CancelEntry = 146;
    private const int CancelPlace = 4;
    private const int MovePlaces = 4;

    // The screen's steps while a move is selected, marked, and while the selection is set up and put away.
    private const uint SettingUpSelection = 3;
    private const uint PuttingAwaySelection = 4;
    private const uint MoveSelected = 7;
    private const uint MoveMarked = 8;

    private static readonly Dictionary<int, FakeSheetMove> Sheets = new()
    {
        [Tackle] = new("Placaje", "normal", "físico", 40, 100, 35, 35, "Golpea con el cuerpo."),
        [Harden] = new("Refugio", "agua", "estado", 0, 0, 40, 40, "Sube la defensa."),
    };

    private int _cursor;
    private int _marked;
    private bool _marking;

    public const int Tackle = 33;
    public const int Harden = 106;

    /// <summary>A move a Pokémon knows, as the screen keeps it: the move's number and its own PP.</summary>
    public sealed record KnownMove(int Number, int Left, int Maximum);

    /// <summary>The moves' words are in the cartridge once the data open.</summary>
    private void WriteMoveWords()
    {
        _rom.AddText(TextsFile, DataBank, CancelEntry, "Cancelar");
        FakeMoveWords.WriteSheetMoves(_rom, Sheets.Select(sheet => (sheet.Key, sheet.Value)).ToList(), new Dictionary<int, string>());
        FakeMoveWords.WriteForgetMoveScreen(_rom, "Olvidar", "No aprender", null);
    }

    private void WriteMoves(Datum datum)
    {
        for (var place = 0; place < MovePlaces; place++)
        {
            var move = place < datum.Moves.Count ? datum.Moves[place] : new KnownMove(0, 0, 0);
            _memory.WriteUInt16(_applicationAddress + (uint)(MovesAddress + (2 * place)), (ushort)move.Number);
            _memory.Write(_applicationAddress + (uint)(PpAddress + place), (byte)move.Left);
            _memory.Write(_applicationAddress + (uint)(MaximumPpAddress + place), (byte)move.Maximum);
        }

        _memory.Write(_applicationAddress + CursorAddress, (byte)(_cursor | (_marked << 4)));
    }

    private void ResetSelection()
    {
        _cursor = 0;
        _marked = 0;
    }

    /// <summary>A on the page: the screen sets the selection up and then selects the first move.</summary>
    public void SelectFirstMove()
    {
        Press(Pad.A, SettingUpSelection);
        _cursor = 0;
        Press(0, MoveSelected);
    }

    /// <summary>A direction on the selected moves goes on until the move named is the one selected.</summary>
    public void MoveSelectionTo(ushort button, string name)
    {
        var step = _marking ? MoveMarked : MoveSelected;
        var target = PlaceOf(name);
        while (_cursor != target)
        {
            _cursor = (_cursor + (button == Pad.Down ? 1 : CancelPlace)) % (CancelPlace + 1);
            Press(button, step);
        }
    }

    /// <summary>A on the move selected: it is marked to change its place.</summary>
    public void Mark()
    {
        _marked = _cursor;
        _marking = true;
        Press(Pad.A, MoveMarked);
    }

    /// <summary>One press of a direction on the selected moves: the cursor goes to this place, which the game decides.</summary>
    public void Go(ushort button, int place)
    {
        _cursor = place;
        Press(button, _marking ? MoveMarked : MoveSelected);
    }

    /// <summary>A on the entry that leaves: the selection is put away and the page is chosen again.</summary>
    public void LeaveWithTheEntry()
    {
        _marking = false;
        Press(Pad.A, PuttingAwaySelection);
        Press(0, Choosing);
    }

    /// <summary>B on a marked move: it stays where it was, and the move is selected again.</summary>
    public void Unmark()
    {
        _marking = false;
        Press(Pad.B, MoveMarked);
        Press(0, MoveSelected);
    }

    /// <summary>With a move marked, the player goes to another and presses A: the game swaps both, and the selection comes back.</summary>
    public void ChangePlaceWith(string name)
    {
        var target = PlaceOf(name);
        while (_cursor != target)
        {
            var down = _cursor < target;
            _cursor += down ? 1 : -1;
            Press(down ? Pad.Down : Pad.Up, MoveMarked);
        }

        var moves = this[_shown].Moves;
        (moves[_marked], moves[_cursor]) = (moves[_cursor], moves[_marked]);
        Press(Pad.A, MoveMarked);
        _marking = false;
        Press(0, MoveSelected);
    }

    /// <summary>B: the selection is put away and the page is chosen again, with the cursor where it was left.</summary>
    public void LeaveSelection()
    {
        _marking = false;
        Press(Pad.B, PuttingAwaySelection);
        Press(0, Choosing);
    }

    // A button down for a frame and then the same step for another with every button up, as the game's frames.
    private void Press(ushort button, uint step)
    {
        _frames.ReleaseButtons();
        if (button != 0)
        {
            _frames.SetButtons(button, button, button);
        }

        Frame(step);
        _frames.ReleaseButtons();
        Frame(step);
    }

    private int PlaceOf(string name) => this[_shown].Moves.FindIndex(move => Sheets[move.Number].Name == name);

}
