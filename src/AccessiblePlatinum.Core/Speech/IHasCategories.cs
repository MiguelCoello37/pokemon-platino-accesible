namespace AccessiblePlatinum.Core;

/// <summary>A screen with categories of its own for Shift+J, K and L. None until the region map's places (ST-76).</summary>
internal interface IHasCategories : IScreenSpeech
{
    /// <summary>Asked and answered as <see cref="ISaysAgain.Repeat"/>.</summary>
    bool? Category(Direction direction);
}
