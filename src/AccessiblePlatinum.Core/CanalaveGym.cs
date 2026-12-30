using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The Canalave Gym as the game keeps it while it is on screen (ST-91): the walls of its floors and the table of its
/// lifts, in the overlay the game loads with it (pret/pokeplatinum, commit 79f40c4: src/overlay008/gym_features.c,
/// sCanalaveGymCollisionMaps and sCanalavePlatformPaths), and where each lift is, in the saved game
/// (docs/implementation/canalave-gym.md).
/// </summary>
internal sealed class CanalaveGym : IMapWithGround, IMapWithStanding, IMapWithLifts
{
    public const uint Map = 35;

    // The id of the persisted map features of the gym (DYNAMIC_MAP_FEATURES_CANALAVE_GYM); the buffer's first 4 bytes
    // are the lifts' bits.
    private const uint GymFeaturesId = 3;

    private const int FloorCount = 4;
    private const int WallsLength = FloorCount * GymFloors.Side * GymFloors.Side;
    private const byte Wall = 1;

    // A lift of the table: its model, then x, height in tiles and z of its end A, and of its end B, a byte each.
    private const int LiftCount = 24;
    private const int LiftLength = 16;
    private const int EndAOffset = 4;
    private const int EndBOffset = 7;
    private const int EndHeightOffset = 1;
    private const int EndZOffset = 2;
    private const int HeightPerTile = 16;
    private const int FirstFloor = 0;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;

    public CanalaveGym(IMemory memory, AddressTable addresses)
    {
        _memory = memory;
        _addresses = addresses;
    }

    public bool Has(uint map) => map == Map;

    // Nobody surfs indoors.
    public bool TryReadGround(WayAsked asked, out IGround? ground)
    {
        ground = null;
        if (!TryReadFloors(asked.View, out var floors))
        {
            return false;
        }

        ground = new CanalaveGround(asked.Terrain, floors, MapObjects.Standing(asked.Objects).Select(FloorTile.Of), GoalHeight(asked));
        return true;
    }

    /// <summary>None: who stands is in the way on their floor alone, which the gym's ground minds.</summary>
    public IEnumerable<MapObjectRecord> InTheWay(IReadOnlyList<MapObjectRecord> objects) => Array.Empty<MapObjectRecord>();

    /// <summary>False also when the saved game doesn't keep this gym's lifts.</summary>
    public bool TryReadBits(OverworldView view, out uint bits)
    {
        bits = 0;
        if (view.SavedGame.ReadMapFeatures() is not { Id: GymFeaturesId } features)
        {
            return false;
        }

        bits = LittleEndian.UInt32(features.Buffer, 0);
        return true;
    }

    public bool TryRead(OverworldView view, out LiftSet lifts)
    {
        lifts = null!;
        if (!TryReadFloors(view, out var floors))
        {
            return false;
        }

        lifts = floors.Lifts;
        return true;
    }

    /// <summary>False when something can't be read, or what is there isn't the gym's, as before the game has loaded it.</summary>
    private bool TryReadFloors(OverworldView view, out GymFloors floors)
    {
        floors = null!;
        var walls = new byte[WallsLength];
        var table = new byte[LiftCount * LiftLength];
        if (!TryReadBits(view, out var bits)
            || !_memory.TryReadBytes(_addresses.CanalaveWalls, walls)
            || !_memory.TryReadBytes(_addresses.CanalaveLifts, table)
            || walls.Any(each => each > Wall))
        {
            return false;
        }

        var lifts = new List<Lift>();
        for (var number = 0; number < LiftCount; number++)
        {
            if (EndAt(table, (number * LiftLength) + EndAOffset) is not { } a || EndAt(table, (number * LiftLength) + EndBOffset) is not { } b)
            {
                return false;
            }

            lifts.Add(new Lift(number, a, b));
        }

        floors = new GymFloors(walls.Select(each => each == Wall).ToArray(), new LiftSet(lifts, bits));
        return true;
    }

    // A person's own; the gym's exit and statues are on its first floor.
    private static int GoalHeight(WayAsked asked) =>
        asked.Goal is { Kind: PointKind.Person } person
            ? asked.Objects.Where(each => each.InUse && each.LocalId == person.Id).Select(each => each.Height).DefaultIfEmpty(FirstFloor).First()
            : FirstFloor;

    // Null off the floors: before the overlay is loaded, memory holds something else there.
    private static FloorTile? EndAt(byte[] table, int offset)
    {
        var tile = new Tile(table[offset], table[offset + EndZOffset]);
        var height = table[offset + EndHeightOffset] * HeightPerTile;
        return tile.X < GymFloors.Side && tile.Z < GymFloors.Side
            && height % GymFloors.FloorHeight == 0 && height / GymFloors.FloorHeight < FloorCount
            ? new FloorTile(tile, height)
            : null;
    }
}
