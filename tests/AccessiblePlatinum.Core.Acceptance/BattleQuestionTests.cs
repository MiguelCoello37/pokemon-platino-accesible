using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: the menus' numbers, two Pokémon, and a string that can't be read.</summary>
public sealed class BattleQuestionTests
{
    private const string Question = "¿Qué hará Bolita?";

    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private TextBoxGame _textBox = null!;
    private BattleSubscreenGame _subscreen = null!;
    private GameFrames _frames = null!;

    [SetUp]
    public void StartTheTool()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        var rom = new FakeRom();
        _speech = new FakeSpeech();
        _tool = new ToolSession();
        _frames = new GameFrames(memory, _tool);
        _textBox = new TextBoxGame(memory, _frames);
        _subscreen = new BattleSubscreenGame(memory, _textBox, _frames);
        _tool.Game = GameSession.Start(memory, rom, _speech, new FakeTouchScreen(), "C", "es");
        _speech.EndSpeech();
        _subscreen.StartAnimating();
        _subscreen.EndPrinter();
        _subscreen.WriteQuestion(TextBoxGame.Page(Question));
    }

    [Test]
    public void HeardWithEachMenuNumberOfTheActionsMenu([Range(1, 10)] int number) => Assert.That(HeardWithNumber(number), Is.EqualTo(1));

    [TestCase(0)]
    [TestCase(11)]
    [TestCase(255)]
    public void NotHeardWithAnotherMenusNumber(int number) => Assert.That(HeardWithNumber(number), Is.Zero);

    [Test]
    public void BothQuestionsOfATurnAreHeardWithTheSameText()
    {
        OpenMenu(1);
        OpenMenu(2);

        Assert.That(Heard(), Is.EqualTo(2));

        OpenMenu(1);
        Assert.That(Heard(), Is.EqualTo(2), "going back to the first one");
    }

    [Test]
    public void ComingBackFromTheBagSaysOnlyTheOptionAndTSaysTheQuestion()
    {
        OpenMenu(3);
        _subscreen.Write(menu: 255, cursor: null);
        _frames.Frame();
        OpenMenu(3);
        _tool.Game!.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard(), Is.EqualTo(2), "once, and once for T");
        Assert.That(_speech.Said.Last(), Is.EqualTo((Question, true)));
    }

    [Test]
    public void ASecondTurnWithTheSameTextIsHeardAgain()
    {
        OpenMenu(3);
        _subscreen.NextTurn();
        OpenMenu(5);

        Assert.That(Heard(), Is.EqualTo(2));
    }

    [Test]
    public void ANewBattleWithTheSameTurnAndTextIsHeardAgain()
    {
        OpenMenu(3);
        _subscreen.NewBattle();
        OpenMenu(0);
        OpenMenu(3);

        Assert.That(Heard(), Is.EqualTo(2));
    }

    [Test]
    public void AfterAPageInTheSameTurnTheQuestionIsNotSaidAndTSaysIt()
    {
        OpenMenu(3);
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.FinishWriting();
        _subscreen.EndPrinter();
        OpenMenu(0);
        OpenMenu(3);
        _tool.Game!.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard(), Is.EqualTo(2), "once, and once for T");
    }

    [Test]
    public void ATextAPrinterWroteAndIsStillOnScreenIsNotSaidAgainAsTheQuestion()
    {
        _textBox.StartPage(TextBoxGame.Page(Question), written: 1);
        _subscreen.EndPrinter();
        OpenMenu(3);

        Assert.That(Heard(), Is.EqualTo(1));
    }

    [Test]
    public void AStringThatCantBeReadSaysNothingAndTSaysThePageBefore()
    {
        _subscreen.WriteQuestion([]);
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _subscreen.EndPrinter();
        OpenMenu(3);
        _tool.Game!.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard(), Is.Zero);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Hoy hace sol"));
    }

    [Test]
    public void TheQuestionDoesntInterruptAfterAPressTheGameWaitedFor()
    {
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.FinishWriting();
        _textBox.WaitForA();
        _textBox.PressA();
        _subscreen.EndPrinter();
        OpenMenu(3);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Question, false)));
    }

    private int HeardWithNumber(int number)
    {
        OpenMenu((byte)number);
        return Heard();
    }

    private void OpenMenu(byte number)
    {
        _subscreen.Write(number, cursor: null);
        _frames.Frame();
    }

    private int Heard() => _speech.Said.Count(said => said.Text == Question);
}
