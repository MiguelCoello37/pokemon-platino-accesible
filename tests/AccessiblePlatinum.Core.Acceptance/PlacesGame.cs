using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld's map, as far as the tool can tell from its memory: the overworld's
/// structure the system points to, the map and the player's tile, the map's events
/// with its doors among the other kinds, and the saved game with the rival's name and
/// the player's gender. Addresses, offsets and sizes are plain numbers here on
/// purpose, as for the start menu (plan core/st-19, section 1).
/// </summary>
public sealed class PlacesGame
{
    private const uint SaveDataAddress = 0x02200000;

    // MapMatrix: the land of each cell of the outdoors (2 bytes each), by rows of 30 (plan core/st-25, section 1).
    private const uint LandOffset = 0xA92;
    private const int CellsPerRow = 30;

    // Any land but those that tell the hidden paths: the grid is the ROM's elsewhere.
    private const ushort OtherLand = 0x0101;

    // ObjectEvent: the tile it stands on (2 bytes each).
    private const uint ObjectXOffset = 0x18;
    private const uint ObjectZOffset = 0x1A;

    // Rowan's structure is read from the running screen's data too: as long as his, so that read doesn't fail.
    private const uint ScreenLength = 0x48;
    private const ushort FillerWord = FakeMemory.Filler * 0x0101;
    private const uint FillerDoubleWord = FakeMemory.Filler * 0x01010101u;

    // SaveData: the body at 0x14, and the table of its pages; where the body keeps the pages of the
    // player (1) and of the rest (10), the rival's name in the latter, the player's gender in the former.
    private const uint BodyOffset = 0x14;
    private const uint PlayerPageInfoOffset = 0x20034;
    private const uint MiscPageInfoOffset = 0x200C4;
    private const uint PlayerPageLocation = 0x1000;
    private const uint MiscPageLocation = 0x8000;
    private const uint RivalNameOffset = 0x724;
    private const uint GenderOffset = 0x1C;
    private const int RivalNameLength = 8;

    // MapHeaderData: four counts, four pointers, then the events as the game reads them, each kind
    // its count and its entries. Sizes of a bg, object, warp and coord event.
    private const uint EventsOffset = 0x20;
    private const uint BgEventSize = 0x14;
    private const uint ObjectEventSize = 0x20;
    private const uint WarpEventSize = 0x0C;
    private const uint CoordEventSize = 0x10;

    // Other events than doors, so a wrong size can't pass.
    private const int BgEvents = 2;
    private const int ObjectEvents = 3;
    private const int CoordEvents = 1;

    // The warp events: third among the kinds WriteEvents writes (bg, object, warp, coord).
    private const int DoorKind = 2;

    // Entering a door: frames with no overworld before the next map (plan core/st-19, section 1).
    private const int FramesBetweenMaps = 3;

    private const uint MapHeaderDataLength = 0x1000;
    private const uint LocationLength = 0x1000;
    private const uint OtherStructureLength = 0x1000;
    private const uint MapMatrixLength = 0x2000;

    private readonly FakeMemory _memory;
    private readonly uint _mapHeaderDataAddress;
    private readonly uint _locationAddress;
    private readonly uint _otherScreenAddress;
    private readonly uint _otherStructureAddress;
    private readonly uint _mapMatrixAddress;
    private readonly FieldSystem _field;
    private readonly GameFrames _frames;
    private IReadOnlyList<GameDoor> _doors = Array.Empty<GameDoor>();
    private (int X, int Z)? _person;
    private uint _mapMatrix;
    private bool _doorsReadable = true;
    private int _map;
    private bool _inOverworld;

    public PlacesGame(FakeMemory memory, GameFrames frames, FieldSystem field)
    {
        _memory = memory;
        _mapHeaderDataAddress = memory.Allocate(MapHeaderDataLength);
        _locationAddress = memory.Allocate(LocationLength);
        _otherScreenAddress = memory.Allocate(ScreenLength);
        _otherStructureAddress = memory.Allocate(OtherStructureLength);
        _mapMatrixAddress = memory.Allocate(MapMatrixLength);
        _mapMatrix = _mapMatrixAddress;
        _field = field;
        _frames = frames;
        _frames.Writing += Write;
        WriteSave("Barry", isGirl: false);
        WriteGrid();
    }

    public int X { get; private set; }

    public int Z { get; private set; }

    public void SetRivalName(string name) => WriteRivalName(name);

    public void SetPlayerGender(bool isGirl) => _memory.Write(SaveDataAddress + BodyOffset + PlayerPageLocation + GenderOffset, (byte)(isGirl ? 1 : 0));

