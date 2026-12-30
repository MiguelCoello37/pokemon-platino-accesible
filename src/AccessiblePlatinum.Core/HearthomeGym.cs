using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The puzzle of the Hearthome Gym's two trainer rooms (ST-71): the red doors, each named by its mark, and the blue
/// tile the saved game keeps for the time the player came in. The facts are the decompilation's (pret/pokeplatinum,
/// commit 79f40c4: src/overlay008/gym_features.c, include/overlay008/gym_features.h); a trace of the Spanish Platinum
/// found the saved game as docs/implementation/hearthome-gym.md says.
/// </summary>
internal sealed class HearthomeGym : IMapWithPoints
{
    // The maps of the two trainer rooms, and the row of their red doors.
    private const uint FirstTrainerRoom = 89;
    private const uint SecondTrainerRoom = 90;
    private const int DoorRow = 2;

    // The id of the persisted map features of the gym (DYNAMIC_MAP_FEATURES_HEARTHOME_GYM).
    private const uint GymFeaturesId = 2;

    // HearthomeGymPersistedFeatures: initialized, the right door's id, and the tile's x and z (2 bytes each).
    private const int InitializedOffset = 0;
    private const int RightDoorOffset = 2;
    private const int TileXOffset = 4;
    private const int TileZOffset = 6;

    // The doors' columns, and the doors' ids that run on from room 1 to room 2, are the decompilation's (see above).
    private const int FirstRoomFirstDoorId = 0;
    private const int SecondRoomFirstDoorId = 3;

    // The origin of both rooms' floor; each room's size is its Width and Height.
    private static readonly Tile RoomOrigin = new(1, 3);

    private static readonly Room[] Rooms =
    {
        new(FirstTrainerRoom, FirstRoomFirstDoorId, 15, 8, new Door[] { new(4, GymMark.Circle), new(8, GymMark.Square), new(12, GymMark.Triangle) }),
        new(SecondTrainerRoom, SecondRoomFirstDoorId, 27, 20, new Door[] { new(4, GymMark.Sun), new(9, GymMark.Ring), new(14, GymMark.Moon), new(19, GymMark.Star), new(24, GymMark.Heart) }),
    };

    public bool Has(uint map) => Rooms.Any(each => each.Map == map);

    public IReadOnlyList<IPointOfInterest>? PointsOf(OverworldView view) => BlueTileOf(view);

    /// <summary>The name of the red door at a tile of a trainer room, by its place and never by where it leads; null elsewhere.</summary>
    public static DoorName? DoorAt(uint map, Tile tile)
    {
        var room = System.Array.Find(Rooms, each => each.Map == map);
        if (room is null || tile.Z != DoorRow)
        {
            return null;
        }

        var door = room.Doors.FirstOrDefault(each => each.Column == tile.X);
        return door is null ? null : NameOf(door.Mark);
    }

    /// <summary>The word of a mark, as the blue tile says it.</summary>
    public static MessageId Word(GymMark mark) => mark switch
    {
        GymMark.Circle => MessageId.MarkCircle,
        GymMark.Square => MessageId.MarkSquare,
        GymMark.Triangle => MessageId.MarkTriangle,
        GymMark.Sun => MessageId.MarkSun,
        GymMark.Ring => MessageId.MarkRing,
        GymMark.Moon => MessageId.MarkMoon,
        GymMark.Star => MessageId.MarkStar,
        _ => MessageId.MarkHeart,
    };

    /// <summary>
    /// The blue tile of the view's map: none outside the trainer rooms, nor while the saved game doesn't hold this
    /// room's puzzle (as between the frames of a room change). Null when the saved game can't be read.
    /// </summary>
    public static IReadOnlyList<BlueTile>? BlueTileOf(OverworldView view)
    {
        var tiles = new List<BlueTile>();
        var room = System.Array.Find(Rooms, each => each.Map == view.Map);
        if (room is null)
        {
            return tiles;
        }

        if (view.SavedGame.ReadMapFeatures() is not { } features)
        {
            return null;
        }

        if (features.Id != GymFeaturesId || LittleEndian.UInt16(features.Buffer, InitializedOffset) != 1)
        {
            return tiles;
        }

        var right = LittleEndian.UInt16(features.Buffer, RightDoorOffset) - room.FirstDoorId;
        var tile = new Tile(LittleEndian.UInt16(features.Buffer, TileXOffset), LittleEndian.UInt16(features.Buffer, TileZOffset));
        if (right >= 0 && right < room.Doors.Length && room.Holds(tile))
        {
            tiles.Add(new BlueTile(tile, room.Doors[right].Mark));
        }

        return tiles;
    }

    private static PlaceNameId NameOf(GymMark mark) => mark switch
    {
        GymMark.Circle => PlaceNameId.GymDoorCircle,
        GymMark.Square => PlaceNameId.GymDoorSquare,
        GymMark.Triangle => PlaceNameId.GymDoorTriangle,
        GymMark.Sun => PlaceNameId.GymDoorSun,
        GymMark.Ring => PlaceNameId.GymDoorRing,
        GymMark.Moon => PlaceNameId.GymDoorMoon,
        GymMark.Star => PlaceNameId.GymDoorStar,
        _ => PlaceNameId.GymDoorHeart,
    };

    private sealed record Door(int Column, GymMark Mark);

    private sealed record Room(uint Map, int FirstDoorId, int Width, int Height, Door[] Doors)
    {
        public bool Holds(Tile tile) => tile.X >= RoomOrigin.X && tile.X < RoomOrigin.X + Width && tile.Z >= RoomOrigin.Z && tile.Z < RoomOrigin.Z + Height;
    }
}
