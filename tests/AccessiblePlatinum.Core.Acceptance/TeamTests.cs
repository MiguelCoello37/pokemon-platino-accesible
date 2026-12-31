using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a team screen open for something else, or one that can't be read.</summary>
public sealed class TeamTests
{
    private const string Turtwig = "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 1";
    private const string Question = "¿Qué hacer con Turtwig?";
    private const string Unreadable = "No puedo leer la memoria del juego";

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
        _tool.Start();
    }

    [Test]
    public void TheStartMenusTeamScreenIsHeard()
    {
        _team.Appear(0);

        Assert.That(Heard(Turtwig), Is.EqualTo(1));
    }

    [Test]
    public void NothingWithAnotherMode()
    {
        _team.Mode = (byte)TeamUse.Contest;
        _team.Appear(0);

        NothingWasSaid();
    }

    [TestCase(0x14u, 32u, TestName = "NothingWhileItFadesOut")]
    [TestCase(0x14u, 33u, TestName = "NothingOnceItHasFadedOut")]
    [TestCase(0x1Cu, 0x02199F00u, TestName = "NothingWhenTheDataIsNotTheRunningScreens")]
    public void NothingWithAnotherManager(uint offset, uint value)
    {
        _team.Tamper = memory => memory.WriteUInt32(_team.ManagerAddress + offset, value);
        _team.Appear(0);

        NothingWasSaid();
    }

    [Test]
    public void NothingWithTheCursorOnAnEmptySlot()
    {
        _team.Appear(1);

        NothingWasSaid();
    }

    [TestCase(1, "paralizado")]
    [TestCase(2, "congelado")]
    [TestCase(3, "dormido")]
    [TestCase(4, "envenenado")]
    [TestCase(5, "quemado")]
    [TestCase(6, "debilitado")]
    public void EachStatusIconHasItsCondition(int icon, string condition)
    {
        _team[0].Status = (ushort)icon;
        _team.Appear(0);

        Assert.That(Heard($"Turtwig, nivel 5, macho, 17 de 23 PS, {condition}, 1 de 1"), Is.EqualTo(1));
    }

    [Test]
    public void AHiddenGenderIsTheOneInTheName()
    {
        _team[0].Name = "Nidoran♀";
        _team[0].HidesGender = true;
        _team.Appear(0);

        Assert.That(Heard("Nidoran, nivel 5, hembra, 17 de 23 PS, 1 de 1"), Is.EqualTo(1));
    }

    [Test]
    public void ANameThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _team.Tamper = memory => memory.WriteUInt32(_team.ApplicationAddress + 0x704, 0);
        _team.Appear(0);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void AButtonWordThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _tool.Rom.Readable = false;
        _team.Appear(TeamGame.LeaveCursor);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void TInterrupts()
    {
        _team.Appear(0);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Turtwig, true)));
    }

    [TestCase(MessageId.Fainted, "fainted")]
    [TestCase(MessageId.HoldsItem, "holds an item")]
    [TestCase(MessageId.Egg, "Egg")]
    public void TheNewWordsInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en"), Is.EqualTo(expected));

    [Test]
    public void AQuestionGoesBeforeItsOptionInEnglish() =>
        Assert.That(Messages.Text(MessageId.Asked, "en", "What?", "Summary, 1 of 4"), Is.EqualTo("What? Summary, 1 of 4"));

    // The start menu back in the very frame the team screen goes, the worst case for the order of the two (plan core/st-52, D3).
    [Test]
    public void LeavingTheScreenDoesntCutTheStartMenusOption()
    {
        var frames = new GameFrames(_tool.Memory, _tool);
        var field = new FieldSystem(_tool.Memory);
        var startMenu = new StartMenuGame(_tool.Memory, new TextBoxGame(_tool.Memory, frames), frames, field);
        var team = new TeamGame(_tool.Memory, _tool.Rom, frames, field, new TextBoxGame(_tool.Memory, frames));
        team.Add("Turtwig", 5, "male", 17, 23);
        startMenu.Appear("Mapa", keepPage: false);
        startMenu.ChooseAndGoToAnotherScreen();
        team.Appear(0);

        RunningScreen.Show(_tool.Memory, field.Address);
        startMenu.Press(Pad.B, "Mochila");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Mochila"));
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.False);
    }

    [Test]
    public void NoMenuOverFreedOptions()
    {
        _team.Appear(0);
        _team.Tamper = memory => memory.WriteUInt32(_team.ApplicationAddress + 0x6FC, _team.ApplicationAddress);
        _team.OpenMenu(Question, "Datos");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Turtwig));
    }

    [Test]
    public void NoMenuInTheWindowOfTheOtherState()
    {
        _team.Appear(0);
        _team.Tamper = memory => memory.WriteUInt32(_team.ManagerAddress + 0x14, 15);
        _team.OpenMenu(Question, "Datos");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Turtwig));
    }

    [Test]
    public void APressPastAnEndOfAMenuThatWrapsSaysNothing()
    {
        _team.Appear(0);
        _team.OpenMenu(Question, "Datos");
        var said = _speech.Said.Count;

        _team.PressInMenu(Pad.Up, "Datos");

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void CancellingTheChangeOfOrderSaysThePokemonAgain()
    {
        _team.Appear(0);
        _team.OpenMenu(Question, "Mover");
        _team.ChooseToMove("¿Adónde?");

        _team.CancelMove();

        Assert.That(_speech.Said.Last(), Is.EqualTo((Turtwig, true)));
    }

    [Test]
    public void TInterruptsInAMenu()
    {
        _team.Appear(0);
        _team.OpenMenu(Question, "Datos");

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Datos, 1 de 4", true)));
    }

    [Test]
    public void TWhileMovingSaysThePokemon()
    {
        _team.Appear(0);
        _team.OpenMenu(Question, "Mover");
        _team.ChooseToMove("¿Adónde?");

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Turtwig, true)));
    }

    [TestCase(3u, TestName = "TSaysTheRefusalOfAFieldMove")]
    [TestCase(23u, TestName = "TSaysAnotherMessageOfTheScreen")]
    public void TOverAMessageSaysThePage(uint state)
    {
        const string message = "No puedes usarlo aquí.";
        _team.Appear(0);
        _team.OpenMenu(Question, "Datos");
        _team.Say(message, state);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((message, true)));
    }

    [Test]
    public void TSaysThePageAndThenItsAnswer()
    {
        _team.AskToSwap(0, Question, new[] { "Vale", "Paso" }, "Vale");
        var said = _speech.Said.Count;

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Skip(said), Is.EqualTo(new[] { (Question, true), ("Vale, 1 de 2", false) }));
    }

    // What is still heard then is of before the screen, and it stops all the same.
    [Test]
    public void AScreenThatClosesBeforeSayingAnythingOfItsOwnStopsWhatIsHeard()
    {
        const string message = "¿Lo dejamos?";
        _team.ComeBackToTeach(message);
        var said = _speech.Said.Count;
        var silences = _speech.Silences.Count;

        _team.Close(Pad.B);

        Assert.That(_speech.Said.Skip(_tool.MessagesAtStart).Select(each => each.Text), Is.EqualTo(new[] { message }));
        Assert.That(_speech.Said, Has.Count.EqualTo(said));
        Assert.That(_speech.Silences, Has.Count.EqualTo(silences + 1));
    }

    [Test]
    public void NoYesNoOfTheTeamScreenOnceItsWindowIsEmptied()
    {
        // The application's layers, and the window's pointer to them left at zero from the first frame.
        _team.Tamper = memory => memory.WriteUInt32(_team.AnswerWindowAddress, 0);

        _team.AskToSwap(0, Question, new[] { "Vale", "Paso" }, "Vale");

        Assert.That(Heard("Vale, 1 de 2"), Is.Zero);
    }

    [TestCase(9u, false, TestName = "NoYesNoBeforeItsState")]
    [TestCase(10u, true, TestName = "NoYesNoOffTheApplicationsLayers")]
    public void NoYesNoOfTheTeamScreen(uint state, bool otherLayers)
    {
        _team.Tamper = memory =>
        {
            memory.WriteUInt32(_team.ManagerAddress + 0x14, state);
            if (otherLayers)
            {
                memory.WriteUInt32(_team.ApplicationAddress, 0x02199F00);
            }
        };

        _team.AskToSwap(0, Question, new[] { "Vale", "Paso" }, "Vale");

        Assert.That(Heard("Vale, 1 de 2"), Is.Zero);
    }

    private void NothingWasSaid() => Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
