using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: other animations, other structures, memory that can't be read.</summary>
public sealed class PartyGaugeTests
{
    private const int Trainer = PartyGaugeGame.Trainer;

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private BattleSystem _battle = null!;
    private PartyGaugeGame _game = null!;
    private GameFrames _frames = null!;
    private TextBoxGame _textBox = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        _frames = new GameFrames(_tool.Memory, _tool);
        _textBox = new TextBoxGame(_tool.Memory, _frames);
        _battle = new BattleSystem(_tool.Memory);
        _game = new PartyGaugeGame(_tool.Memory, _battle, _frames);
        _tool.Start();
    }

    [Test]
    public void TheTrainersMirroredBallsSayTheSameState()
    {
        _game.StartABattleAgainstATrainer();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 2, 0, 0, 4));
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 0, 2, 0, 4));
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 2, 0, 0, 4));
        var gauge = _game.AddressOf(Trainer);
        Assert.That(gauge, Is.Not.Zero);

        _game.SetAnimationOfABall(Trainer, 0, 4);
        _game.SetAnimationOfABall(Trainer, 1, 5);
        SeeItAgain(gauge);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Rival: 2 Pokémon, 1 en pie, 1 con estado"));
    }

    [Test]
    public void AGaugeSeenInSeveralFramesIsSaidOnce()
    {
        ShowTheTrainersGauge();
        _frames.Frame();
        _frames.Frame();

        Assert.That(Heard(), Is.EqualTo(1));
    }

    [Test]
    public void TheNextGaugeWithTheSameBallsIsSaidAgain()
    {
        ShowTheTrainersGauge();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 1, 0, 0, 5));

        Assert.That(Heard(), Is.EqualTo(2));
    }

    [Test]
    public void AGaugeOfEmptySlotsIsHeard()
    {
        _game.StartABattleAgainstATrainer();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 0, 0, 0, 6));

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Rival: 0 Pokémon, 0 en pie"));
    }

    [Test]
    public void ABattleWithNoGaugeSaysNothing()
    {
        _game.StartABattleAgainstATrainer();
        _battle.Type = 0;
        _battle.Show();
        _frames.Frame();

        Assert.That(Heard(), Is.Zero);
    }

    [Test]
    public void NoBattleSaysNothing()
    {
        _frames.Frame();

        Assert.That(Heard(), Is.Zero);
    }

    [TestCase("side")]
    [TestCase("slot")]
    [TestCase("animation")]
    public void AnotherScreensStructureIsNoGauge(string wrong)
    {
        ShowTheTrainersGauge();
        var gauge = _game.AddressOf(Trainer);
        switch (wrong)
        {
            case "side":
                _game.SetSideOfABall(Trainer, 5, 0);
                break;
            case "slot":
                _game.SetSlotOfABall(Trainer, 5, 0);
                break;
            default:
                _game.SetAnimationOfABall(Trainer, 5, 7);
                break;
        }

        SeeItAgain(gauge);

        Assert.That(Heard(), Is.EqualTo(1), "only the first time, before it was spoiled");
    }

    [Test]
    public void AGaugeThatCantBeReadIsSaidWhenItCan()
    {
        _game.StartABattleAgainstATrainer();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 1, 0, 0, 5));
        var gauge = _game.AddressOf(Trainer);
        var said = Heard();
        Hide();

        _tool.Memory.Forget(gauge);
        Point(gauge);
        _frames.Frame();
        Assert.That(Heard(), Is.EqualTo(said), "while it can't be read");

        _tool.Memory.Write(gauge, 0);
        _frames.Frame();
        Assert.That(Heard(), Is.EqualTo(said + 1));
    }

    [Test]
    public void APageAfterAPressMadeBeforeTheGaugeWaitsForIt()
    {
        _game.StartABattleAgainstATrainer();
        _textBox.StartPage(TextBoxGame.Page("Se ha debilitado"), written: 1);
        _textBox.FinishWriting();
        _textBox.WaitForA();
        _textBox.PressA();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 1, 0, 0, 5));
        _textBox.StartPage(TextBoxGame.Page("Ahora vamos"), written: 1);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora vamos", false)));
    }

    [Test]
    public void AGaugeWithAnUnreadableSpriteIsSaidWhenItCan()
    {
        ShowTheTrainersGauge();
        var gauge = _game.AddressOf(Trainer);
        var sprite = _game.SpriteOfABall(Trainer, 5);
        Hide();

        _tool.Memory.Forget(sprite + 0xF0);
        Point(gauge);
        _frames.Frame();
        Assert.That(Heard(), Is.EqualTo(1), "while it can't be read");

        _tool.Memory.WriteUInt16(sprite + 0xF0, 6);
        _frames.Frame();
        Assert.That(Heard(), Is.EqualTo(2));
    }

    private void ShowTheTrainersGauge()
    {
        _game.StartABattleAgainstATrainer();
        _game.Show(new PartyGaugeGame.Gauge(Trainer, 1, 0, 0, 5));
    }

    // A frame with no gauge and the same one again, so the speech takes it for a new one.
    private void SeeItAgain(uint gauge)
    {
        Hide();
        Point(gauge);
        _frames.Frame();
    }

    private void Hide()
    {
        Point(0);
        _frames.Frame();
    }

    private void Point(uint gauge) => _tool.Memory.WriteUInt32(_battle.Address + 0x1A4, gauge);

    private int Heard() => _speech.Said.Count - _tool.MessagesAtStart;
}
