namespace AccessiblePlatinum.Core;

/// <summary>A push of the walk, as it is about to be made.</summary>
/// <param name="From">The character's tile.</param>
/// <param name="Facing">The way the character looks, as their map object keeps it.</param>
/// <param name="Kind">What the push does on the way.</param>
/// <param name="ThroughTheGoal">Whether it is the one that goes into the goal, or out by it, to another map.</param>
internal readonly record struct WalkPush(Tile From, int Facing, Heading Heading, MoveKind Kind, bool ThroughTheGoal)
{
    public Tile Target => From.Step(Heading);

    public bool FacesTheTarget => Facing == Heading.Facing();
}
