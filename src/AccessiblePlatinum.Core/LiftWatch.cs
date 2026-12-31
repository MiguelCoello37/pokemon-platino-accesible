namespace AccessiblePlatinum.Core;

/// <summary>
/// The lifts of a map as a walk minds them (plans core/st-91 and core/st-92, section 2; core/st-95): which one the character has
/// stepped on, and which one has started to carry them. On a map with none it finds none.
/// </summary>
internal sealed class LiftWatch
{
    // Busy frames a lift may take to move once its task has started: 1 traced in Iron Island's cave; the rest is margin.
    private const int MostFramesToMove = 4;

    private readonly MapsWithRules _maps;
    private uint? _bits;
    private int _busyFrames;

    public LiftWatch(MapsWithRules maps)
    {
        _maps = maps;
    }

    /// <summary>A walk begins: the lifts may have moved since the last one.</summary>
    public void Forget() => _bits = null;

    /// <summary>A frame with the character free: where each lift is. False when it can't be read.</summary>
    public bool See(OverworldView view)
    {
        _busyFrames = 0;
        _bits = null;
        if (_maps.Of<IMapWithLifts>(view.Map) is not { } map)
        {
            return true;
        }

        if (!map.TryReadBits(view, out var bits))
        {
            return false;
        }

        _bits = bits;
        return true;
    }

    /// <summary>Whether a lift rests on the player's tile.</summary>
    public bool RestsAt(OverworldView view, MapObjectRecord player) =>
        _bits is { } bits && TryRead(view, out var lifts) && lifts.LiftAt(FloorTile.Of(player), bits) is not null;

    /// <summary>
    /// Whether the task of a busy frame may still turn out to be a ride: some lifts move one frame after their task
    /// starts. Asked once a busy frame.
    /// </summary>
    public bool IsAboutToMove(OverworldView view, MapObjectRecord player) =>
        ++_busyFrames <= MostFramesToMove && RestsAt(view, player);

    /// <summary>
    /// The ride a busy frame starts: that of the lift that has moved since the last free frame with the player on it. Null
    /// when the task is something else, or the lifts can't be read: the task may be the map's exit, with the map already
    /// going from memory.
    /// </summary>
    public LiftRide? Started(OverworldView view, MapObjectRecord player) =>
        _bits is { } before && TryRead(view, out var lifts) && lifts.LiftMoved(FloorTile.Of(player), before) is { } lift
            ? new LiftRide(lift, lifts.Bits)
            : null;

    private bool TryRead(OverworldView view, out LiftSet lifts)
    {
        lifts = null!;
        return _maps.Of<IMapWithLifts>(view.Map)?.TryRead(view, out lifts) ?? false;
    }
}
