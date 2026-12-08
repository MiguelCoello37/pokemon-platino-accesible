using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: another menu, the cursor's places, and words that can't be read.</summary>
public sealed class ActionsMenuTests
{
    private const string Page = "Hoy hace sol";

    private FakeRom _rom = null!;
    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private TextBoxGame _textBox = null!;
    private BattleSubscreenGame _subscreen = null!;
    private ActionsMenuGame _menu = null!;

    [SetUp]
    public void StartTheTool()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        _rom = new FakeRom();
        _speech = new FakeSpeech();
        _tool = new ToolSession();
        var frames = new GameFrames(memory, _tool);
        _textBox = new TextBoxGame(memory, frames);
        _subscreen = new BattleSubscreenGame(memory, _textBox, frames);
        _menu = new ActionsMenuGame(_rom, _subscreen, frames);
        _menu.SetWord("top", "Pelea");
        _menu.SetWord("bottom left", "Mochila");
        _tool.Game = GameSession.Start(memory, _rom, _speech, new FakeTouchScreen(), "C", "es");
    }

    [Test]
    public void HeardWithEachOfItsNumbers([Range(1, 8)] int number) => Assert.That(HeardWithNumber(number), Is.EqualTo(1));

    [TestCase(0)]
    [TestCase(9)]
    [TestCase(10)]
    [TestCase(11)]
    [TestCase(255)]
    public void NotHeardWithAnotherMenusNumber(int number) => Assert.That(HeardWithNumber(number), Is.Zero);

    [Test]
    public void NoActionWhenTheSubscreenDoesntPointBackToTheBattle()
    {
        _menu.Open(showsByItself: true, keepPage: false);
        _subscreen.PointElsewhere();
        _subscreen.WriteCursor(0, 0);
        _menu.Frame();

        Assert.That(Heard("Pelea"), Is.Zero);
    }

    [TestCase(2, 0)]
    [TestCase(0, 3)]
    [TestCase(1, 3)]
    public void NothingIsSaidWithTheCursorOutOfRange(int row, int column)
    {
        _menu.Open(showsByItself: true, keepPage: false);
        var before = _speech.Said.Count;
        _subscreen.WriteCursor((byte)row, (byte)column);
        _menu.Frame();

        Assert.That(_speech.Said, Has.Count.EqualTo(before));
    }

    [Test]
    public void MovingBetweenTheTopRowsColumnsSaysNothing()
    {
        _menu.Appear("top", keepPage: false);
        _subscreen.WriteCursor(0, 2);
        _menu.Frame();

        Assert.That(Heard("Pelea"), Is.EqualTo(1));
    }

    [Test]
    public void APressWhileTheGameIsAboutToShowTheSelectionDoesntInterrupt()
    {
        HearThePage();
        _menu.Open(showsByItself: true, keepPage: false);
        _menu.Press(ListGame.ButtonA, "top");
        Assert.That(Heard("Pelea"), Is.Zero);

        EndSpeech();
        Assert.That(_speech.Said.Last(), Is.EqualTo(("Pelea", false)));
    }

    [Test]
    public void ChoosingWhileTheOptionWaitsStopsThePage()
    {
        HearThePage();
        _menu.Appear("top", keepPage: false);
        _menu.Choose();

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Page));
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.True);
    }

    [Test]
    public void TTwiceWhileTheOptionWaitsSaysThePageEachTimeAndThenTheOptionOnce()
    {
        HearThePage();
        _menu.Appear("top", keepPage: true);
        PressT();
        _menu.Frame();
        PressT();
        _menu.Frame();
        Assert.That((Heard(Page), Heard("Pelea")), Is.EqualTo((3, 0)));

        EndSpeech();
        _menu.Frame();
        Assert.That((Heard(Page), Heard("Pelea")), Is.EqualTo((3, 1)));
    }

    [Test]
    public void WordsThatCantBeReadAreSaidAsUnreadableMemoryOnce()
    {
        _rom.Readable = false;
        _menu.Appear("top", keepPage: false);
        _menu.Frame();
        _menu.Frame();

        Assert.That(Heard(Messages.Text(MessageId.MemoryUnreadable, "es")), Is.EqualTo(1));
        Assert.That(Heard("Pelea"), Is.Zero);
    }

    [Test]
    public void TheButtonToGoBackIsHeardInTheSafariZoneToo()
    {
        _menu.ShowInstead("top", "Bola");
        _menu.ShowInstead("bottom", "Atrás");
        _menu.Appear("bottom", keepPage: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Atrás"));
    }

    private int HeardWithNumber(int number)
    {
        _menu.Open(showsByItself: true, keepPage: false);
        _subscreen.WriteMenuNumber((byte)number);
        _subscreen.WriteCursor(0, 0);
        _menu.Frame();
        return Heard("Pelea");
    }

    private void HearThePage()
    {
        _textBox.StartPage(TextBoxGame.Page(Page), written: 1);
        _speech.IsSpeaking = true;
    }

    private void EndSpeech()
    {
        _speech.IsSpeaking = false;
        _menu.Frame();
    }

    private void PressT() => _tool.Game!.Press(Shortcut.RepeatPage, held: false);

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
