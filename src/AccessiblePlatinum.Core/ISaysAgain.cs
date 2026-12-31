namespace AccessiblePlatinum.Core;

/// <summary>A screen that says again what is on it, with T.</summary>
internal interface ISaysAgain : IScreenSpeech
{
    /// <summary>
    /// Asked while it is on screen: false when it couldn't be spoken, true when the key is answered, also by saying
    /// nothing, and null when it has nothing of its own at that moment and the key goes on.
    /// </summary>
    bool? Repeat();
}
