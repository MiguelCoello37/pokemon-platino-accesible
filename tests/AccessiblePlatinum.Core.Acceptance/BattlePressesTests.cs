using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Which presses of A let the next page interrupt in a battle, beyond what the scenarios show.</summary>
public sealed class BattlePressesTests
{
    private FakeSpeech _speech = null!;
    private TextBoxGame _textBox = null!;
    private BattleSubscreenGame _subscreen = null!;
    private GameFrames _frames = null!;

    [SetUp]
    public void StartTheTool()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        _speech = new FakeSpeech();
        var tool = new ToolSession();
        _frames = new GameFrames(memory, tool);
        _textBox = new TextBoxGame(memory, _frames);
        _subscreen = new BattleSubscreenGame(memory, _textBox, _frames);
        tool.Game = GameSession.Start(memory, new FakeRom(), _speech, new FakeTouchScreen(), "C", "es");
        _speech.EndSpeech();
        _subscreen.StartAnimating();
    }

    [Test]
    public void AWhileTheLevelUpWindowIsThereLetsTheNextPageInterrupt()
    {
        _textBox.StartPage(TextBoxGame.Page("Sube de nivel"), written: 1);
        _textBox.FinishWriting();
        _subscreen.EndPrinter();
        _subscreen.ShowLevelUpWindow();
        _textBox.PressA();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", true)));
    }

    [Test]
    public void APressWhileThePageIsBeingWrittenDoesntLetTheNextOneInterrupt()
    {
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.PressA();
        _subscreen.EndPrinter();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", false)));
    }

    [Test]
    public void AfterATextWhosePrinterEndedByItselfAPressDoesntInterrupt()
    {
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.FinishWriting();
        _subscreen.EndPrinter();
        _textBox.PressB();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", false)));
    }

    [Test]
    public void ABWithTheCursorStillThereDoesntInterrupt()
    {
        _subscreen.EndPrinter();
        _subscreen.Write(menu: 13, cursor: (0, 0));
        _textBox.PressB();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", false)));
    }

    [Test]
    public void AChoiceInAYesNoMenuInterrupts()
    {
        _subscreen.EndPrinter();
        _subscreen.Write(menu: 13, cursor: (0, 0));
        _frames.Frame();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        _subscreen.Write(menu: 13, cursor: null);
        _frames.Frame();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", true)));
    }

    [Test]
    public void WithoutTheBattlesTextBoxThePressIsJudgedAsOutsideBattles()
    {
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.KeepPageOnScreenUnderAMenu();
        _textBox.PressA();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", true)));
    }

    [Test]
    public void OutsideTheBattleThePressIsJudgedAsOutsideBattles()
    {
        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);
        _textBox.FinishWriting();
        _subscreen.EndPrinter();
        _subscreen.PointElsewhere();
        _frames.Frame();
        _textBox.PressA();
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", true)));
    }
}
