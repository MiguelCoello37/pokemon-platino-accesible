namespace AccessiblePlatinum.Core;

/// <summary>Says text to the player. Implemented by the tool; the core knows no speech engine.</summary>
public interface ISpeech
{
    /// <summary>
    /// Says the text. Returns false when it couldn't be spoken, which is an
    /// expected outcome, not an error. `interrupt` cuts what is being said.
    /// </summary>
    bool Speak(string text, bool interrupt);
}
