namespace AccessiblePlatinum.Core;

/// <summary>A screen or menu of the game that is heard. The keys it has an answer for are interfaces of their own.</summary>
internal interface IScreenSpeech : IHeardAfterFrame
{
    /// <summary>Whether it was on screen in the last frame.</summary>
    bool OnScreen { get; }
}
