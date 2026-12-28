namespace AccessiblePlatinum.Core;

/// <summary>
/// The task the game runs while a gym lift carries the player, which a walk under way outlives, as it does
/// <see cref="Landing"/> (frames traced, docs/implementation/canalave-gym.md).
/// </summary>
internal sealed class GymRide
{
    // Busy frames: the longest ride takes 124, and the task ends 5 after the character is at the end (traced); the rest is margin.
    private const int MostFrames = 200;
    private const int MostFramesAtTheEnd = 12;

    private readonly LiftEnd _end;
    private int _frames;
    private int _framesAtTheEnd;

    public GymRide(LiftEnd end, Ride ride)
    {
        _end = end;
        Ride = ride;
    }

    public Ride Ride { get; }

    /// <summary>Whether the task still under way, one busy frame more, can be the ride, given where the player is.</summary>
    public bool CanStillBe(Tile player, int height)
    {
        _frames++;
        _framesAtTheEnd += new LiftEnd(player, height) == _end ? 1 : 0;
        return _frames <= MostFrames && _framesAtTheEnd <= MostFramesAtTheEnd;
    }
}
