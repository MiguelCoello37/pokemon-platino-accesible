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

    private readonly GymLift _lift;
    private readonly FloorTile _end;
    private int _frames;
    private int _framesAtTheEnd;

    /// <param name="bits">Where each lift is, once this one has begun to move.</param>
    public GymRide(GymLift lift, uint bits)
    {
        _lift = lift;
        _end = lift.EndOf(bits);
        Ride = lift.OtherEnd(bits).RideTo(_end);
    }

    public Ride Ride { get; }

    /// <summary>
    /// Whether the task still under way, one busy frame more, can be the ride: off the lift's line, a save state was loaded.
    /// </summary>
    public bool CanStillBe(FloorTile player)
    {
        _frames++;
        _framesAtTheEnd += player == _end ? 1 : 0;
        return _lift.Crosses(player) && _frames <= MostFrames && _framesAtTheEnd <= MostFramesAtTheEnd;
    }
}
