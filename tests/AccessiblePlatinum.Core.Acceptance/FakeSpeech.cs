using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Records what was said and whether each utterance interrupted; can be made to fail.</summary>
public sealed class FakeSpeech : ISpeech
{
    public List<(string Text, bool Interrupt)> Said { get; } = new();

    public bool CanSpeak { get; set; } = true;

    public bool Speak(string text, bool interrupt)
    {
        Said.Add((text, interrupt));
        return CanSpeak;
    }
}
