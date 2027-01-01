namespace AccessiblePlatinum.Core;

/// <summary>A screen whose data J, K and L go through one by one.</summary>
internal interface IGoesThrough : IScreenSpeech
{
    /// <summary>Asked and answered as <see cref="ISaysAgain.Repeat"/>.</summary>
    bool? Press(Direction direction);
}
