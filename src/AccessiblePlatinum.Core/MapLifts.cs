namespace AccessiblePlatinum.Core;

/// <summary>Whose lifts the player's map has: the Canalave Gym's, a room's of Iron Island's cave, or none.</summary>
internal sealed class MapLifts
{
    private readonly CanalaveGym _gym;

    public MapLifts(CanalaveGym gym)
    {
        _gym = gym;
    }

    /// <summary>
    /// Where each lift is, a bit each, cheap enough for every frame. False when it can't be read; `bits` is null on a map
    /// with no lifts.
    /// </summary>
    public bool TryReadBits(OverworldView view, out uint? bits)
    {
        if (RoomLifts.Of(view.Map) is not { } room)
        {
            return CanalaveGym.TryReadLifts(view, out bits);
        }

        var read = RoomLifts.TryReadBits(view, room, out var found);
        bits = read ? found : null;
        return read;
    }

    /// <summary>The map's lifts as they are now. False on a map with none, and when they can't be read.</summary>
    public bool TryRead(OverworldView view, out LiftSet lifts)
    {
        lifts = null!;
        if (RoomLifts.Of(view.Map) is { } room)
        {
            if (!RoomLifts.TryReadBits(view, room, out var bits))
            {
                return false;
            }

            lifts = new LiftSet(new[] { room.Lift }, bits);
            return true;
        }

        if (view.Map != CanalaveGym.Map || !_gym.TryRead(view, out var floors))
        {
            return false;
        }

        lifts = floors.Lifts;
        return true;
    }
}
