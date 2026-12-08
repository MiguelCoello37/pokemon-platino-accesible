using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a moves menu that isn't one, and words that can't be read.</summary>
public sealed class MovesMenuTests
{
    private const string Tackle = "Soplido, Viento, 35 de 35 PP";

    private FakeRom _rom = null!;
    private FakeSpeech _speech = null!;
    private MovesMenuGame _menu = null!;

    [SetUp]
    public void StartTheTool()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        _rom = new FakeRom();
        _speech = new FakeSpeech();
        var tool = new ToolSession();
        var frames = new GameFrames(memory, tool);
        _menu = new MovesMenuGame(memory, _rom, new TextBoxGame(memory, frames), frames);
        _menu.SetSlot(0, "Soplido", "Viento", 35, 35);
        tool.Game = GameSession.Start(memory, _rom, _speech, new FakeTouchScreen(), "C", "es");
    }

    [Test]
    public void TheCursorShowingIsEnoughToHearTheMove()
    {
        _menu.Appear(option: null, keepPage: false);
        _menu.WriteCursor(0, 0);
        _menu.Frame();

        Assert.That(Heard(Tackle), Is.EqualTo(1));
    }

    [Test]
    public void NoMoveWhenTheSubscreenDoesntPointBackToTheBattle()
    {
        _menu.Appear(option: null, keepPage: false);
        _menu.PointSubscreenElsewhere();
        _menu.WriteCursor(0, 0);
        _menu.Frame();

        Assert.That(Heard(Tackle), Is.Zero);
    }

    [Test]
    public void NoMoveWithAnotherMenusNumber()
    {
        _menu.Appear(option: null, keepPage: false);
        _menu.WriteMenuNumber(10);
        _menu.WriteCursor(0, 0);
        _menu.Frame();

        Assert.That(Heard(Tackle), Is.Zero);
    }

    [TestCase(3, 0)]
    [TestCase(0, 2)]
    public void NothingIsSaidWithTheCursorOutOfRange(int row, int column)
    {
        _menu.Appear(option: null, keepPage: false);
        var before = _speech.Said.Count;
        _menu.WriteCursor((byte)row, (byte)column);
        _menu.Frame();

        Assert.That(_speech.Said, Has.Count.EqualTo(before));
    }

    [Test]
    public void MovingBetweenTheButtonsTwoColumnsSaysNothing()
    {
        _menu.Appear(MovesMenuGame.GoBack, keepPage: false);
        _menu.WriteCursor(2, 0);
        _menu.Frame();

        Assert.That(Heard("Volver"), Is.EqualTo(1));
    }

    [Test]
    public void WordsThatCantBeReadAreSaidAsUnreadableMemoryOnce()
    {
        _rom.Readable = false;
        _menu.Appear(option: 0, keepPage: false);
        _menu.Frame();
        _menu.Frame();

        Assert.That(Heard(Messages.Text(MessageId.MemoryUnreadable, "es")), Is.EqualTo(1));
        Assert.That(Heard(Tackle), Is.Zero);
    }

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
