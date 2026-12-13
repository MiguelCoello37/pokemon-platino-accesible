namespace AccessiblePlatinum.Core;

/// <summary>The D-pad and the run button, which the project holds for the player while it walks them.</summary>
public interface IPad
{
    /// <summary>Whether the player held a direction of the D-pad in the last frame.</summary>
    bool PlayerHoldsDirection { get; }

    /// <summary>
    /// From the next frame on, until the next call: that direction and B held and no other direction,
    /// whatever the player presses; with null, no direction at all.
    /// </summary>
    void Hold(Heading? direction);

    /// <summary>The D-pad and B are the player's again.</summary>
    void Release();
}
