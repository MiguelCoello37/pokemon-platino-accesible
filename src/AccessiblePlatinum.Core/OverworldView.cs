using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The overworld as one frame showed it: the map, the player's tile, and where to read the rest.</summary>
internal sealed class OverworldView
{
    // WarpEvent: x, z and the map it leads to (2 bytes each).
    private const uint DoorSize = 0x0C;
    private const int DoorXOffset = 0x00;
    private const int DoorZOffset = 0x02;
    private const int DoorDestinationOffset = 0x04;

    // SaveData: its body, and the table of where the body keeps each page: the id, the size and the
    // place (4 bytes each), 16 bytes each (pret/pokeplatinum: include/savedata.h, src/savedata.c).
    private const uint BodyOffset = 0x14;
    private const uint PageTableOffset = 0x20024;
    private const uint PageInfoSize = 0x10;
    private const int PageLocationOffset = 0x08;

    // The pages of the player (PlayerSave) and of the rest (MiscSaveBlock), by their number
    // (include/savedata.h, include/savedata_misc.h); in them, the player's gender (1 byte, 1 a girl)
    // and the rival's name, of up to 8 characters ended by 0xFFFF.
    private const uint PlayerPage = 1;
    private const uint MiscPage = 10;
    private const uint GenderOffset = 0x1C;
    private const byte Girl = 1;
    private const uint RivalNameOffset = 0x724;
    private const int RivalNameLength = 8;
    private const ushort EndOfName = 0xFFFF;

    private readonly IMemory _memory;
    private readonly uint _doors;
    private readonly int _doorCount;
    private readonly uint _saveData;

    public OverworldView(IMemory memory, uint map, int x, int z, uint doors, int doorCount, uint saveData)
    {
        _memory = memory;
        Map = map;
        X = x;
        Z = z;
        _doors = doors;
        _doorCount = doorCount;
        _saveData = saveData;
    }

    public uint Map { get; }

    public int X { get; }

    public int Z { get; }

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

            doors.Add(new Door(LittleEndian.UInt16(bytes, DoorXOffset), LittleEndian.UInt16(bytes, DoorZOffset), LittleEndian.UInt16(bytes, DoorDestinationOffset)));
        }

        return doors;
    }

    /// <summary>The name the player gave their rival, in the game's characters; null when it can't be read.</summary>
    public ushort[]? ReadRivalName()
    {
        var bytes = new byte[RivalNameLength * 2];
        if (Page(MiscPage) is not { } page || !_memory.TryReadBytes(page + RivalNameOffset, bytes))
        {
            return null;
        }

        var name = new List<ushort>();
        for (var i = 0; i < RivalNameLength && LittleEndian.UInt16(bytes, 2 * i) != EndOfName; i++)
        {
            name.Add(LittleEndian.UInt16(bytes, 2 * i));
        }

        return name.ToArray();
    }

    /// <summary>Whether the player is a girl; null when it can't be read.</summary>
    public bool? ReadPlayerIsGirl() =>
        Page(PlayerPage) is { } page && _memory.TryReadByte(page + GenderOffset, out var gender) ? gender == Girl : null;

    // Where the body keeps a page, checked by the id the table gives it.
    private uint? Page(uint page)
    {
        var info = new byte[PageInfoSize];
        if (!_memory.TryReadBytes(_saveData + PageTableOffset + (PageInfoSize * page), info) || LittleEndian.UInt32(info, 0) != page)
        {
            return null;
        }

        return _saveData + BodyOffset + LittleEndian.UInt32(info, PageLocationOffset);
    }
}
