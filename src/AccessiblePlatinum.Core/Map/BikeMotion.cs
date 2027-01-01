namespace AccessiblePlatinum.Core;

/// <summary>How the bike goes: its speed, 0 to 3, and whether it rolls on when the direction is let go.</summary>
internal readonly record struct BikeMotion(int Speed, bool Rolls);
