namespace AccessiblePlatinum.Core;

/// <summary>
/// The three lifts of Iron Island's cave: constants of the game's code (pret/pokeplatinum, commit 79f40c4:
/// src/platform_lift.c), not of its maps, and where each is, in the saved game (docs/implementation/iron-island-lifts.md).
/// </summary>
internal static class RoomLifts
{
    // DYNAMIC_MAP_FEATURES_PLATFORM_LIFT_ROOM, whose buffer starts with where the lift is and which it is, 2 bytes each.
    private const uint FeaturesId = 7;
    private const int WhereOffset = 0;
    private const int WhichOffset = 2;
    private const int Up = 1;

    private const int LowHeight = 16;
    private const int HighHeight = 144;

    private static readonly RoomLift[] All =
    {
        Room(291, 0, new Tile(10, 23), new Tile(11, 23)),
        Room(293, 1, new Tile(18, 44), new Tile(19, 44)),
        Room(294, 2, new Tile(8, 11), new Tile(9, 11)),
    };

    /// <summary>The lift of a map; null where there is none.</summary>
    public static RoomLift? Of(uint map)
    {
        foreach (var each in All)
        {
            if (each.Map == map)
            {
                return each;
            }
        }

        return null;
    }

    /// <summary>
    /// Where the lift is, bit 0 set with it up. False when the saved game can't be read, or doesn't keep this room's lift
    /// as down or up.
    /// </summary>
    public static bool TryReadBits(OverworldView view, RoomLift room, out uint bits)
    {
        bits = 0;
        if (view.SavedGame.ReadMapFeatures() is not { Id: FeaturesId } features
            || LittleEndian.UInt16(features.Buffer, WhichOffset) != room.SavedNumber
            || LittleEndian.UInt16(features.Buffer, WhereOffset) is var where && where > Up)
        {
            return false;
        }

        bits = where;
        return true;
    }

    private static RoomLift Room(uint map, int savedNumber, Tile first, Tile ridden) =>
        new(map, savedNumber, new Lift(0, new FloorTile(ridden, LowHeight), new FloorTile(ridden, HighHeight)), first);
}
