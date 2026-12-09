using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class AnnouncementSteps
{
    private readonly ToolSession _tool;

    public AnnouncementSteps(ToolSession tool) => _tool = tool;

    [Given("the Windows display language is {string}")]
    public void GivenTheLanguage(string language) => _tool.Language.Code = language;

    [Given("the speech can't speak")]
    public void GivenTheSpeechCantSpeak() => _tool.Speech.CanSpeak = false;

    // Plan core/st-28, §9: a tool that has started has also finished saying it is ready.
    [Given("the tool has started")]
    public void GivenTheToolHasStarted()
    {
        WhenTheToolStarts();
        _tool.Speech.EndSpeech();
    }

    [When("the tool starts")]
    public void WhenTheToolStarts() => _tool.Start();

    [Then("the tool's window shows {string}")]
    public void ThenTheToolsWindowShows(string text) => Assert.That(_tool.WindowText, Is.EqualTo(text));
}
