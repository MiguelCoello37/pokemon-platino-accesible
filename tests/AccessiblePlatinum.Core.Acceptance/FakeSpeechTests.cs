using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The fake keeps <see cref="ISpeech"/>'s contract, so no scenario passes where the real speech would fail (plan core/st-28).</summary>
public sealed class FakeSpeechTests
{
    [Test]
    public void ATextThatCantBeSpokenIsNotHeardAndNothingIsBeingSaid()
    {
        var speech = new FakeSpeech { CanSpeak = false };

        Assert.That(speech.Speak("Hola", interrupt: true), Is.False);
        Assert.That(speech.Said, Is.Empty);
        Assert.That(speech.IsSpeaking, Is.False);
    }

    [Test]
    public void ASaidTextIsBeingSpokenUntilItEnds()
    {
        var speech = new FakeSpeech();

        Assert.That(speech.Speak("Hola", interrupt: true), Is.True);
        Assert.That(speech.IsSpeaking, Is.True);

        speech.EndSpeech();
        Assert.That(speech.IsSpeaking, Is.False);
    }

    // Plan core/st-28, D1: ending by itself is not being stopped.
    [Test]
    public void SpeechThatEndsByItselfIsNotASilence()
    {
        var speech = new FakeSpeech();
        speech.Speak("Hola", interrupt: true);

        speech.EndSpeech();

        Assert.That(speech.SilencedAfter(0), Is.False);
    }

    [Test]
    public void SilencingStopsWhatIsBeingSpoken()
    {
        var speech = new FakeSpeech();
        speech.Speak("Hola", interrupt: true);

        speech.Silence();

        Assert.That(speech.IsSpeaking, Is.False);
        Assert.That(speech.SilencedAfter(0), Is.True);
    }
}
