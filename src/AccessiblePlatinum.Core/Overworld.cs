namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the overworld keeps the map, the player's tile and the map's doors: the
/// running screen's data, a `FieldSystem`, and the structures it points to
/// (pret/pokeplatinum, commit 79f40c4: include/field/field_system.h,
/// include/location.h, include/map_header_data.h, include/struct_defs/events.h,
/// src/map_header_data.c). The layout is the decompilation's; a trace of the Spanish
/// Platinum found every offset as it says (plan core/st-19, section 1).
/// </summary>
internal static class Overworld
{
    // FieldSystem: the saved game, the map's events, the location, the map matrix and the map objects manager (pointers; the
    // last two, plan core/st-25, section 1, and core/st-35, section 1); the running task and the player's avatar
    // (plan core/st-63, section 1: include/field/field_system.h).
    private const uint SaveDataOffset = 0x0C;
    private const int MapHeaderDataOffset = 0x14 - (int)SaveDataOffset;
    private const int LocationOffset = 0x1C - (int)SaveDataOffset;
    private const int MapMatrixOffset = 0x2C - (int)SaveDataOffset;
    private const int MapObjectManagerOffset = 0x38 - (int)SaveDataOffset;
    private const int TaskOffset = 0x10 - (int)SaveDataOffset;
    private const int AvatarOffset = 0x3C - (int)SaveDataOffset;
    private const int FieldSystemPointersLength = 0x40 - (int)SaveDataOffset;

    // Location: the map and the player's tile (4 bytes each).
    private const int MapOffset = 0x00;
    private const int XOffset = 0x08;
    private const int ZOffset = 0x0C;
    private const int LocationLength = 0x10;

    // MapHeaderData: how many events of each kind, then where each kind starts (4 bytes each); then the
    // events as the game read them, each kind its count (4 bytes) and its entries, in a room of 512 words.
    private const int PointersOffset = 0x10;
    private const uint EventsOffset = 0x20;
    private const uint EventsRoom = 512 * 4;
    private const int HeaderLength = 0x20;
    private const int CountSize = 4;

    // Bg, object, warp and coord events, in the order the game reads them, and the size of each.
    private const int Kinds = 4;
    private const int BgKind = 0;
    private const int WarpKind = 2;
    private static readonly uint[] EventSizes = { 0x14, 0x20, 0x0C, 0x10 };

    /// <summary>
    /// False when the memory can't be read, also a structure the running screen's data
    /// leads to. With it read, `view` is null when the running screen isn't the overworld:
    /// a pointer leaves main RAM, or its map's events don't point where their counts put
    /// them (plan core/st-19, D3).
    /// </summary>
    public static bool TryRead(IMemory memory, AddressTable addresses, out OverworldView? view)
    {
        view = null;
        var pointer = new byte[MainRam.PointerSize];
        if (!memory.TryReadBytes(addresses.ScreenData, pointer))
        {
            return false;
        }

        var fieldSystem = LittleEndian.UInt32(pointer, 0);
        if (!MainRam.Contains(fieldSystem))
        {
            return true;
        }

        var pointers = new byte[FieldSystemPointersLength];
        if (!memory.TryReadBytes(fieldSystem + SaveDataOffset, pointers))
        {
            return false;
        }

        var saveData = LittleEndian.UInt32(pointers, 0);
        var mapHeaderData = LittleEndian.UInt32(pointers, MapHeaderDataOffset);
        var location = LittleEndian.UInt32(pointers, LocationOffset);
        var mapObjects = LittleEndian.UInt32(pointers, MapObjectManagerOffset);
        if (!MainRam.Contains(saveData) || !MainRam.Contains(location) || !MainRam.Contains(mapHeaderData) || !MainRam.Contains(mapObjects))
        {
            return true;
        }

        var place = new byte[LocationLength];
        if (!memory.TryReadBytes(location, place) || !TryReadDoors(memory, mapHeaderData, out var doors, out var bgEvents))
        {
            return false;
        }

        if (doors is { } found)
        {
            view = new OverworldView(
                memory,
                LittleEndian.UInt32(place, MapOffset),
                new Tile((int)LittleEndian.UInt32(place, XOffset), (int)LittleEndian.UInt32(place, ZOffset)),
                found.Address,
                found.Count,
                bgEvents.Address,
                bgEvents.Count,
                LittleEndian.UInt32(pointers, MapMatrixOffset),
                mapObjects,
                new SavedGame(memory, saveData),
                LittleEndian.UInt32(pointers, TaskOffset) != 0,
                LittleEndian.UInt32(pointers, AvatarOffset));
        }

        return true;
    }

    // False when the events can't be read. With them read, `doors` is where the doors are and how many,
    // or null unless every kind of event is where the counts before it put it; `bgEvents` is the same for the first kind.
    private static bool TryReadDoors(IMemory memory, uint mapHeaderData, out (uint Address, int Count)? doors, out (uint Address, int Count) bgEvents)
    {
        doors = null;
        bgEvents = default;
        var header = new byte[HeaderLength];
        if (!memory.TryReadBytes(mapHeaderData, header))
        {
            return false;
        }

        var offset = EventsOffset;
        (uint Address, int Count)? warps = null;
        var count = new byte[CountSize];
        for (var kind = 0; kind < Kinds; kind++)
        {
            var events = LittleEndian.UInt32(header, CountSize * kind);
            var start = LittleEndian.UInt32(header, PointersOffset + (CountSize * kind));
            if (!memory.TryReadBytes(mapHeaderData + offset, count))
            {
                return false;
            }

            offset += CountSize;
            if (LittleEndian.UInt32(count, 0) != events
                || start != (events == 0 ? 0 : mapHeaderData + offset)
                || events > EventsRoom / EventSizes[kind])
            {
                return true;
            }

            if (kind == BgKind)
            {
                bgEvents = (start, (int)events);
            }

            if (kind == WarpKind)
            {
                warps = (start, (int)events);
            }

            offset += events * EventSizes[kind];
            if (offset > EventsOffset + EventsRoom)
            {
                return true;
            }
        }

        doors = warps;
        return true;
    }
}

