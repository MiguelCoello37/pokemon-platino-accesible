using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the PC's menus may hold that the scenarios don't show: messages the story doesn't have heard, marks, unreadable texts.</summary>
public sealed class PcMenuTests
{
    private const string Starly = "Starly, nivel 20, hembra, sin objeto, 1 de 2";
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private PcGame _pc = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        var field = new FieldSystem(_tool.Memory);
        var team = new TeamGame(_tool.Memory, _tool.Rom, frames, field, new TextBoxGame(_tool.Memory, frames));
        team.Add("Starly", 20, "female", 52, 52);
        team.Add("Turtwig", 5, "male", 17, 23);
        _pc = new PcGame(_tool.Memory, _tool.Rom, frames, field, team);
        _tool.Start();
    }

    [Test]
    public void AMessageTheStoryDoesNotHaveHeardIsSilent()
    {
        _pc.Appear(0);
        var said = _speech.Said.Count;

        _pc.WriteMessage(12, "¿Continuar operaciones?");

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void TheStatementUnderTheMenuIsSilent()
    {
        _pc.OpenMenu(0, "Starly está seleccionado", "Depositar");

        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain("Starly está seleccionado"));
    }

    [Test]
    public void AMarkTogglesBackAndForthInItsWords()
    {
        _pc.OpenMarks(0, "Marca tu Pokémon", "Triángulo");

        _pc.ToggleMark("Triángulo");
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Triángulo, marcado, 2 de 8"));

        _pc.ToggleMark("Triángulo");
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Triángulo, sin marcar, 2 de 8"));
    }

    [Test]
    public void AMessageThatEndsItsSentenceIsNotGivenAnotherFullStop()
    {
        _pc.OpenMarks(0, "Marca tu Pokémon.", "Círculo");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Marca tu Pokémon. Círculo, sin marcar, 1 de 8"));
    }

    [Test]
    public void ALabelThatCannotBeReadIsUnreadable()
    {
        _pc.OpenMenu(0, "Starly está seleccionado", "Depositar");
        _tool.Rom.Readable = false;

        _pc.PressInMenu(Pad.Down, "Datos");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    [Test]
    public void AMessageThatCannotBeReadIsUnreadable()
    {
        _pc.Appear(0);
        _pc.Tamper = memory => memory.WriteUInt32(_pc.FormattedStringAddress, 0);

        _pc.WriteMessage(6, "No puedes quedarte sin Pokémon");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    [Test]
    public void TheWindowSaysItsEntryAgainOnceTheMenuIsGone()
    {
        _pc.OpenMenu(0, "Starly está seleccionado", "Depositar");

        _pc.CloseMenu(0);

        Assert.That(_speech.Said.Count(said => said.Text == Starly), Is.EqualTo(2));
    }

    [Test]
    public void AMessageThatStaysUnreadableIsSaidOnce()
    {
        _pc.Appear(0);
        _pc.Tamper = memory => memory.WriteUInt32(_pc.FormattedStringAddress, 0);
        _pc.WriteMessage(6, "No puedes quedarte sin Pokémon");
        var said = _speech.Said.Count;

        _pc.WriteMessage(6, "No puedes quedarte sin Pokémon");

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [TestCase(0, TestName = "AMenuWithNoItemsIsSilent")]
    [TestCase(9, TestName = "AMenuWithTooManyItemsIsSilent")]
    public void AMenuWithAnImpossibleCountIsSilent(int count)
    {
        _pc.Appear(0);
        var said = _speech.Said.Count;
        _pc.Tamper = memory => memory.Write(_pc.ApplicationAddress + 0x95, (byte)count);

        _pc.OpenMenu(0, "Starly está seleccionado", "Depositar");

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void AMenuInAnotherModeOfThePcIsSilent()
    {
        _pc.Mode = PcGame.MovePokemonMode;
        _pc.Appear(0);

        _pc.OpenMenu(0, "Starly está seleccionado", "Depositar");

        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain("Depositar, 1 de 5"));
    }

    [Test]
    public void TheMarksAndTheEmptyPlaceHaveTheirEnglishWords()
    {
        Assert.That(Messages.Text(MessageId.PcMarkCircle, "en"), Is.EqualTo("Circle"));
        Assert.That(Messages.Text(MessageId.PcMarkUnset, "en"), Is.EqualTo("not set"));
        Assert.That(Messages.Text(MessageId.PcEmptyPlace, "en"), Is.EqualTo("Empty"));
    }
}
