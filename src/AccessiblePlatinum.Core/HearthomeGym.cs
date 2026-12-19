using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The puzzle of the Hearthome Gym's two trainer rooms (ST-71): the red doors, each named by its mark, and the blue
/// tile the saved game keeps for the time the player came in. The facts are the decompilation's (pret/pokeplatinum,
/// commit 79f40c4: src/overlay008/gym_features.c, include/overlay008/gym_features.h); a trace of the Spanish Platinum
/// found the saved game as docs/implementation/hearthome-gym.md says.
/// </summary>
internal static class HearthomeGym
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

    private static readonly Room[] Rooms =
    {
        new(FirstTrainerRoom, GymMark.Circle, new[] { 4, 8, 12 }, new Tile(1, 3), 15, 8),
        new(SecondTrainerRoom, GymMark.Sun, new[] { 4, 9, 14, 19, 24 }, new Tile(1, 3), 27, 20),
    };

    private static readonly MessageId[] Words =
    {
        MessageId.MarkCircle, MessageId.MarkSquare, MessageId.MarkTriangle, MessageId.MarkSun,
        MessageId.MarkRing, MessageId.MarkMoon, MessageId.MarkStar, MessageId.MarkHeart,
    };

    private static readonly PlaceNameId[] DoorNames =
    {
        PlaceNameId.GymDoorCircle, PlaceNameId.GymDoorSquare, PlaceNameId.GymDoorTriangle, PlaceNameId.GymDoorSun,
        PlaceNameId.GymDoorRing, PlaceNameId.GymDoorMoon, PlaceNameId.GymDoorStar, PlaceNameId.GymDoorHeart,
    };

    /// <summary>The name of the red door at a tile of a trainer room, by its place and never by where it leads; null elsewhere.</summary>
    public static DoorName? DoorAt(uint map, Tile tile)
    {
        foreach (var room in Rooms)
        {
            var column = System.Array.IndexOf(room.DoorColumns, tile.X);
            if (room.Map == map && tile.Z == DoorRow && column >= 0)
            {
                return DoorNames[(int)room.FirstMark + column];
            }
        }

        return null;
    }

    /// <summary>The word of a mark, as the blue tile says it.</summary>
    public static MessageId Word(GymMark mark) => Words[(int)mark];

    /// <summary>
    /// The blue tile of the view's map: none outside the trainer rooms, nor while the saved game doesn't hold this
    /// room's puzzle (as between the frames of a room change). Null when the saved game can't be read.
    /// </summary>
    public static IReadOnlyList<BlueTile>? BlueTileOf(OverworldView view)
    {
        var none = new List<BlueTile>();
        var room = System.Array.Find(Rooms, each => each.Map == view.Map);
        if (room is null)
        {
            return none;
        }

        if (view.SavedGame.ReadMapFeatures() is not { } features)
        {
            return null;
        }

        var buffer = features.Buffer;
        var right = LittleEndian.UInt16(buffer, RightDoorOffset) - (int)room.FirstMark;
        var tile = new Tile(LittleEndian.UInt16(buffer, TileXOffset), LittleEndian.UInt16(buffer, TileZOffset));
        var holdsThePuzzle = features.Id == GymFeaturesId && LittleEndian.UInt16(buffer, InitializedOffset) == 1
            && right >= 0 && right < room.DoorColumns.Length && room.Holds(tile);
        if (holdsThePuzzle)
        {
            none.Add(new BlueTile(tile, (GymMark)((int)room.FirstMark + right)));
        }

        return none;
    }

    private sealed record Room(uint Map, GymMark FirstMark, int[] DoorColumns, Tile Origin, int Width, int Height)
    {
        public bool Holds(Tile tile) => tile.X >= Origin.X && tile.X < Origin.X + Width && tile.Z >= Origin.Z && tile.Z < Origin.Z + Height;
    }
}
