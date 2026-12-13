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

    // MapMatrix: its width and height in cells (1 byte each), and the land of each cell (2 bytes each), by rows
    // as wide as it (plan core/st-25 and core/st-43, section 1: pret/pokeplatinum, commit 79f40c4, include/map_matrix.h).
    private const int MatrixSizeLength = 2;
    private const int WidthOffset = 0x00;
    private const int HeightOffset = 0x01;
    private const uint LandOffset = 0xA92;
    private const uint LandSize = 2;

    // PlayerAvatar: its state, 0 on foot, 1 on the bike, 2 surfing (include/player_avatar.h and
    // include/constants/player_avatar.h).
    private const uint AvatarStateOffset = 0x1C;
    private const int AvatarStateSize = 4;
    private const uint OnFootState = 0;

    private readonly IMemory _memory;
    private readonly uint _doors;
    private readonly int _doorCount;
    private readonly uint _mapMatrix;
    private readonly uint _mapObjects;
    private readonly uint _avatar;

    public OverworldView(IMemory memory, uint map, Tile player, uint doors, int doorCount, uint mapMatrix, uint mapObjects, SavedGame savedGame, bool busy, uint avatar)
    {
        Busy = busy;
        _avatar = avatar;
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

    /// <summary>Whether the overworld runs a task, which takes the character from the player: a conversation, a menu, a door, an event.</summary>
    public bool Busy { get; }

    /// <summary>Whether the player walks, rather than ride or surf; null when it can't be read.</summary>
    public bool? ReadOnFoot()
    {
        var state = new byte[AvatarStateSize];
        return MainRam.Contains(_avatar) && _memory.TryReadBytes(_avatar + AvatarStateOffset, state)
            ? LittleEndian.UInt32(state, 0) == OnFootState
            : null;
    }

    /// <summary>The game being played, as the overworld keeps it: the rival's name and the player's gender.</summary>
    public SavedGame SavedGame { get; }

    /// <summary>The map's doors, where their buildings' doors are, in the order the game keeps them; null when they can't be read.</summary>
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
            doors.Add(LockedDoors.Seen(Map, new Door(tile, LittleEndian.UInt16(bytes, DoorDestinationOffset))));
        }

        return doors;
    }

    /// <summary>The map objects, in the order the game keeps them, the free ones too; null when they can't be read.</summary>
    public IReadOnlyList<MapObjectRecord>? ReadMapObjects() => MapObjects.Read(_memory, _mapObjects);

    /// <summary>The map matrix's size in cells; null when it can't be read, also when it is outside main RAM.</summary>
    public (int Width, int Height)? ReadMatrixSize()
    {
        var size = new byte[MatrixSizeLength];
        return MainRam.Contains(_mapMatrix) && _memory.TryReadBytes(_mapMatrix, size) ? (size[WidthOffset], size[HeightOffset]) : null;
    }

    /// <summary>The land of a cell of the map matrix; null when it can't be read, also when the map matrix is outside main RAM.</summary>
    public int? ReadLand(int cellX, int cellZ)
    {
        if (ReadMatrixSize() is not { } size)
        {
            return null;
        }

        var land = new byte[LandSize];
        var address = _mapMatrix + LandOffset + (LandSize * (uint)((cellZ * size.Width) + cellX));
        return _memory.TryReadBytes(address, land) ? LittleEndian.UInt16(land, 0) : null;
    }
}