    /// <summary>The player stands on `map` at (x, z): the overworld runs it, and a frame passes.</summary>
    public void Show(int map, IReadOnlyList<GameDoor> doors, int x, int z)
    {
        _map = map;
        _doors = doors;
        X = x;
        Z = z;
        _memory.Fill(_field.Address, ScreenLength);

        RunningScreen.Show(_memory, _field.Address);
        _inOverworld = true;
        WriteEvents();
        _frames.Frame();
    }

    /// <summary>Another map: some frames with no overworld, then the new one.</summary>
    public void GoTo(int map, IReadOnlyList<GameDoor> doors, int x, int z)
    {
        LeaveTheOverworld();
        Show(map, doors, x, z);
    }

    /// <summary>A step changes the tile at once, in one frame (plan core/st-19, section 1).</summary>
    public void Step(int dx, int dz)
    {
        X += dx;
        Z += dz;
        _frames.Frame();
    }

    /// <summary>A script moves a door of the map, as the game does with some, and a frame passes.</summary>
    public void MoveDoor(int door, int x, int z)
    {
        _doors = _doors.Select((d, i) => i == door ? d with { X = x, Z = z } : d).ToList();
        WriteEvents();
        _frames.Frame();
    }

    /// <summary>
    /// A step into the next map: the tile, the map and its events change in one frame, with no
    /// frame out of the overworld (plan core/st-25, section 1).
    /// </summary>
    public void Cross(int map, IReadOnlyList<GameDoor> doors, int dx, int dz)
    {
        _map = map;
        _doors = doors;
        X += dx;
        Z += dz;
        WriteEvents();
        _frames.Frame();
    }

