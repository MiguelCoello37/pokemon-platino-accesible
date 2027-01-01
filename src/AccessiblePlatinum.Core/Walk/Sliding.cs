namespace AccessiblePlatinum.Core;

/// <summary>
/// A slide over ice during a walk (ST-97): nothing is held until the character rests, or the game would start the next push
/// as the slide stops, and the way is looked for again from where they really are.
/// </summary>
internal sealed class Sliding : Takeover
{
    private readonly WayOfMap _ways;
    private readonly LandCells _cells = new();
    private bool _sliding;

    public Sliding(WayOfMap ways)
    {
        _ways = ways;
    }

    public override WalkFrame? OnFree(OverworldView view)
    {
        var slid = _sliding;
        if (!_ways.TryReadSliding(view, _cells, out _sliding))
        {
            return WalkAction.Unreadable;
        }

        if (_sliding)
        {
            return WalkAction.HoldNothing;
        }

        return slid ? WalkAction.LookAgain : null;
    }

    // Whoever stops a slide, a trainer or a battle, ends the walk.
    public override WalkFrame? OnTaken(OverworldView? view) => null;
}
