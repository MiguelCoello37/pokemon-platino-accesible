using System;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Does in a gym what the hint just heard says to do.</summary>
internal interface IHintFollower
{
    /// <summary>What V says once there is nothing left to follow.</summary>
    string Open { get; }

    void Follow(string heard);
}

/// <summary>A gym's fake whose puzzle V helps with.</summary>
internal interface IHintedGym
{
    /// <summary>The steps that follow its hints.</summary>
    Type Follower { get; }
}