    /// <summary>A cell of the outdoors gets another land, as the game does when it loads the overworld, and a frame passes.</summary>
    public void SetLand(int cellX, int cellZ, int land)
    {
        _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * (uint)((cellZ * CellsPerRow) + cellX)), (ushort)land);
        _frames.Frame();
    }

    /// <summary>The map matrix's pointer leaves main RAM, or comes back, and a frame passes.</summary>
    public void SetMapMatrixReadable(bool readable)
    {
        _mapMatrix = readable ? _mapMatrixAddress : 0;
        _frames.Frame();
    }

    /// <summary>The last door's last byte can't be read, or can again, and a frame passes.</summary>
    public void SetDoorsReadable(bool readable)
    {
        _doorsReadable = readable;
        WriteEvents();
        _frames.Frame();
    }

    /// <summary>A person of the map stands on a tile, and a frame passes.</summary>
    public void PlacePerson(int x, int z)
    {
        _person = (x, z);
        WriteEvents();
        _frames.Frame();
    }

    public void StandAt(int x, int z)
    {
        X = x;
        Z = z;
        _frames.Frame();
    }

    /// <summary>
    /// A battle or the Bag: a frame with no screen's data, then another screen's
    /// structure, whose would-be map events don't point where their counts put them.
    /// </summary>
    public void GoToAnotherScreen()
    {
        LeaveTheOverworld();
        _memory.Fill(_otherScreenAddress, ScreenLength);

        // A save pointer the overworld would take, so only the events tell this screen apart (D3).
        _memory.WriteUInt32(_otherScreenAddress + 0x0C, SaveDataAddress);
        _memory.WriteUInt32(_otherScreenAddress + 0x14, _otherStructureAddress);
        _memory.WriteUInt32(_otherScreenAddress + 0x1C, _locationAddress);
        for (uint offset = 0; offset < EventsOffset + 0x10; offset++)
        {
            _memory.Write(_otherStructureAddress + offset, 0);
        }

        _memory.WriteUInt32(_otherStructureAddress + 0x08, 1);
        RunningScreen.Show(_memory, _otherScreenAddress);
        _frames.Frame();
        _frames.Frame();
    }

    public void ComeBack()
    {
        RunningScreen.Show(_memory, _field.Address);
        _inOverworld = true;
        _frames.Frame();
    }

    private void LeaveTheOverworld()
    {
        _inOverworld = false;
        RunningScreen.None(_memory);
        for (var frame = 0; frame < FramesBetweenMaps; frame++)
        {
            _frames.Frame();
        }
    }

    // FieldSystem: the saved game, the map's events, the location and the map matrix (pointers) at 0x0C, 0x14,
    // 0x1C and 0x2C; written again each frame, since the start menu's fake fills the same structure. Location: the map
    // (4 bytes) at 0x00, the player's tile (4 bytes each) at 0x08 and 0x0C.
    private void Write()
    {
        if (!_inOverworld)
        {
            return;
        }

        _memory.WriteUInt32(_field.Address + 0x0C, SaveDataAddress);
        _memory.WriteUInt32(_field.Address + 0x14, _mapHeaderDataAddress);
        _memory.WriteUInt32(_field.Address + 0x1C, _locationAddress);
        _memory.WriteUInt32(_field.Address + 0x2C, _mapMatrix);
        _memory.WriteUInt32(_locationAddress + 0x00, (uint)_map);
        _memory.WriteUInt32(_locationAddress + 0x04, 0xFFFFFFFF);
        _memory.WriteUInt32(_locationAddress + 0x08, (uint)X);
        _memory.WriteUInt32(_locationAddress + 0x0C, (uint)Z);
        _memory.WriteUInt32(_locationAddress + 0x10, 0);
    }

    private void WriteEvents()
    {
        var counts = new[] { BgEvents, ObjectEvents, _doors.Count, CoordEvents };
        var sizes = new[] { BgEventSize, ObjectEventSize, WarpEventSize, CoordEventSize };
        var offset = EventsOffset;
        for (var kind = 0; kind < counts.Length; kind++)
        {
            _memory.WriteUInt32(_mapHeaderDataAddress + (4 * (uint)kind), (uint)counts[kind]);
            _memory.WriteUInt32(_mapHeaderDataAddress + offset, (uint)counts[kind]);
            offset += 4;
            _memory.WriteUInt32(_mapHeaderDataAddress + 0x10 + (4 * (uint)kind), counts[kind] == 0 ? 0 : _mapHeaderDataAddress + offset);
            for (var i = 0; i < counts[kind]; i++)
            {
                for (uint b = 0; b < sizes[kind]; b++)
                {
                    _memory.Write(_mapHeaderDataAddress + offset + b, FakeMemory.Filler);
                }

                if (kind == 1 && i == 0 && _person is { } person)
                {
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + ObjectXOffset, (ushort)person.X);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + ObjectZOffset, (ushort)person.Z);
                }

                if (kind == 2)
                {
                    // WarpEvent: x, z, the map it leads to and the door there (2 bytes each).
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + 0, (ushort)_doors[i].X);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + 2, (ushort)_doors[i].Z);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + 4, (ushort)_doors[i].Destination);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + 6, 0);
                }

                if (kind == DoorKind && !_doorsReadable && i == counts[kind] - 1)
                {
                    _memory.Forget(_mapHeaderDataAddress + offset + sizes[kind] - 1);
                }

                offset += sizes[kind];
            }
        }
    }

    // Both hidden paths start hidden: Spring Path's cell (23, 22) with land 176, Seabreak Path's (28, 15) with 115.
    private void WriteGrid()
    {
        for (uint cell = 0; cell < CellsPerRow * CellsPerRow; cell++)
        {
            _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * cell), OtherLand);
        }

        _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * ((22 * CellsPerRow) + 23)), 176);
        _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * ((15 * CellsPerRow) + 28)), 115);
    }

    // The page table: each page its id, size and where the body keeps it (4 bytes each), then a checksum and its block.
    private void WriteSave(string rival, bool isGirl)
    {
        WritePageInfo(PlayerPageInfoOffset, 1, PlayerPageLocation);
        WritePageInfo(MiscPageInfoOffset, 10, MiscPageLocation);
        WriteRivalName(rival);
        SetPlayerGender(isGirl);
    }

    private void WritePageInfo(uint offset, uint page, uint location)
    {
        _memory.WriteUInt32(SaveDataAddress + offset, page);
        _memory.WriteUInt32(SaveDataAddress + offset + 4, 0x1000);
        _memory.WriteUInt32(SaveDataAddress + offset + 8, location);
        _memory.WriteUInt32(SaveDataAddress + offset + 12, FillerDoubleWord);
    }

    // Up to 8 characters, ended by 0xFFFF; the rest of the room isn't zero.
    private void WriteRivalName(string name)
    {
        var address = SaveDataAddress + BodyOffset + MiscPageLocation + RivalNameOffset;
        var characters = TextBoxGame.Page(name).ToList();
        for (var i = 0; i <= RivalNameLength; i++)
        {
            var code = i < characters.Count ? characters[i] : i == characters.Count ? (ushort)0xFFFF : FillerWord;
            _memory.WriteUInt16(address + (2 * (uint)i), code);
        }
    }
}
