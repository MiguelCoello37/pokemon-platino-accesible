namespace AccessiblePlatinum.Core;

/// <summary>Says text to the player. Implemented by the tool; the core knows no speech engine.</summary>
public interface ISpeech
{
    /// <summary>Whether something is being said, or is about to be. False too when the engine can't tell.</summary>
    bool IsSpeaking { get; }

    /// <summary>
    /// Says the text. Returns false when it couldn't be spoken, which is an
    /// expected outcome, not an error. `interrupt` cuts what is being said.
    /// </summary>
    bool Speak(string text, bool interrupt);

    /// <summary>
    /// Stops what is being said, at once; with nothing being said, does nothing.
    /// Returns nothing: speech that doesn't work already showed it when something
    /// was said (plan core/st-17, D5).
    /// </summary>
    void Silence();
}
