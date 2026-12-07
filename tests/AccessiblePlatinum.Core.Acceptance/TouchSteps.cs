using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class TouchSteps
{
    // The Poké Ball on Rowan's screen: a touch 16 pixels or less from (128, 100) opens it (plan core/st-10, section 1).
    private const int BallX = 128;
    private const int BallY = 100;
    private const int BallRadius = 16;

    // Frames the player keeps holding C after the Poké Ball has opened.
    private const int HeldFramesAfterOpening = 3;

    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private readonly TouchGame _touch;
    private readonly FakeTouchScreen _touchScreen;
    private readonly ToolSession _tool;

    public TouchSteps(TextBoxGame game, GameFrames frames, TouchGame touch, FakeTouchScreen touchScreen, ToolSession tool)
    {
        _game = game;
        _frames = frames;
        _touch = touch;
        _touchScreen = touchScreen;
        _tool = tool;
    }

    [Given("the game waits for a touch on the Poké Ball after the page {string}")]
    public void GivenTheGameWaitsForATouch(string page)
    {
        _game.StartPage(TextBoxGame.Page(page), written: 1);
        _touch.StartWaiting();
    }

    [When("the game starts waiting for a touch on the Poké Ball")]
    public void WhenTheGameStartsWaitingForATouch() => _touch.StartWaiting();

    // C is a request of the player, with no frame in between; the tool's window then shows what the session says.
    [Given("the player presses C")]
    [When("the player presses C")]
    public void WhenThePlayerPressesC() => PressC(held: false);

    [Given("the Poké Ball opens and the game starts the page {string}")]
    [When("the Poké Ball opens and the game starts the page {string}")]
    public void WhenThePokeBallOpens(string page)
    {
        _touch.Open();
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    // Windows repeats a held key: the tool passes each repeat on as held, between frames.
    [When("the player presses C and keeps holding it while the Poké Ball opens")]
    public void WhenThePlayerHoldsC()
    {
        PressC(held: false);
        _frames.Frame();
        PressC(held: true);
        _touch.Open();
        for (var frame = 0; frame < HeldFramesAfterOpening; frame++)
        {
            PressC(held: true);
            _frames.Frame();
        }

        PressC(held: true);
    }

    [When("the player presses up and the game starts the page {string}")]
    public void WhenThePlayerPressesUp(string page)
    {
        _frames.Press(ListGame.ButtonUp);
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [Then("the Poké Ball has been touched {int} time(s)")]
    public void ThenThePokeBallHasBeenTouched(int times)
    {
        Assert.That(_touchScreen.Touches, Has.Count.EqualTo(times), "the touches");
        foreach (var (x, y) in _touchScreen.Touches)
        {
            var distance = Math.Sqrt(Math.Pow(x - BallX, 2) + Math.Pow(y - BallY, 2));
            Assert.That(distance, Is.LessThanOrEqualTo(BallRadius), $"the touch at ({x}, {y}) misses the Poké Ball");
        }
    }

    [Then("the touch screen hasn't been touched")]
    public void ThenTheScreenHasntBeenTouched() =>
        Assert.That(_touchScreen.Touches.Select(t => $"({t.X}, {t.Y})"), Is.Empty, "the touches");

    private void PressC(bool held)
    {
        _tool.Game!.Press(Shortcut.TouchScreen, held);
        _tool.WindowText = _tool.Game.WindowText;
    }
}
