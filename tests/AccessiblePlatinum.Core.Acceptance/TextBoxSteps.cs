using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class TextBoxSteps
{
    private readonly FakeSpeech _speech;
    private readonly ToolSession _tool;
    private readonly TextBoxGame _game;

    public TextBoxSteps(FakeSpeech speech, ToolSession tool, TextBoxGame game)
    {
        _speech = speech;
        _tool = tool;
        _game = game;
    }

    [Given("the player has heard the page {string} start")]
    public void GivenThePageHasStarted(string page) => _game.StartPage(TextBoxGame.Page(page), written: 1);

    [Given("the player is still hearing the page {string}")]
    public void GivenThePlayerIsStillHearingThePage(string page)
    {
        GivenThePageHasStarted(page);
        Assert.That(_speech.IsSpeaking, Is.True, $"the page \"{page}\" isn't being spoken");
    }

    [Given("the game waits for A after the page {string}")]
    public void GivenTheGameWaitsAfterThePage(string page) => StartAndWait(TextBoxGame.Page(page));

    [Given("the game waits for A after a page with the lines {string} and {string}")]
    public void GivenTheGameWaitsAfterTheLines(string first, string second) =>
        StartAndWait(TextBoxGame.Page(first, second));

    [Given("the player is still hearing {string}")]
    public void GivenThePlayerIsStillHearing(string text)
    {
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(text), "the last thing said");
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.False, $"\"{text}\" was stopped");
        Assert.That(_speech.IsSpeaking, Is.True, $"\"{text}\" has ended");
    }

    [Given("the game has written only {string} of the page {string}")]
    [When("the game has written only {string} of the page {string}")]
    public void WhenTheGameHasWrittenOnly(string written, string page) =>
        _game.StartPage(TextBoxGame.Page(page), written.Length);

    [When("the game has written only {string} of the page {string} with a pause after {string}")]
    public void WhenTheGameHasWrittenOnlyWithAPause(string written, string page, string before) =>
        _game.StartPage(TextBoxGame.PageWithPause(page, before), written.Length);

    [When("the game finishes writing the page")]
    public void WhenTheGameFinishesWriting() => _game.FinishWriting();

    [When("the game waits for the player to press A")]
    public void WhenTheGameWaits() => _game.WaitForA();

    [When("the player presses A while the game is still writing the page")]
    public void WhenThePlayerHurriesTheWriting() => _game.PressA();

    [When("the player presses A and the game starts the page {string}")]
    public void WhenThePlayerPressesAAndTheGameStarts(string page)
    {
        _game.PressA();
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [When("the player presses B and the game starts the page {string}")]
    public void WhenThePlayerPressesBAndTheGameStarts(string page)
    {
        _game.PressB();
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    // A line kept on screen isn't written again: only the added one is in the next page.
    [Given("the player presses A and the game keeps the line {string} and adds {string}")]
    [When("the player presses A and the game keeps the line {string} and adds {string}")]
    public void WhenTheGameKeepsALine(string kept, string added)
    {
        Assert.That(kept, Is.Not.Empty);
        _game.PressA();
        _game.StartPage(TextBoxGame.Page(added), written: 1);
    }

    [When("the player presses A and the text box closes")]
    public void WhenThePlayerPressesAAndTheTextBoxCloses()
    {
        _game.PressA();
        _game.CloseTextBox();
    }

    [When("a new text box opens with the page {string}")]
    public void WhenANewTextBoxOpens(string page) => _game.OpenNewTextBox(TextBoxGame.Page(page), written: 1);

    [When("an empty text box opens")]
    public void WhenAnEmptyTextBoxOpens() => _game.OpenEmptyTextBox();

    [Given("the player presses A and the page stays on screen under a menu")]
    public void GivenThePageStaysOnScreenUnderAMenu()
    {
        _game.PressA();
        _game.KeepPageOnScreenUnderAMenu();
    }

    [Given("the player presses A")]
    public void GivenThePlayerPressesA() => _game.PressA();

    [When("the game goes to another screen")]
    public void WhenTheGameGoesToAnotherScreen() => _game.GoToAnotherScreen();

    // T is a request of the player, with no frame in between; the tool's window then shows what the session says.
    [Given("the player presses T")]
    [When("the player presses T")]
    [When("the player presses T again while the repetition is being spoken")]
    public void WhenThePlayerPressesT()
    {
        _tool.Game!.Press(Shortcut.RepeatPage, held: false);
        _tool.WindowText = _tool.Game.WindowText;
    }

    [Given("the game starts the page {string} without the player pressing A")]
    [When("the game starts the page {string} without the player pressing A")]
    public void WhenTheGameStartsWithoutPressing(string page) => _game.StartPage(TextBoxGame.Page(page), written: 1);

    [When("the game starts the page {string}")]
    public void WhenTheGameStarts(string page) => _game.StartPage(TextBoxGame.Page(page), written: 1);

    [Given("the player has heard only the tool's own message")]
    [Then("the player has heard only the tool's own message, 1 time")]
    public void ThenThePlayerHasHeardOnlyTheToolsMessage()
    {
        Assert.That(_tool.MessagesAtStart, Is.EqualTo(1), "the tool's own messages at the start");
        Assert.That(_speech.Said, Has.Count.EqualTo(1), "what the player has heard");
    }

    [When("the game starts a page with the lines {string} and {string}")]
    public void WhenTheGameStartsAPageWithLines(string first, string second) =>
        _game.StartPage(TextBoxGame.Page(first, second), written: 1);

    [When("the game starts the page {string} with a symbol that speech can't say after {string}")]
    public void WhenTheGameStartsAPageWithASymbol(string page, string before) =>
        _game.StartPage(TextBoxGame.PageWithSymbol(page, before), written: 1);

    [When("the game starts a page with only a symbol that speech can't say")]
    public void WhenTheGameStartsAPageWithOnlyASymbol() => _game.StartPage(TextBoxGame.OnlyASymbol(), written: 0);

    [Given("the player has heard {string} {int} time(s)")]
    [Then("the player has heard {string} {int} time(s)")]
    public void ThenThePlayerHasHeardTimes(string text, int times) =>
        Assert.That(_speech.Said.Count(s => s.Text == text), Is.EqualTo(times));

    [Then("nothing interrupted {string}")]
    public void ThenNothingInterrupted(string text)
    {
        var heard = IndexOf(text);
        Assert.That(_speech.Said.Skip(heard + 1).Any(s => s.Interrupt), Is.False, $"something interrupted \"{text}\"");
        Assert.That(_speech.SilencedAfter(heard), Is.False, $"\"{text}\" was stopped");
    }

    [Then("{string} stops being spoken")]
    public void ThenStopsBeingSpoken(string text)
    {
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(text), "the last thing said");
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.True, $"\"{text}\" wasn't stopped");
    }

    // The silence fell between the two, and nothing else was said between them.
    [Then("{string} stops being spoken before {string}")]
    public void ThenStopsBeingSpokenBefore(string text, string next)
    {
        var heard = _speech.Said.FindLastIndex(s => s.Text == text);
        Assert.That(heard, Is.GreaterThanOrEqualTo(0), $"\"{text}\" wasn't said");
        Assert.That(heard + 1, Is.LessThan(_speech.Said.Count), $"nothing was said after \"{text}\"");
        Assert.That(_speech.Said[heard + 1].Text, Is.EqualTo(next), $"the next thing said after \"{text}\"");
        Assert.That(_speech.Silences, Does.Contain(heard + 1), $"\"{text}\" wasn't stopped before \"{next}\"");
    }

    [Then("{string} interrupts {string}")]
    public void ThenInterrupts(string later, string earlier)
    {
        var first = IndexOf(earlier);
        var second = _speech.Said.FindLastIndex(s => s.Text == later);
        Assert.That(second, Is.GreaterThan(first), $"\"{later}\" wasn't heard after \"{earlier}\"");
        Assert.That(_speech.Said[second].Interrupt, Is.True, $"\"{later}\" didn't interrupt");
    }

    [Then("the repetition of {string} interrupts what was being spoken")]
    public void ThenTheRepetitionInterrupts(string text)
    {
        Assert.That(_speech.Said.Count(s => s.Text == text), Is.GreaterThanOrEqualTo(2), $"\"{text}\" wasn't repeated");
        var last = _speech.Said.FindLastIndex(s => s.Text == text);
        Assert.That(_speech.Said[last].Interrupt, Is.True, $"the repetition of \"{text}\" didn't interrupt");
    }

    // After the last time the earlier text was said, and without cutting it.
    [Then("the player hears {string} after {string}")]
    public void ThenThePlayerHearsAfter(string later, string earlier)
    {
        var first = _speech.Said.FindLastIndex(s => s.Text == earlier);
        Assert.That(first, Is.GreaterThanOrEqualTo(0), $"\"{earlier}\" wasn't said");
        var after = _speech.Said.FindIndex(first + 1, s => s.Text == later);
        Assert.That(after, Is.GreaterThan(first), $"\"{later}\" wasn't heard after \"{earlier}\"");
        Assert.That(_speech.Said[after].Interrupt, Is.False, $"\"{later}\" interrupted \"{earlier}\"");
    }

    [Then("the last thing the player hears is {string}")]
    public void ThenTheLastThingIs(string text) => Assert.That(_speech.Said.Last().Text, Is.EqualTo(text));

    // What the project itself said when the tool started isn't a page.
    [Then("the player has heard {int} page(s)")]
    public void ThenThePlayerHasHeardPages(int pages) =>
        Assert.That(_speech.Said.Count - _tool.MessagesAtStart, Is.EqualTo(pages));

    private void StartAndWait(IReadOnlyList<ushort> page)
    {
        _game.StartPage(page, written: 1);
        _game.FinishWriting();
        _game.WaitForA();
    }

    private int IndexOf(string text)
    {
        var index = _speech.Said.FindIndex(s => s.Text == text);
        Assert.That(index, Is.GreaterThanOrEqualTo(0), $"\"{text}\" wasn't said");
        return index;
    }
}
