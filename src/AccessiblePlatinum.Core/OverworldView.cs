using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The overworld as one frame showed it: the map, the player's tile, and where to read its
/// doors, the land of the outdoors and the saved game.
/// </summary>
internal sealed class OverworldView
{
    // WarpEvent: x, z and the map it leads to (2 bytes each).
    private const uint DoorSize = 0x0C;
    private const int DoorXOffset = 0x00;
    private const int DoorZOffset = 0x02;
    private const int DoorDestinationOffset = 0x04;

    // MapObjectManager: how many objects it has room for and the array of them (4 bytes each); a MapObject is 0x128 bytes long,
    // and its fields are read from the first 0x70 (docs/implementation/map-objects.md).
    private const int ObjectCountOffset = 0x04;
    private const int ObjectArrayOffset = 0x124;
    private const int ManagerLength = 0x128;
    private const uint ObjectSize = 0x128;
    private const int ObjectReadLength = 0x70;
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
    private const uint InUseBit = 0x1;
    private const uint HiddenBit = 0x200;

    // MapMatrix: the land of each cell of the outdoors (2 bytes each), by rows of 30 (plan core/st-25,
    // section 1: pret/pokeplatinum, commit 79f40c4, include/map_matrix.h).
    private const uint LandOffset = 0xA92;
    private const uint LandSize = 2;
    private const int CellsPerRow = 30;

    private readonly IMemory _memory;
    private readonly uint _doors;
    private readonly int _doorCount;
    private readonly uint _mapMatrix;
    private readonly uint _mapObjects;

    public OverworldView(IMemory memory, uint map, Tile player, uint doors, int doorCount, uint mapMatrix, uint mapObjects, SavedGame savedGame)
    {
        _memory = memory;
        Map = map;
        Player = player;
        _doors = doors;
        _doorCount = doorCount;
        _mapMatrix = mapMatrix;
        _mapObjects = mapObjects;
        SavedGame = savedGame;
    }

    public uint Map { get; }

    public Tile Player { get; }

    /// <summary>The game being played, as the overworld keeps it: the rival's name and the player's gender.</summary>
    public SavedGame SavedGame { get; }

    /// <summary>The map's doors, in the order the game keeps them; null when they can't be read.</summary>
    public IReadOnlyList<Door>? ReadDoors()
    {
        var doors = new List<Door>();
        var bytes = new byte[DoorSize];
        for (var i = 0; i < _doorCount; i++)
        {
            if (!_memory.TryReadBytes(_doors + (DoorSize * (uint)i), bytes))
            {
                return null;
            }

            var tile = new Tile(LittleEndian.UInt16(bytes, DoorXOffset), LittleEndian.UInt16(bytes, DoorZOffset));
            doors.Add(new Door(tile, LittleEndian.UInt16(bytes, DoorDestinationOffset)));
        }

        return doors;
    }

    /// <summary>The map objects, in the order the game keeps them, the free ones too; null when they can't be read.</summary>
    public IReadOnlyList<MapObjectRecord>? ReadMapObjects()
    {
        var manager = new byte[ManagerLength];
        if (!_memory.TryReadBytes(_mapObjects, manager))
        {
            return null;
        }

        var count = LittleEndian.UInt32(manager, ObjectCountOffset);
        var array = LittleEndian.UInt32(manager, ObjectArrayOffset);
        if (count > MostObjects || (count > 0 && !MainRam.Contains(array)))
        {
            return null;
        }

        var objects = new List<MapObjectRecord>();
        var bytes = new byte[ObjectReadLength];
        for (var i = 0; i < count; i++)
        {
            if (!_memory.TryReadBytes(array + (ObjectSize * (uint)i), bytes))
            {
                return null;
            }

            var status = LittleEndian.UInt32(bytes, StatusOffset);
            objects.Add(new MapObjectRecord(
                (status & InUseBit) != 0,
                (status & HiddenBit) != 0,
                (int)LittleEndian.UInt32(bytes, LocalIdOffset),
                LittleEndian.UInt32(bytes, MapHeaderOffset),
                (int)LittleEndian.UInt32(bytes, GraphicsOffset),
                (int)LittleEndian.UInt32(bytes, FacingOffset),
                new Tile((int)LittleEndian.UInt32(bytes, InitialXOffset), (int)LittleEndian.UInt32(bytes, InitialZOffset)),
                new Tile((int)LittleEndian.UInt32(bytes, XOffset), (int)LittleEndian.UInt32(bytes, ZOffset))));
        }

        return objects;
    }

    /// <summary>The land of a cell of the outdoors; null when it can't be read, also when the map matrix is outside main RAM.</summary>
    public int? ReadLand(int cellX, int cellZ)
    {
        var land = new byte[LandSize];
        var address = _mapMatrix + LandOffset + (LandSize * (uint)((cellZ * CellsPerRow) + cellX));
        return MainRam.Contains(_mapMatrix) && _memory.TryReadBytes(address, land) ? LittleEndian.UInt16(land, 0) : null;
    }
}
