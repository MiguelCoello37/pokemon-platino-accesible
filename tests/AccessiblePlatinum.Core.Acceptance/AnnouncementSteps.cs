using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class AnnouncementSteps
{
    // The touch key's name the tool gives, as the scenarios hear it in the prompt.
    private const string TouchKey = "C";

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly FakeSpeech _speech;
    private readonly DisplayLanguage _language;
    private readonly ToolSession _tool;
    private readonly FakeTouchScreen _touchScreen;

    public AnnouncementSteps(FakeMemory memory, FakeRom rom, FakeSpeech speech, DisplayLanguage language, ToolSession tool, FakeTouchScreen touchScreen)
    {
        _memory = memory;
        _rom = rom;
        _speech = speech;
        _language = language;
        _tool = tool;
        _touchScreen = touchScreen;
    }

    [Given("the Windows display language is {string}")]
    public void GivenTheLanguage(string language) => _language.Code = language;

    [Given("the speech can't speak")]
    public void GivenTheSpeechCantSpeak() => _speech.CanSpeak = false;

    // Plan core/st-28, §9: a tool that has started has also finished saying it is ready.
    [Given("the tool has started")]
    public void GivenTheToolHasStarted()
    {
        WhenTheToolStarts();
        _speech.EndSpeech();
    }

    [When("the tool starts")]
    public void WhenTheToolStarts()
    {
        _tool.Game = GameSession.Start(_memory, _rom, _speech, _touchScreen, TouchKey, _language.Code);
        _tool.WindowText = _tool.Game.WindowText;
        _tool.MessagesAtStart = _speech.Said.Count;
    }

    [Then("the player hears {string}")]
    public void ThenThePlayerHears(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.Said.Select(s => s.Text), Does.Contain(text));
    }

    [Then("the player doesn't hear {string}")]
    public void ThenThePlayerDoesntHear(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.Said.Select(s => s.Text), Does.Not.Contain(text));
    }

    [Then("the player heard {int} message(s)")]
    public void ThenThePlayerHeardMessages(int count) => Assert.That(_speech.Said, Has.Count.EqualTo(count));

    [Then("every message interrupted the previous one")]
    public void ThenEveryMessageInterrupted() =>
        Assert.That(_speech.Said.All(s => s.Interrupt), Is.True);

    [Then("the tool's window shows {string}")]
    public void ThenTheToolsWindowShows(string text) => Assert.That(_tool.WindowText, Is.EqualTo(text));
}
