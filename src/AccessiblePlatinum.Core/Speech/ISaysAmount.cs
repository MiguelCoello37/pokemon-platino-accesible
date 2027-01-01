namespace AccessiblePlatinum.Core;

/// <summary>A screen that shows how much the player has of something, which N says.</summary>
internal interface ISaysAmount : IScreenSpeech
{
    /// <summary>Asked and answered as <see cref="ISaysAgain.Repeat"/>.</summary>
    bool? Amount();
}
