namespace AccessiblePlatinum.Core;

/// <summary>
/// The task the game runs to take a surfing player ashore, which a walk under way outlives. Nothing tells it from a
/// battle or an event on its first frame but the tile the player takes on the next one (plan core/st-83, D2; traced,
/// docs/implementation/surfing.md): one more frame of it, and the tile is the shore's.
/// </summary>
internal sealed class Landing
{
    // Busy frames: the player takes the shore's tile after 1, and the task is over after 15 (traced); the rest is margin.
    private const int FramesBeforeTheShore = 4;
    private const int MostFrames = 60;

    private readonly Tile _shore;
    private int _frames;

    public Landing(Tile shore)
    {
        _shore = shore;
    }

    /// <summary>Whether the task still under way, one busy frame more, can be the landing, given the player's tile.</summary>
    public bool CanStillBe(Tile player)
    {
        _frames++;
        return _frames <= FramesBeforeTheShore || (player == _shore && _frames <= MostFrames);
    }
}
