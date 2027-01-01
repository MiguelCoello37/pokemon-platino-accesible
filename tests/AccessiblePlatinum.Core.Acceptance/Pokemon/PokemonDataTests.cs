using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: other data, other pages and data that can't be read.</summary>
public sealed class PokemonDataTests
{
    private const string Unreadable = "No puedo leer la memoria del juego";
    private const byte NotesPage = 1;
    private const byte ContestMovesPage = 5;
    private const byte LeavingPage = 7;
    private const uint LevelOffset = 0x262;

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private TeamGame _team = null!;
    private PokemonDataGame _data = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        var field = new FieldSystem(_tool.Memory);
        _team = new TeamGame(_tool.Memory, _tool.Rom, frames, field, new TextBoxGame(_tool.Memory, frames));
        _data = new PokemonDataGame(_tool.Memory, _tool.Rom, frames, field, _team);
        _team.Add("Turtwig", 5, "male", 17, 23);
        _team.Add("Starly", 3, "female", 14, 14);
        _tool.Start();
    }

    [Test]
    public void TheHalfWrittenChangeOfPokemonSaysNothing()
    {
        _data.Open(0);
        var heard = _speech.Said.Count;

        _data.ChangePokemon(Pad.Down, 1);

        Assert.That(_speech.Said.Skip(heard).Select(said => said.Text), Has.Exactly(1).StartsWith("Info. Starly, nivel 3, hembra"));
        Assert.That(_speech.Said.Skip(heard).Count(), Is.EqualTo(1));
    }

    [Test]
    public void DataThatCloseBeforeTheirPageIsSaidStopNothing()
    {
        // Never the same level twice in a row, as while the game is still writing the page.
        byte level = 1;
        _data.Tamper = (memory, _, application) => memory.Write(application + LevelOffset, level++);
        _data.Open(0);
        var silences = _speech.Silences.Count;

        _data.Close();

        Assert.That(_speech.Said.Select(said => said.Text), Has.None.StartsWith("Info."));
        Assert.That(_speech.Silences, Has.Count.EqualTo(silences));
    }

    // The data type, the mode and the back pointer.
    [TestCase(true, 0x11u, 2u)]
    [TestCase(true, 0x12u, 2u)]
    [TestCase(false, 0x24Cu, 0x02199F00u)]
    public void NoDataOfAnotherKind(bool inArguments, uint offset, uint value)
    {
        _data.Tamper = (memory, arguments, application) =>
        {
            if (inArguments)
            {
                memory.Write(arguments + offset, (byte)value);
            }
            else
            {
                memory.WriteUInt32(application + offset, value);
            }
        };

        _data.Open(0);

        Assert.That(_speech.Said.Select(said => said.Text), Has.None.StartsWith("Info."));
    }

    [Test]
    public void TheMarksOfThePlayerAreOneDatum()
    {
        _data[0].Markings = 0b010001;
        _data[0].Pokerus = 1;

        _data.Open(0);

        Assert.That(Last, Does.Contain("objeto: Baya Aranja, Pokérus, marcas: círculo, estrella. N.º 387"));
    }

    [Test]
    public void TwoTypesNoItemAndNoNumber()
    {
        _data.SinnohNumbers.Clear();

        _data.Open(1);

        Assert.That(Last, Does.Contain("objeto: No. N.º ???, especie: Starly, tipo: normal y volador"));
    }

    [Test]
    public void TheNationalPokedexGivesTheSpeciesNumber()
    {
        _data.PokedexMode = 1;

        _data.Open(1);

        Assert.That(Last, Does.Contain("N.º 396"));
    }

    [Test]
    public void SinnohsPokedexGivesItsOwnNumber()
    {
        _data.Open(1);

        Assert.That(Last, Does.Contain("N.º 010"));
    }

    [Test]
    public void NothingIsLeftToTheNextLevelAtTheLast()
    {
        _team.Add("Turtwig", 100, "male", 17, 23);

        _data.Open(2);

        Assert.That(Last, Does.EndWith("para el siguiente nivel 0"));
    }

    [Test]
    public void APageWithoutDataHasNothingToGoThrough()
    {
        _data.Open(0);
        _data.ChangePage(Pad.Right, ContestMovesPage);
        var heard = _speech.Said.Count;

        _tool.Press(Shortcut.NextPlace, held: false);
        _tool.Press(Shortcut.PreviousPlace, held: false);
        _tool.Press(Shortcut.SelectedPlace, held: false);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Last, Is.EqualTo("Movimientos de concurso"));
    }

    [Test]
    public void ThePageThatLeavesIsHeardWithItsWord()
    {
        _data.Open(0);

        _data.ChangePage(Pad.Right, LeavingPage);

        Assert.That(Last, Is.EqualTo("Cerrar"));
    }

    [Test]
    public void WordsThatCannotBeReadEndInAMessage()
    {
        _data[0].Ball = 63;

        _data.Open(0);

        Assert.That(Last, Is.EqualTo(Unreadable));
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(Last, Is.EqualTo(Unreadable));
    }

    [Test]
    public void APokemonOfASpecialEggHasNoFavouriteFlavour()
    {
        _data[0].Fateful = true;
        _data[0].EggLocation = 5;

        _data.Open(0);
        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Does.StartWith("Notas del entrenador.").And.Contain("Naturaleza alegre.").And.EndWith("Le gusta correr."));
    }

    [Test]
    public void AFatefulPokemonThatWasNotAnEggStillHasIt()
    {
        _data[0].Fateful = true;

        _data.Open(0);
        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Does.EndWith("Le gustan los dulces."));
    }

    [Test]
    public void APokemonWithoutAFavouriteFlavourSaysSo()
    {
        _data[0].Flavour = PokemonDataGame.NoFlavour;

        _data.Open(0);
        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Does.EndWith("Le gusta correr. No tiene gustos."));
    }

    [Test]
    public void AnEggsNotesAreHeardAsTheirTitleAlone()
    {
        _data[0].IsEgg = true;
        _data.Open(0);

        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Is.EqualTo("Notas del entrenador"));
        var heard = _speech.Said.Count;
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void ANatureThatDoesNotExistHasNoSentence()
    {
        _data[0].ShownNature = 30;
        _data.Open(0);

        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Does.EndWith(". Le gusta correr. Le gustan los dulces."));
        Assert.That(Last, Does.Not.Contain("Naturaleza"));
    }

    [Test]
    public void NotesWhoseDataDoNotAddUpAreNotGuessed()
    {
        _data[0].CorruptBlocks = true;
        _data.Open(0);

        _data.ChangePage(Pad.Right, NotesPage);

        Assert.That(Last, Is.EqualTo(Unreadable));
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(Last, Is.EqualTo(Unreadable));
    }

    [Test]
    public void OtherPagesDoNotNeedThePokemonsBlocks()
    {
        _data[0].CorruptBlocks = true;

        _data.Open(0);

        Assert.That(Last, Does.StartWith("Info. Turtwig"));
    }

    private string Last => _speech.Said.Last().Text;
}
