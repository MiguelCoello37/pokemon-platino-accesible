namespace AccessiblePlatinum.Core;

/// <summary>A screen with a way of its own to say with G and to follow with Shift+G. None until the region map's places (ST-76).</summary>
internal interface ILeadsTheWay : IScreenSpeech
{
    /// <summary>G. Asked and answered as <see cref="ISaysAgain.Repeat"/>.</summary>
    bool? Way();

    /// <summary>Shift+G. Asked and answered as <see cref="ISaysAgain.Repeat"/>.</summary>
    bool? Walk();
}
