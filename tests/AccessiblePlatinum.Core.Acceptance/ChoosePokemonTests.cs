using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the scenarios of choosing a Pokémon don't show: short lists, uses that ask nothing, the cartridge's rarer data, and what can't be read.</summary>
public sealed class ChoosePokemonTests
{
    private const string Question = "¿Quién?";
    private const string Turtwig = "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 1";
    private const string Able = "¿Quién? Turtwig, Vale, nivel 5, macho, 1 de 1";
    private const string Unable = "¿Quién? Turtwig, No vale, nivel 5, macho, 1 de 1";
    private const string Unreadable = "¿Quién? No puedo leer la memoria del juego";
    private const ushort Hm08 = 427;

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private TeamGame _team = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        _team = new TeamGame(_tool.Memory, _tool.Rom, frames, new FieldSystem(_tool.Memory), new TextBoxGame(_tool.Memory, frames));
        _team.Add("Turtwig", 5, "male", 17, 23);
        _team.SetPanelWords("Vale", "No vale", "Ya lo sabe", "Sirve", "No sirve");
        _team.SetLeaveWord("Salir");
        _tool.Start();
    }

    [Test]
    public void ATradeAsksForAPokemon()
    {
        _team.OpenFor(TeamUse.Trade, Question, 0);

        Assert.That(Last, Is.EqualTo($"{Question} {Turtwig}"));
    }

    [Test]
    public void AListOfMovesCountsOnlyTheMovesThePokemonKnowsAndDoesntWrap()
    {
        _team.OpenFor(TeamUse.UseItem, Question, 0);
        _team.OpenMoves("¿Cuál?", new[] { "Soplido", "Pisotón" }, "Soplido");
        Assert.That(Last, Is.EqualTo("¿Cuál? Soplido, 1 de 2"));

        _team.PressInMenu(Pad.Down, "Pisotón");
        _team.PressInMenu(Pad.Down, "Pisotón");

        Assert.That(Heard("Pisotón, 2 de 2"), Is.EqualTo(2));
    }

    [Test]
    public void AnItemThatAsksNothingIsHeardOnlyByItsMessage()
    {
        _team.OpenFor(TeamUse.UseItem, string.Empty, 0);
        NothingWasSaid();

        _team.SayAfterUsing("Todos bien.");
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Skip(_tool.MessagesAtStart).Select(said => said.Text), Is.EqualTo(new[] { "Todos bien.", "Todos bien." }));
    }

    [TestCase(TeamUse.BackToTeach)]
    [TestCase(TeamUse.BackFromACandy)]
    public void ComingBackFromForgettingAMoveSaysOnlyTheMessage(TeamUse use)
    {
        _team.ComeBackToTeach("¿Lo dejamos?", use);

        Assert.That(_speech.Said.Skip(_tool.MessagesAtStart).Select(said => said.Text), Is.EqualTo(new[] { "¿Lo dejamos?" }));
    }

    [Test]
    public void TheCursorOnTheButtonUnderAMessageSaysNothing()
    {
        _team.OpenFor(TeamUse.UseItem, Question, 0);

        _team.SayAfterUsing("No pasa nada.");

        Assert.That(Heard("Salir"), Is.Zero);
    }

    [TestCase((ushort)16, "male", true)]
    [TestCase((ushort)16, "female", false)]
    [TestCase((ushort)17, "male", false)]
    [TestCase((ushort)17, "female", true)]
    [TestCase((ushort)7, "none", true)]
    public void AStoneMayWorkOnOneGenderOnly(ushort method, string gender, bool works)
    {
        _team[0].StoneMethod = method;
        _team[0].Gender = gender switch { "male" => 0, "female" => 1, _ => 2 };
        _team[0].EvolvesWithTheStone = true;

        _team.OpenFor(TeamUse.Stone, Question, 0);

        Assert.That(Last, Does.StartWith($"¿Quién? Turtwig, {(works ? "Sirve" : "No sirve")}, nivel 5"));
    }

    [TestCase(386, 3, 498, TestName = "DeoxysFormHasItsOwnMoves")]
    [TestCase(413, 2, 500, TestName = "WormadamFormHasItsOwnMoves")]
    [TestCase(487, 1, 501, TestName = "GiratinaFormHasItsOwnMoves")]
    [TestCase(492, 1, 502, TestName = "ShayminFormHasItsOwnMoves")]
    [TestCase(479, 5, 507, TestName = "RotomFormHasItsOwnMoves")]
    [TestCase(422, 1, null, TestName = "AnotherSpeciesFormLearnsWhatItsSpeciesDoes")]
    public void AFormIsRead(int species, int form, int? member)
    {
        _team[0].Species = species;
        _team[0].Form = (byte)form;
        _team[0].SpeciesDataMember = member;
        _team[0].LearnsTheMachine = true;

        _team.OpenFor(TeamUse.Teach, Question, 0);

        Assert.That(Last, Is.EqualTo(Able));
    }

    [TestCase(true, Able)]
    [TestCase(false, Unable)]
    public void TheLastHmIsReadToo(bool learns, string expected)
    {
        _team.ItemInUse = Hm08;
        _team[0].LearnsTheMachine = learns;

        _team.OpenFor(TeamUse.Teach, Question, 0);

        Assert.That(Last, Is.EqualTo(expected));
    }

    [Test]
    public void AStoneDoesntWorkOnAnEgg()
    {
        _team[0].IsEgg = true;
        _team[0].EvolvesWithTheStone = true;

        _team.OpenFor(TeamUse.Stone, Question, 0);

        Assert.That(Last, Is.EqualTo("¿Quién? Huevo, No sirve, 1 de 1"));
    }

    [Test]
    public void TheButtonThatLeavesHasNoPanelWord()
    {
        _team.OpenFor(TeamUse.Teach, Question, 0);

        _team.Press(Pad.Down, TeamGame.LeaveCursor);

        Assert.That(Last, Is.EqualTo("Salir"));
    }

    [TestCase(TeamUse.Teach)]
    [TestCase(TeamUse.Stone)]
    public void AWordThatCantBeReadMakesTheEntryUnreadable(TeamUse use)
    {
        // An egg's word comes from no table: only the word itself is missing.
        _team[0].IsEgg = true;
        _tool.Rom.Readable = false;

        _team.OpenFor(use, Question, 0);

        Assert.That(Last, Is.EqualTo(Unreadable));
    }

    [TestCase(TeamUse.Teach)]
    [TestCase(TeamUse.Stone)]
    public void ASpeciesWithNoDataMakesTheEntryUnreadable(TeamUse use)
    {
        _team.Tamper = memory => memory.WriteUInt16(_team.ApplicationAddress + 0x704 + 0x04, 0x7FFF);

        _team.OpenFor(use, Question, 0);

        Assert.That(Last, Is.EqualTo(Unreadable));
    }

    [Test]
    public void AQuestionThatCantBeReadLeavesTheEntry()
    {
        _team.Tamper = memory => memory.WriteUInt32(_team.ApplicationAddress + 0x6A4, 0);

        _team.OpenFor(TeamUse.Person, Question, 0);

        Assert.That(Last, Is.EqualTo(Turtwig));
    }

    [Test]
    public void APartyThatCantBeReadMakesTheEntryUnreadable()
    {
        _team.Tamper = memory => memory.Forget(_team.PartyAddress + 8);

        _team.OpenFor(TeamUse.Teach, Question, 0);

        Assert.That(Last, Is.EqualTo(Unreadable));
    }

    [Test]
    public void NoYesNoOnceItsWindowIsEmptied()
    {
        _team.Tamper = memory => memory.WriteUInt32(_team.AnswerWindowAddress, 0);
        _team.OpenFor(TeamUse.Teach, Question, 0);

        _team.OpenYesNo(new[] { "Vale", "Paso" }, "Vale");

        Assert.That(Heard("Vale, 1 de 2"), Is.Zero);
    }

    [Test]
    public void NoYesNoInAnotherState()
    {
        _team.OpenFor(TeamUse.Teach, Question, 0);
        _team.Tamper = memory => memory.WriteUInt32(_team.ManagerAddress + 0x14, 24);

        _team.OpenYesNo(new[] { "Vale", "Paso" }, "Vale");

        Assert.That(Heard("Vale, 1 de 2"), Is.Zero);
    }

    private string Last => _speech.Said.Last().Text;

    private void NothingWasSaid() => Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
