namespace AccessiblePlatinum.Core;

/// <summary>
/// The lifts of the Canalave Gym as a walk minds them (plan core/st-91, section 2): which one the character has stepped
/// on, and which one has started to carry them. On any other map it finds none.
/// </summary>
internal sealed class LiftWatch
{
    private readonly CanalaveGym _gym;
    private uint? _bits;

    public LiftWatch(CanalaveGym gym)
    {
        _gym = gym;
    }

    /// <summary>A walk begins: the lifts may have moved since the last one.</summary>
    public void Forget() => _bits = null;

    /// <summary>A frame with the character free: where each lift is. False when it can't be read.</summary>
    public bool See(OverworldView view) => CanalaveGym.TryReadLifts(view, out _bits);

    /// <summary>Whether a lift rests on the player's tile.</summary>
    public bool RestsAt(OverworldView view, MapObjectRecord player) =>
        _bits is { } bits && _gym.TryRead(view, out var floors) && floors.LiftAt(FloorTile.Of(player), bits) is not null;

    /// <summary>
    /// The ride a busy frame starts: that of the lift that has moved since the last free frame with the player on it. The
    /// game moves its bit and starts the task in one call. Null when the task is something else, or the gym can't be
    /// read: the task may be the exit's, with the gym already going from memory.
    /// </summary>
    public GymRide? Started(OverworldView view, MapObjectRecord player) =>
        _bits is { } before && _gym.TryRead(view, out var floors) && floors.LiftMoved(FloorTile.Of(player), before) is { } lift
            ? new GymRide(lift, floors.Bits)
            : null;
}
