namespace AccessiblePlatinum.Core;

/// <summary>
/// The task of a door, or of a warp left by pushing out of it, expected of the push that goes through the goal. Any task
/// is taken for it, and so is a frame with no overworld: what follows is the end of the walk.
/// </summary>
internal sealed class GoingThrough : Takeover
{
    private bool _expected;

    public override WalkFrame? OnPush(WalkPush push)
    {
        _expected = push.ThroughTheGoal;
        return null;
    }

    public override WalkFrame? OnTaken(OverworldView? view) => _expected ? WalkAction.GoThrough : null;
}
