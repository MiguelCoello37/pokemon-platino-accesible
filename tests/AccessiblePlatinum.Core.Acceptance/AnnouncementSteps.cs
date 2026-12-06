using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class AnnouncementSteps
{
    private readonly FakeMemory _memory;
    private readonly FakeSpeech _speech = new();
    private string _language = "en";
    private string _window = string.Empty;

    public AnnouncementSteps(FakeMemory memory) => _memory = memory;

    [Given("the Windows display language is {string}")]
    public void GivenTheLanguage(string language) => _language = language;

    [Given("the speech can't speak")]
    public void GivenTheSpeechCantSpeak() => _speech.CanSpeak = false;

    [When("the tool starts")]
    public void WhenTheToolStarts() => _window = Startup.Run(_memory, _speech, _language);

    [Then("the player was told {string}")]
    public void ThenThePlayerWasTold(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.Said.Select(s => s.Text), Does.Contain(text));
    }

    [Then("the player was not told {string}")]
    public void ThenThePlayerWasNotTold(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.Said.Select(s => s.Text), Does.Not.Contain(text));
    }

    [Then("{int} messages were said")]
    public void ThenMessagesWereSaid(int count) => Assert.That(_speech.Said, Has.Count.EqualTo(count));

    [Then("every message interrupted the previous one")]
    public void ThenEveryMessageInterrupted() =>
        Assert.That(_speech.Said.All(s => s.Interrupt), Is.True);

    [Then("the window shows {string}")]
    public void ThenTheWindowShows(string text) => Assert.That(_window, Is.EqualTo(text));

    [Then("the message {string} has a text in {string} and in {string}")]
    public void ThenTheMessageHasText(string message, string first, string second)
    {
        var id = Enum.Parse<MessageId>(message);
        Assert.That(Messages.Text(id, first), Is.Not.Empty);
        Assert.That(Messages.Text(id, second), Is.Not.Empty);
        Assert.That(Messages.Text(id, first), Is.Not.EqualTo(Messages.Text(id, second)));
    }
}
