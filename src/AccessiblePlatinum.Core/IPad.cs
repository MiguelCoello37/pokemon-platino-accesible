namespace AccessiblePlatinum.Core;

/// <summary>The D-pad, the run button and A, which the project holds for the player while it walks them.</summary>
public interface IPad
{
    /// <summary>Whether the player held a direction of the D-pad in the last frame.</summary>
    bool PlayerHoldsDirection { get; }

    /// <summary>
    /// From the next frame on, until the next call: that direction and B held and no other direction,
    /// whatever the player presses; with null, no direction at all, and B is the player's.
    /// </summary>
    void Hold(Heading? direction);

    /// <summary>From the next frame on, until the next call: A held and no direction, whatever the player presses. B is the player's.</summary>
    void HoldA();

    /// <summary>The D-pad, B and A are the player's again.</summary>
    void Release();
}
