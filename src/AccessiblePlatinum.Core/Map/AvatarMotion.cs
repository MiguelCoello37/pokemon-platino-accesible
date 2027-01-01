namespace AccessiblePlatinum.Core;

/// <summary>What the player's avatar is doing (docs/implementation/snowpoint-gym.md, "A slide in memory").</summary>
/// <param name="Forced">Whether the game moves the character by itself; a trainer who stops them leaves it on.</param>
/// <param name="Moving">Whether they are moving or pushing against something, and not at rest or turning.</param>
/// <param name="UnderWay">Whether the move has gone past its first frame: never, for a push against a wall.</param>
internal readonly record struct AvatarMotion(bool Forced, bool Moving, bool UnderWay);
