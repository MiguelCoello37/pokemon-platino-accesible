using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The three rooms of Iron Island's cave with a lift: constants of the game's code (pret/pokeplatinum, commit 79f40c4:
/// src/platform_lift.c), not of its maps.
/// </summary>
internal static class IronIslandLifts
{
    private const int LowHeight = 16;
    private const int HighHeight = 144;

    public static readonly IReadOnlyList<RoomLift> Rooms = new[]
    {
        Room(291, 0, new Tile(10, 23), new Tile(11, 23)),
        Room(293, 1, new Tile(18, 44), new Tile(19, 44)),
        Room(294, 2, new Tile(8, 11), new Tile(9, 11)),
    };

    private static RoomLift Room(uint map, int savedNumber, Tile first, Tile ridden) =>
        new(map, savedNumber, new Lift(0, new FloorTile(ridden, LowHeight), new FloorTile(ridden, HighHeight)), first);
}
