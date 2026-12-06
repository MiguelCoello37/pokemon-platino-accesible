using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class LaunchSteps
{
    private readonly FakeSpeech _speech;
    private readonly DisplayLanguage _language;
    private readonly FakeEmulator _emulator = new();
    private readonly FakeRomChooser _romChooser = new();
    private string? _launcherWindowText;

    public LaunchSteps(FakeSpeech speech, DisplayLanguage language)
    {
        _speech = speech;
        _language = language;
    }

    [Given("BizHawk isn't in its folder")]
    public void GivenBizHawkIsntInItsFolder() => _emulator.FoundVersion = null;

    [Given("the BizHawk found is version {string}")]
    public void GivenTheBizHawkFoundIsVersion(string version) => _emulator.FoundVersion = version;

    [Given("BizHawk can't be started")]
    public void GivenBizHawkCantBeStarted() => _emulator.CanStart = false;

    [Given("the player cancels choosing the ROM")]
    public void GivenThePlayerCancels() => _romChooser.Choice = null;

    [Given("the player chooses the ROM {string}")]
    public void GivenThePlayerChoosesTheRom(string rom) => _romChooser.Choice = rom;

    [When("the launcher runs")]
    public void WhenTheLauncherRuns() =>
        _launcherWindowText = Launch.Run(_emulator, _romChooser, _speech, _language.Code);

    [Then("the player is asked for a ROM with {string}")]
    public void ThenThePlayerIsAskedForARom(string prompt) =>
        Assert.That(_romChooser.Prompts, Is.EqualTo(new[] { prompt }));

    [Then("the player isn't asked for a ROM")]
    public void ThenThePlayerIsntAskedForARom() => Assert.That(_romChooser.Prompts, Is.Empty);

    [Then("BizHawk is started once, with the ROM {string}")]
    public void ThenBizHawkIsStartedWith(string rom) =>
        Assert.That(_emulator.StartedWith, Is.EqualTo(new[] { rom }));

    [Then("BizHawk isn't started")]
    public void ThenBizHawkIsntStarted() => Assert.That(_emulator.StartedWith, Is.Empty);

    [Then("the launcher says nothing")]
    public void ThenTheLauncherSaysNothing()
    {
        Assert.That(_speech.Said, Is.Empty);
        Assert.That(_launcherWindowText, Is.Null);
    }

    [Then("the launcher's window shows {string}")]
    public void ThenTheLaunchersWindowShows(string text) => Assert.That(_launcherWindowText, Is.EqualTo(text));
}
