using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Records what was said, whether each utterance interrupted, and when speech was stopped; can be made to fail.</summary>
public sealed class FakeSpeech : ISpeech
{
    public List<(string Text, bool Interrupt)> Said { get; } = new();

    /// <summary>For each time speech was stopped, how many texts had been said by then.</summary>
    public List<int> Silences { get; } = new();

    public bool CanSpeak { get; set; } = true;

    /// <summary>Set by the scenarios: saying a text doesn't change it.</summary>
    public bool IsSpeaking { get; set; }

    public bool Speak(string text, bool interrupt)
    {
        Said.Add((text, interrupt));
        return CanSpeak;
    }

    public void Silence()
    {
        Silences.Add(Said.Count);
        IsSpeaking = false;
    }

    /// <summary>Whether speech was stopped after the text said at `index` in <see cref="Said"/>.</summary>
    public bool SilencedAfter(int index) => Silences.Any(saidBefore => saidBefore > index);
}
