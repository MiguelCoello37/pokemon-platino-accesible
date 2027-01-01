using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The rooms whose lift is the game's feature for a room with one (pret/pokeplatinum, commit 79f40c4:
/// src/platform_lift.c), and where each lift is, in the saved game (docs/implementation/iron-island-lifts.md).
/// </summary>
internal sealed class RoomLifts : IMapWithGround, IMapWithLifts
{
    // DYNAMIC_MAP_FEATURES_PLATFORM_LIFT_ROOM, whose buffer starts with where the lift is and which it is, 2 bytes each.
    private const uint FeaturesId = 7;
    private const int WhereOffset = 0;
    private const int WhichOffset = 2;
    private const int Up = 1;

    private readonly IReadOnlyList<RoomLift> _rooms;

    public RoomLifts(IReadOnlyList<RoomLift> rooms)
    {
        _rooms = rooms;
    }

    public bool Has(uint map) => Of(map) is not null;

    // The rooms have no water, so a player who surfs isn't minded.
    public bool TryReadGround(WayAsked asked, out IGround? ground)
    {
        ground = null;
        if (Of(asked.View.Map) is not { } room || !TryReadBits(asked.View, out var bits))
        {
            return false;
        }

        ground = new RoomLiftGround(asked.Terrain, room, bits);
        return true;
    }

    /// <summary>
    /// Bit 0 is set with the lift up. False also when the saved game doesn't keep this room's lift as down or up.
    /// </summary>
    public bool TryReadBits(OverworldView view, out uint bits)
    {
        bits = 0;
        if (Of(view.Map) is not { } room
            || view.SavedGame.ReadMapFeatures() is not { Id: FeaturesId } features
            || LittleEndian.UInt16(features.Buffer, WhichOffset) != room.SavedNumber
            || LittleEndian.UInt16(features.Buffer, WhereOffset) is var where && where > Up)
        {
            return false;
        }

        bits = where;
        return true;
    }

    public bool TryRead(OverworldView view, out LiftSet lifts)
    {
        lifts = null!;
        if (Of(view.Map) is not { } room || !TryReadBits(view, out var bits))
        {
            return false;
        }

        lifts = new LiftSet(new[] { room.Lift }, bits);
        return true;
    }

    private RoomLift? Of(uint map) => _rooms.FirstOrDefault(each => each.Map == map);
}
