using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The map objects manager as the game keeps it: how many objects it has room for, and the array of them, each a
/// `MapObject` of 0x128 bytes of which the first 0x78 are read (docs/implementation/map-objects.md; pret/pokeplatinum,
/// commit 79f40c4, src/map_object.c).
/// </summary>
internal static class MapObjects
{
    /// <summary>The local id of the player's own object (include/constants/map_object.h).</summary>
    public const int PlayerLocalId = 255;

    private const int CountOffset = 0x04;
    private const int ArrayOffset = 0x124;
    private const int ManagerLength = 0x128;
    private const uint ObjectSize = 0x128;
    private const int ObjectReadLength = 0x78;
    private const uint MostObjects = 1024;
    private const int StatusOffset = 0x00;
    private const int LocalIdOffset = 0x08;
    private const int MapHeaderOffset = 0x0C;
    private const int GraphicsOffset = 0x10;
    private const int FacingOffset = 0x28;
    private const int InitialXOffset = 0x4C;
    private const int InitialZOffset = 0x54;
    private const int XOffset = 0x64;
    private const int ZOffset = 0x6C;
    // The height of the object's position (pos.y), with 12 bits of fraction (traced, ST-78).
    private const int HeightOffset = 0x74;
    private const int HeightFraction = 12;
    // What A runs on the object: `script` of `MapObject` (include/map_object.h).
    private const int ScriptOffset = 0x20;
    // The first word of the object's own data, which a map's features fill (MapObject_GetDataAt).
    private const int DataOffset = 0x38;
    private const uint InUseBit = 0x1;
    private const uint HiddenBit = 0x200;
    // MAP_OBJ_STATUS_18: the game's collisions skip the object, as with who follows the player (src/map_object_move.c, sub_02063F00).
    private const uint NotSolidBit = 0x40000;
    // MAP_OBJ_STATUS_ON_ELEVATED_BRIDGE (include/constants/map_object.h).
    private const uint OnBridgeBit = 0x10000000;

    /// <summary>The player's own object among them; null when it isn't there.</summary>
    public static MapObjectRecord? Player(IReadOnlyList<MapObjectRecord> objects) =>
        objects.Where(each => each.InUse && each.LocalId == PlayerLocalId).Cast<MapObjectRecord?>().FirstOrDefault();

    /// <summary>The objects that shut the tile they are on, on a map with no rule of its own for it; the player isn't one.</summary>
    public static IEnumerable<MapObjectRecord> Standing(IEnumerable<MapObjectRecord> objects) =>
        objects.Where(each => each.InUse && each.Solid && !each.Hidden && each.LocalId != PlayerLocalId);

    /// <summary>The objects, in the order the game keeps them, the free ones too; null when they can't be read.</summary>
    public static IReadOnlyList<MapObjectRecord>? Read(IMemory memory, uint manager)
    {
        var header = new byte[ManagerLength];
        if (!memory.TryReadBytes(manager, header))
        {
            return null;
        }

        var count = LittleEndian.UInt32(header, CountOffset);
        var array = LittleEndian.UInt32(header, ArrayOffset);
        if (count > MostObjects || (count > 0 && !MainRam.Contains(array)))
        {
            return null;
        }

        var objects = new List<MapObjectRecord>();
        var bytes = new byte[ObjectReadLength];
        for (var i = 0; i < count; i++)
        {
            if (!memory.TryReadBytes(array + (ObjectSize * (uint)i), bytes))
            {
                return null;
            }

            var status = LittleEndian.UInt32(bytes, StatusOffset);
            objects.Add(new MapObjectRecord(
                (status & InUseBit) != 0,
                (status & HiddenBit) != 0,
                (status & NotSolidBit) == 0,
                (int)LittleEndian.UInt32(bytes, LocalIdOffset),
                LittleEndian.UInt32(bytes, MapHeaderOffset),
                (int)LittleEndian.UInt32(bytes, GraphicsOffset),
                (int)LittleEndian.UInt32(bytes, FacingOffset),
                new Tile((int)LittleEndian.UInt32(bytes, InitialXOffset), (int)LittleEndian.UInt32(bytes, InitialZOffset)),
                new Tile((int)LittleEndian.UInt32(bytes, XOffset), (int)LittleEndian.UInt32(bytes, ZOffset)),
                (status & OnBridgeBit) != 0,
                (int)LittleEndian.UInt32(bytes, DataOffset),
                Rounded((int)LittleEndian.UInt32(bytes, HeightOffset)),
                (int)LittleEndian.UInt32(bytes, ScriptOffset)));
        }

        return objects;
    }

    private static int Rounded(int fixedPoint) => (fixedPoint + (1 << (HeightFraction - 1))) >> HeightFraction;
}
