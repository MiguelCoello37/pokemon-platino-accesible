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
    // FieldSystem: the saved game, the map's events and the location (pointers).
    private const uint SaveDataOffset = 0x0C;
    private const int MapHeaderDataOffset = 0x14 - (int)SaveDataOffset;
    private const int LocationOffset = 0x1C - (int)SaveDataOffset;
    private const int FieldSystemPointersLength = 0x20 - (int)SaveDataOffset;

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
    private const int WarpKind = 2;
    private static readonly uint[] EventSizes = { 0x14, 0x20, 0x0C, 0x10 };

    /// <summary>
    /// False when the memory can't be read. With it read, `view` is null when the
    /// running screen isn't the overworld: its map's events don't point where their counts
    /// put them (plan core/st-19, D3).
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
        var pointers = new byte[FieldSystemPointersLength];
        if (!MainRam.Contains(fieldSystem) || !memory.TryReadBytes(fieldSystem + SaveDataOffset, pointers))
        {
            return true;
        }

        var saveData = LittleEndian.UInt32(pointers, 0);
        var mapHeaderData = LittleEndian.UInt32(pointers, MapHeaderDataOffset);
        var location = LittleEndian.UInt32(pointers, LocationOffset);
        var place = new byte[LocationLength];
        if (!MainRam.Contains(saveData) || !MainRam.Contains(location) || !memory.TryReadBytes(location, place)
            || Doors(memory, mapHeaderData) is not { } doors)
        {
            return true;
        }

        view = new OverworldView(
            memory,
            LittleEndian.UInt32(place, MapOffset),
            (int)LittleEndian.UInt32(place, XOffset),
            (int)LittleEndian.UInt32(place, ZOffset),
            doors.Address,
            doors.Count,
            saveData);
        return true;
    }

    // Where the doors are and how many: null unless every kind of event is where the counts before it put it.
    private static (uint Address, int Count)? Doors(IMemory memory, uint mapHeaderData)
    {
        var header = new byte[HeaderLength];
        if (!MainRam.Contains(mapHeaderData) || !memory.TryReadBytes(mapHeaderData, header))
        {
            return null;
        }

        var offset = EventsOffset;
        (uint Address, int Count)? doors = null;
        var count = new byte[CountSize];
        for (var kind = 0; kind < Kinds; kind++)
        {
            var events = LittleEndian.UInt32(header, CountSize * kind);
            var start = LittleEndian.UInt32(header, PointersOffset + (CountSize * kind));
            if (!memory.TryReadBytes(mapHeaderData + offset, count) || LittleEndian.UInt32(count, 0) != events)
            {
                return null;
            }

            offset += CountSize;
            if (start != (events == 0 ? 0 : mapHeaderData + offset) || events > EventsRoom / EventSizes[kind])
            {
                return null;
            }

            if (kind == WarpKind)
            {
                doors = (start, (int)events);
            }

            offset += events * EventSizes[kind];
            if (offset > EventsOffset + EventsRoom)
            {
                return null;
            }
        }

        return doors;
    }
}

