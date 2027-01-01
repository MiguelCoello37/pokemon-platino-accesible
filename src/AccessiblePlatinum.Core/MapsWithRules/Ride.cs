namespace AccessiblePlatinum.Core;

/// <summary>Which way a gym lift takes whoever steps on it (glossary: gym lift): up or down a floor, or across a gap of its own.</summary>
internal enum Ride
{
    LiftUp,
    LiftDown,
    PlatformLeft,
    PlatformRight,
    PlatformUp,
    PlatformDown,
}
