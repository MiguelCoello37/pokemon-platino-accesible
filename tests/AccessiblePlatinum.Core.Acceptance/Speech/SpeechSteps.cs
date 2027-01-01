using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the player hears, and when speech ends: the checks any screen's scenarios use.</summary>
[Binding]
public sealed class SpeechSteps
{
    private readonly FakeSpeech _speech;
    private readonly ToolSession _tool;
    private readonly GameFrames _frames;
    private int? _saidWhenStopped;

    public SpeechSteps(ToolSession tool, GameFrames frames)
    {
        _speech = tool.Speech;
        _tool = tool;
        _frames = frames;
    }

    [Then("the player hears {string}")]
    [Then("{string} is heard")]
    public void ThenThePlayerHears(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.Said.Select(s => s.Text), Does.Contain(text));
    }

    [Then("what the player hears includes {string}")]
    public void ThenWhatThePlayerHearsIncludes(string part) =>
        Assert.That(_speech.Said.Select(said => said.Text), Has.Some.Contains(part));

    [Then("the player doesn't hear {string}")]
    public void ThenThePlayerDoesntHear(string text)
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        ThenThePlayerHasntHeard(text);
    }

    // Also a Given: it holds before anything is said.
    [Given("the player hasn't heard {string}")]
    [Then("the player hasn't heard {string}")]
    [Then("the player has not heard {string}")]
    public void ThenThePlayerHasntHeard(string text) =>
        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain(text));

    [Then("the player heard {int} message(s)")]
    public void ThenThePlayerHeardMessages(int count) => Assert.That(_speech.Said, Has.Count.EqualTo(count));

    [Then("every message interrupted the previous one")]
    public void ThenEveryMessageInterrupted() =>
        Assert.That(_speech.Said.All(s => s.Interrupt), Is.True);

    [Given("nothing is being spoken")]
    public void GivenNothingIsBeingSpoken() => EndSpeech();

    [Given("{string} is no longer being spoken")]
    [When("{string} is no longer being spoken")]
    public void WhenItIsNoLongerBeingSpoken(string text)
    {
        Assert.That(_speech.Said.Select(said => said.Text), Does.Contain(text));
        EndSpeech();
    }

    [Given("{string} is waiting to be heard")]
    public void GivenItIsWaitingToBeHeard(string text)
    {
        Assert.That(_speech.IsSpeaking, Is.True, "nothing to wait for");
        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain(text));
    }

    [Then("the player hears {string} once {string} ends")]
    public void ThenThePlayerHearsOnceItEnds(string later, string earlier)
    {
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(earlier), "the last thing said before it ends");
        EndSpeech();
        Assert.That(_speech.Said.Last(), Is.EqualTo((later, false)), "the last thing said, and whether it interrupted");
    }

    [Given("the player is still hearing {string}")]
    public void GivenThePlayerIsStillHearing(string text)
    {
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(text), "the last thing said");
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.False, $"\"{text}\" was stopped");
        Assert.That(_speech.IsSpeaking, Is.True, $"\"{text}\" has ended");
    }

    [Given("the player is still hearing the pocket {string}")]
    public void GivenThePlayerIsStillHearingThePocket(string pocket)
    {
        Assert.That(_speech.Said.Last().Text, Does.StartWith(pocket), "the last thing said");
        Assert.That(_speech.IsSpeaking, Is.True, $"the pocket \"{pocket}\" has ended");
    }

    [Given("the player has heard only the tool's own message")]
    [Then("the player has heard only the tool's own message, 1 time")]
    public void ThenThePlayerHasHeardOnlyTheToolsMessage()
    {
        Assert.That(_tool.MessagesAtStart, Is.EqualTo(1), "the tool's own messages at the start");
        Assert.That(_speech.Said, Has.Count.EqualTo(1), "what the player has heard");
    }

    [Given("the player has heard {string} {int} time(s)")]
    [Then("the player has heard {string} {int} time(s)")]
    public void ThenThePlayerHasHeardTimes(string text, int times) =>
        Assert.That(_speech.Said.Count(s => s.Text == text), Is.EqualTo(times));

    [Then("the player has heard {string} twice")]
    public void ThenThePlayerHasHeardTwice(string text) => ThenThePlayerHasHeardTimes(text, 2);

    [Then("nothing interrupted {string}")]
    public void ThenNothingInterrupted(string text)
    {
        var heard = IndexOf(text);
        Assert.That(_speech.Said.Skip(heard + 1).Any(s => s.Interrupt), Is.False, $"something interrupted \"{text}\"");
        Assert.That(_speech.SilencedAfter(heard), Is.False, $"\"{text}\" was stopped");
    }

    [Then("what the player was hearing stops")]
    public void ThenWhatThePlayerWasHearingStops()
    {
        Assert.That(_speech.Said, Is.Not.Empty, "nothing was said");
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.True, "it wasn't stopped");
        _saidWhenStopped = _speech.Said.Count;
    }

    [Then("the player hears nothing more")]
    public void ThenThePlayerHearsNothingMore() =>
        Assert.That(_speech.Said, Has.Count.EqualTo(_saidWhenStopped ?? throw new System.InvalidOperationException("The scenario never said what stopped")));

    [Then("{string} stops being spoken")]
    public void ThenStopsBeingSpoken(string text)
    {
        var heard = _speech.Said.FindLastIndex(s => s.Text == text);
        Assert.That(heard, Is.GreaterThanOrEqualTo(0), $"\"{text}\" wasn't said");
        Assert.That(_speech.SilencedAfter(heard), Is.True, $"\"{text}\" wasn't stopped");
    }

    [Then("the pocket {string} stops being spoken")]
    public void ThenThePocketStopsBeingSpoken(string pocket) =>
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.True, $"the pocket \"{pocket}\" wasn't stopped");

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

    [Then("{string} interrupts what was being spoken")]
    public void ThenInterruptsWhatWasBeingSpoken(string text)
    {
        var last = _speech.Said.FindLastIndex(s => s.Text == text);
        Assert.That(last, Is.GreaterThanOrEqualTo(0), $"\"{text}\" wasn't heard");
        Assert.That(_speech.Said[last].Interrupt, Is.True, $"\"{text}\" didn't interrupt");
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
    [Then("{string} is heard after {string}")]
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

    // The frame in which the game sees the speech ended, the same for every screen.
    private void EndSpeech()
    {
        _speech.EndSpeech();
        _frames.Frame();
    }

    private int IndexOf(string text)
    {
        var index = _speech.Said.FindIndex(s => s.Text == text);
        Assert.That(index, Is.GreaterThanOrEqualTo(0), $"\"{text}\" wasn't said");
        return index;
    }
}
