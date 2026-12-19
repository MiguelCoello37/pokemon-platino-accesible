using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the moves page does that its scenarios don't show: the entry that leaves, one move only, and the contest page.</summary>
public sealed class PokemonDataMovesTests
{
    private const byte MovesPage = 3;
    private const byte ContestMovesPage = 5;
    private const int LeaveEntry = 4;

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private PokemonDataGame _data = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        var field = new FieldSystem(_tool.Memory);
        var team = new TeamGame(_tool.Memory, _tool.Rom, frames, field, new TextBoxGame(_tool.Memory, frames));
        _data = new PokemonDataGame(_tool.Memory, _tool.Rom, frames, field, team);
        team.Add("Turtwig", 5, "male", 17, 23);
        team.Add("Starly", 3, "female", 14, 14);
        _tool.Start();
    }

    [Test]
    public void TheEntryThatLeavesIsHeardWithTheScreensWord()
    {
        OpenTheMoves(0);
        _data.SelectFirstMove();

        _data.Go(Pad.Up, LeaveEntry);

        Assert.That(Last, Is.EqualTo("Cancelar"));
    }

    [Test]
    public void LeavingWithTheEntrySaysThePageAgain()
    {
        OpenTheMoves(0);
        _data.SelectFirstMove();
        _data.Go(Pad.Up, LeaveEntry);

        _data.LeaveWithTheEntry();

        Assert.That(Last, Does.StartWith("Movimientos. Turtwig").And.Contain("Placaje, tipo normal, 30 de 35 PP. Refugio, tipo agua, 40 de 40 PP"));
    }

    [Test]
    public void WithOneMoveTheCursorGoesRoundThroughTheEntry()
    {
        OpenTheMoves(1);
        _data.SelectFirstMove();

        _data.Go(Pad.Down, LeaveEntry);
        Assert.That(Last, Is.EqualTo("Cancelar"));

        _data.Go(Pad.Down, 0);
        Assert.That(Last, Does.StartWith("Placaje, tipo normal, físico"));
    }

    [Test]
    public void LeavingTheMarkSaysTheMoveAtTheCursorWithNoChangeOfOrder()
    {
        OpenTheMoves(0);
        _data.SelectFirstMove();
        _data.Mark();

        _data.Unmark();

        Assert.That(Last, Does.StartWith("Placaje, tipo normal, físico"));
        _data.LeaveSelection();
        Assert.That(Last, Does.Contain("Placaje, tipo normal, 30 de 35 PP. Refugio, tipo agua, 40 de 40 PP"));
    }

    [Test]
    public void TSaysTheWholeMovesPageAgain()
    {
        OpenTheMoves(0);
        var page = Last;

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Last, Is.EqualTo(page));
        Assert.That(_speech.Said.Last().Interrupt, Is.True);
    }

    [Test]
    public void TSaysTheSelectedMoveAgain()
    {
        OpenTheMoves(0);
        _data.SelectFirstMove();
        var sheet = Last;

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Last, Is.EqualTo(sheet));
    }

    [Test]
    public void JKAndLGoThroughTheDataOfTheSelectedMove()
    {
        OpenTheMoves(0);
        _data.SelectFirstMove();

        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(Last, Is.EqualTo("Placaje"));
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(Last, Is.EqualTo("tipo normal"));
        _tool.Press(Shortcut.SelectedPlace, held: false);
        Assert.That(Last, Is.EqualTo("tipo normal"));
        _tool.Press(Shortcut.PreviousPlace, held: false);
        Assert.That(Last, Is.EqualTo("Placaje"));
    }

    [Test]
    public void EmptyPlacesAreNotSaid()
    {
        OpenTheMoves(1);

        Assert.That(Last, Does.Contain("Placaje, tipo normal, 35 de 35 PP").And.Not.Contain("Refugio"));
        Assert.That(Last, Does.EndWith("35 de 35 PP"));
    }

    [Test]
    public void TheContestPageSaysItsTitleAloneWhateverTheSteps()
    {
        OpenTheMoves(0);
        _data.ChangePage(Pad.Right, ContestMovesPage);
        var heard = _speech.Said.Count;

        _data.SelectFirstMove();

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void AMoveTheScreenCannotReadIsHeardAsUnreadable()
    {
        OpenTheMoves(0);
        _data[0].Moves[0] = new PokemonDataGame.KnownMove(PokemonDataGame.Harden + 1, 1, 1);

        _data.SelectFirstMove();

        Assert.That(Last, Is.EqualTo("No puedo leer la memoria del juego"));
    }

    private void OpenTheMoves(int slot)
    {
        _data.Open(slot);
        _data.ChangePage(Pad.Right, MovesPage);
    }

    private string Last => _speech.Said.Last().Text;
}
