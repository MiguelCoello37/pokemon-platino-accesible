using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.EndToEnd;

[Binding]
public sealed class EndToEndSteps
{
    private static readonly TimeSpan SpeechTimeout = TimeSpan.FromSeconds(60);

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
            Assert.Fail("The end-to-end setup is incomplete (docs/stack.md says how to set it up):\n- " + string.Join("\n- ", missing));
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

    [AfterScenario]
    public void CloseBizHawk() => _run?.Dispose();
}
