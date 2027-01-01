using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the PC may hold that the scenarios don't show: another application, a cursor off the window, data that can't be read.</summary>
public sealed class PcTeamTests
{
    private const string Starly = "Starly, nivel 20, hembra, sin objeto, 1 de 2";
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private TeamGame _team = null!;
    private PcGame _pc = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        var field = new FieldSystem(_tool.Memory);
        _team = new TeamGame(_tool.Memory, _tool.Rom, frames, field, new TextBoxGame(_tool.Memory, frames));
        _team.Add("Starly", 20, "female", 52, 52);
        _team.Add("Turtwig", 5, "male", 17, 23);
        _pc = new PcGame(_tool.Memory, _tool.Rom, frames, field, _team);
        _tool.Start();
    }

    [Test]
    public void TheWindowIsHeardInEveryModeOfThePc()
    {
        _pc.Mode = PcGame.MovePokemonMode;
        _pc.Appear(0);

        Assert.That(Heard(Starly), Is.EqualTo(1));
    }

    [Test]
    public void NothingWithTheCursorInTheBox()
    {
        _pc.Close();
        _pc.Appear(0);
        var said = _speech.Said.Count;

        _pc.Close();

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void NothingWithTheCursorPastTheTeam()
    {
        _pc.Tamper = memory => memory.Write(_pc.ApplicationAddress + 0x10, 4);
        _pc.Appear(0);

        NothingWasSaid();
    }

    [TestCase(0x118u, TestName = "NothingWhenTheSessionIsNotTheArguments")]
    [TestCase(0x120u, TestName = "NothingWhenTheBoxesAreNotTheApplications")]
    [TestCase(0x124u, TestName = "NothingWhenThePartyIsNotTheApplications")]
    public void NothingWhenTheStructuresDontPointToEachOther(uint offset)
    {
        _pc.Tamper = memory => memory.WriteUInt32(_pc.ApplicationAddress + offset, _pc.ApplicationAddress);
        _pc.Appear(0);

        NothingWasSaid();
    }

    [TestCase(0u)]
    [TestCase(7u)]
    public void NothingWithATeamThatIsEmptyOrTooBig(uint count)
    {
        _pc.Tamper = memory => memory.WriteUInt32(_pc.PartyAddress + 0x04, count);
        _pc.Appear(0);

        NothingWasSaid();
    }

    [Test]
    public void NothingWhenTheRunningChildIsNotRunning()
    {
        _pc.Tamper = memory => memory.WriteUInt32(_pc.ManagerAddress + 0x10, 3);
        _pc.Appear(0);

        NothingWasSaid();
    }

    [Test]
    public void ANameThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _pc.Tamper = memory => memory.WriteUInt32(_pc.ApplicationAddress + 0x4C + 0x14, 0);
        _pc.Appear(0);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void AnItemThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _pc.GiveItem(0, 155, "Baya Aranja");
        _tool.Rom.Readable = false;
        _pc.Appear(0);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void AHiddenGenderIsTheOneInTheName()
    {
        _team[0].Name = "Nidoran♀";
        _team[0].Gender = 2;
        _pc.Appear(0);

        Assert.That(Heard("Nidoran, nivel 20, hembra, sin objeto, 1 de 2"), Is.EqualTo(1));
    }

    [Test]
    public void AnEggDoesntNeedItsName()
    {
        _team[1].IsEgg = true;
        _pc.Tamper = memory => memory.WriteUInt32(_pc.ApplicationAddress + 0x4C + 0x14, 0);
        _pc.Appear(1);

        Assert.That(Heard("Huevo, 2 de 2"), Is.EqualTo(1));
    }

    // Traced on 2026-12-19: the preview holds the previous Pokémon for a frame after the cursor moves.
    [Test]
    public void APreviewThatHasntBeenFilledYetIsNotSaid()
    {
        _pc.PreviewLag = 1;
        _pc.Appear(0);

        _pc.Press(Pad.Right, 1);

        Assert.That(Heard("Starly, nivel 20, hembra, sin objeto, 2 de 2"), Is.EqualTo(0));
        Assert.That(Heard("Turtwig, nivel 5, macho, sin objeto, 2 de 2"), Is.EqualTo(1));
    }

    [Test]
    public void TheNewEntryIsSaidOnlyOnce()
    {
        _pc.PreviewLag = 1;
        _pc.Appear(0);
        _pc.Press(Pad.Right, 1);

        _pc.Appear(1);

        Assert.That(Heard("Turtwig, nivel 5, macho, sin objeto, 2 de 2"), Is.EqualTo(1));
    }

    [Test]
    public void TInterrupts()
    {
        _pc.Appear(0);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Starly, true)));
    }

    [Test]
    public void TOnTheButtonSaysItsWord()
    {
        _pc.Appear(PcGame.ButtonPosition);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Volver", true)));
    }

    [TestCase(MessageId.NoItem, "no item")]
    [TestCase(MessageId.PcTeamBack, "Back")]
    public void TheNewWordsInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en"), Is.EqualTo(expected));

    [Test]
    public void TheItemIsNamedInEnglish() =>
        Assert.That(Messages.Text(MessageId.HoldsItemNamed, "en", "Oran Berry"), Is.EqualTo("holds Oran Berry"));

    private void NothingWasSaid() => Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
