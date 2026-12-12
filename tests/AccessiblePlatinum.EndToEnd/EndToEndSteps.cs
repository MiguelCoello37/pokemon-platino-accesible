using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.EndToEnd;

[Binding]
public sealed class EndToEndSteps
{
    private static readonly TimeSpan SpeechTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan FocusSettle = TimeSpan.FromSeconds(3);

    private LocalSetup? _setup;
    private BizHawkRun? _run;

    [Given("the player's ROM and a save state")]
    public void GivenTheRomAndASaveState()
    {
        var root = LocalSetup.FindRepositoryRoot(TestContext.CurrentContext.TestDirectory)
            ?? throw new InvalidOperationException("AccessiblePlatinum.sln not found above the test's folder");
        var (setup, missing) = LocalSetup.Read(root, Environment.GetEnvironmentVariable(LocalSetup.BizHawkVariable));
        if (setup is null)
        {
            Assert.Fail("The end-to-end setup is incomplete (docs/stack/end-to-end.md says how to set it up):\n- " + string.Join("\n- ", missing));
        }

        _setup = setup;
    }

    [When("BizHawk starts with them and the tool")]
    public void WhenBizHawkStarts() => _run = BizHawkRun.Start(_setup!);

    [Then("the player hears {string}")]
    public void ThenThePlayerHears(string text)
    {
        if (!_run!.WaitFor(text, SpeechTimeout))
        {
            Assert.Fail($"Expected the player to hear \"{text}\" within {SpeechTimeout.TotalSeconds:0} s, but {_run.Describe()}.");
        }
    }

    [Then("the game's window has the focus")]
    public void ThenTheGameHasTheFocus()
    {
        if (!_run!.GameHasFocusAfter(FocusSettle))
        {
            Assert.Fail($"Expected the game's window to have the focus {FocusSettle.TotalSeconds:0} s after it was ready, but {_run.Describe()}.");
        }
    }

    [Then("the tool's window is behind the game's window")]
    public void ThenTheToolIsBehindTheGame()
    {
        if (!_run!.ToolIsBehindTheGame())
        {
            Assert.Fail($"Expected the tool's window behind the game's, but BizHawk's windows, front to back, were: {string.Join(" | ", _run.WindowsFrontToBack())}.");
        }
    }

    [Then("the player hears {string} again")]
    public void ThenThePlayerHearsAgain(string text)
    {
        if (!_run!.WaitForTwice(text, SpeechTimeout))
        {
            Assert.Fail($"Expected the player to hear \"{text}\" a second time, whole, but {_run.Describe()}.");
        }
    }

    [AfterScenario]
    public void CloseBizHawk() => _run?.Dispose();
}
