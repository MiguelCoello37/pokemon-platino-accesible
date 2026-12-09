using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// Records what was said, whether each utterance interrupted, and when speech was stopped; can be made to fail.
/// Keeps <see cref="ISpeech"/>'s contract as the real speech does (plan core/st-28): a text that can't be spoken
/// isn't heard, and a text said is being spoken until it ends or is stopped.
/// </summary>
public sealed class FakeSpeech : ISpeech
{
    public List<(string Text, bool Interrupt)> Said { get; } = new();

    /// <summary>For each time speech was stopped, how many texts had been said by then.</summary>
    public List<int> Silences { get; } = new();

    public bool CanSpeak { get; set; } = true;

    public bool IsSpeaking { get; private set; }

    public bool Speak(string text, bool interrupt)
    {
        if (!CanSpeak)
        {
            return false;
        }

        Said.Add((text, interrupt));
        IsSpeaking = true;
        return true;
    }

    public void Silence()
    {
        Silences.Add(Said.Count);
        IsSpeaking = false;
    }

    /// <summary>What was being said ends by itself, as a real engine's does after the text: not a silence (plan core/st-28, D1).</summary>
    public void EndSpeech() => IsSpeaking = false;

    /// <summary>Whether speech was stopped after the text said at `index` in <see cref="Said"/>.</summary>
    public bool SilencedAfter(int index) => Silences.Any(saidBefore => saidBefore > index);
}
