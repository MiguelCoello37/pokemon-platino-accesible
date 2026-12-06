using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class AnnouncementSteps
{
    private readonly FakeMemory _memory;
    private readonly FakeSpeech _speech;
    private readonly DisplayLanguage _language;
    private string _toolWindowText = string.Empty;

    public AnnouncementSteps(FakeMemory memory, FakeSpeech speech, DisplayLanguage language)
    {
        _memory = memory;
        _speech = speech;
        _language = language;
    }

    [Given("the Windows display language is {string}")]
    public void GivenTheLanguage(string language) => _language.Code = language;

    [Given("the speech can't speak")]
    public void GivenTheSpeechCantSpeak() => _speech.CanSpeak = false;

    [When("the tool starts")]
    public void WhenTheToolStarts() => _toolWindowText = Startup.Run(_memory, _speech, _language.Code);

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
    public void ThenTheToolsWindowShows(string text) => Assert.That(_toolWindowText, Is.EqualTo(text));
}
