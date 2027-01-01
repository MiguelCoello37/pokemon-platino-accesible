namespace AccessiblePlatinum.Core;

/// <summary>Something said by itself as the game goes on.</summary>
internal interface IHeardAfterFrame
{
    /// <summary>Looks at the game after a frame and says what started. False when something couldn't be spoken.</summary>
    bool AfterFrame();
}
