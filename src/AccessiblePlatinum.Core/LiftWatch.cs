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

    /// <summary>A frame with the character free: where each lift is. False when it can't be read.</summary>
    public bool See(OverworldView view) => CanalaveGym.TryReadLifts(view, out _bits);

    /// <summary>Whether a lift rests on the player's tile.</summary>
    public bool RestsAt(OverworldView view, MapObjectRecord player) =>
        _bits is { } bits && _gym.TryRead(view, out var floors) && floors.LiftAt(new LiftEnd(player.Tile, player.Height), bits) is not null;

    /// <summary>
    /// The ride a busy frame starts: that of the lift that has moved since the last free frame with the player on it. The
    /// game moves its bit and starts the task in one call. Null when the task is something else.
    /// </summary>
    public GymRide? Started(OverworldView view, MapObjectRecord player)
    {
        if (_bits is not { } before || !_gym.TryRead(view, out var floors) || floors.LiftMoved(player.Tile, player.Height, before) is not { } lift)
        {
            return null;
        }

        var end = lift.EndOf(floors.Bits);
        return new GymRide(end, lift.OtherEnd(floors.Bits).RideTo(end));
    }
}
