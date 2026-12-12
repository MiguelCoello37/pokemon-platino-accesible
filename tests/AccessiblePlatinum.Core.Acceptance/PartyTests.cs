using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a team screen open for something else, or one that can't be read.</summary>
public sealed class PartyTests
{
    private const string Turtwig = "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 1";
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private PartyGame _party = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        _party = new PartyGame(_tool.Memory, _tool.Rom, new GameFrames(_tool.Memory, _tool), new FieldSystem(_tool.Memory));
        _party.Add("Turtwig", 5, "male", 17, 23);
        _tool.Start();
    }

    [Test]
    public void TheStartMenusTeamScreenIsHeard()
    {
        _party.Appear(0);

        Assert.That(Heard(Turtwig), Is.EqualTo(1));
    }

    [Test]
    public void NothingWithAnotherMode()
    {
        _party.Mode = 5;
        _party.Appear(0);

        NothingWasSaid();
    }

    [TestCase(0x14u, 32u, TestName = "NothingWhileItFadesOut")]
    [TestCase(0x14u, 33u, TestName = "NothingOnceItHasFadedOut")]
    [TestCase(0x1Cu, 0x02199F00u, TestName = "NothingWhenTheDataIsNotTheRunningScreens")]
    public void NothingWithAnotherManager(uint offset, uint value)
    {
        _party.Tamper = memory => memory.WriteUInt32(_party.ManagerAddress + offset, value);
        _party.Appear(0);

        NothingWasSaid();
    }

    [Test]
    public void NothingWithTheCursorOnAnEmptySlot()
    {
        _party.Appear(1);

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
        _party[0].Status = (ushort)icon;
        _party.Appear(0);

        Assert.That(Heard($"Turtwig, nivel 5, macho, 17 de 23 PS, {condition}, 1 de 1"), Is.EqualTo(1));
    }

    [Test]
    public void AHiddenGenderIsTheOneInTheName()
    {
        _party[0].Name = "Nidoran♀";
        _party[0].HidesGender = true;
        _party.Appear(0);

        Assert.That(Heard("Nidoran, nivel 5, hembra, 17 de 23 PS, 1 de 1"), Is.EqualTo(1));
    }

    [Test]
    public void ANameThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _party.Tamper = memory => memory.WriteUInt32(_party.ApplicationAddress + 0x704, 0);
        _party.Appear(0);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void AButtonWordThatCantBeReadIsSaidAsMemoryUnreadable()
    {
        _tool.Rom.Readable = false;
        _party.Appear(_party.LeaveButtonCursor);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void TInterrupts()
    {
        _party.Appear(0);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Turtwig, true)));
    }

    [TestCase(MessageId.Fainted, "fainted")]
    [TestCase(MessageId.HoldsItem, "holds an item")]
    [TestCase(MessageId.Egg, "Egg")]
    public void TheNewWordsInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en"), Is.EqualTo(expected));

    private void NothingWasSaid() => Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
