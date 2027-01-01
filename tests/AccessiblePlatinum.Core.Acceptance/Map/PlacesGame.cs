using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld's map, as far as the tool can tell from its memory: the overworld's
/// structure the system points to, the map and the player's tile, the map's events
/// with its doors among the other kinds; the saved game it points to is `SaveData`'s. Addresses, offsets and sizes are plain numbers here on
/// purpose, as for the start menu (plan core/st-19, section 1).
/// </summary>
public sealed class PlacesGame
{
    // MapMatrix: its width and height in cells (1 byte each), and the land of each cell (2 bytes each), by rows of
    // that width, 30 outdoors (plan core/st-25 and core/st-43, section 1).
    private const uint WidthOffset = 0x00;
    private const uint HeightOffset = 0x01;
    private const uint LandOffset = 0xA92;
    private const int CellsPerRow = 30;

    // The map header of each cell (2 bytes each, from offset 6), written as the map's number where the cell has land
    // (plan core/st-40, section 2).
    private const uint CellMapsOffset = 6;
    private const ushort NoLand = 0xFFFF;

    // BgEvent: script, type, x, z, y, the way the player must face, padding (include/struct_defs/events.h).
    private const uint BgScriptOffset = 0x00;
    private const uint BgTypeOffset = 0x02;
    private const uint BgXOffset = 0x04;
    private const uint BgZOffset = 0x08;
    private const uint BgYOffset = 0x0C;
    private const uint BgDirOffset = 0x10;
    private const uint BgPaddingOffset = 0x12;

    // The map the game shows for a frame when a scene is made up on the one it already runs: it never shows a map
    // twice in a row without having left it, and what a map holds is read once per map.
    private const int ElsewhereMap = 0x7FFE;

    // Any land but those that tell the hidden paths: the grid is the ROM's elsewhere.
    private const ushort OtherLand = 0x0101;

    // ObjectEvent: the tile it stands on (2 bytes each).
    private const uint ObjectXOffset = 0x18;
    private const uint ObjectZOffset = 0x1A;

    // Rowan's structure is read from the running screen's data too: as long as his, so that read doesn't fail.
    private const uint ScreenLength = 0x48;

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

    // MapObjectManager: the room for objects at 0x04 and the array at 0x124; a MapObject is 0x128 bytes. Its fields (docs/implementation/map-objects.md).
    private const uint ManagerLength = 0x130;
    private const uint ObjectDataOffset = 0x38;
    private const uint ObjectHeightOffset = 0x74;
    private const int HeightFraction = 4096;
    private const int HeightOutOfReach = 32;
    private const int ObjectRoom = 64;
    private const uint ObjectLength = 0x128;
    private const uint PlayerLocalId = 255;
    private const uint StatusInUse = 0x1;
    private const uint StatusHidden = 0x200;
    private const uint StatusOnBridge = 0x10000000;
    private const uint StatusNotSolid = 0x40000;

    private const uint MapHeaderDataLength = 0x1000;
    private const uint LocationLength = 0x1000;
    private const uint OtherStructureLength = 0x1000;
    private const uint MapMatrixLength = 0x2000;

    // FieldSystem: the running task at 0x10 and the player's avatar at 0x3C, whose state is at 0x1C: 0 on foot, 1 on the
    // bike (plan core/st-63, section 1). Any value but 0 is a task.
    private const uint TaskOffset = 0x10;
    private const uint AvatarOffset = 0x3C;
    private const uint AvatarStateOffset = 0x1C;
    // Also of PlayerAvatar: the movement flags, whose bit 3 is Cycling Road's, the speed, and the pointer to PlayerData,
    // whose first 2 bytes are the bike's gear (docs/implementation/riding-the-bike.md).
    private const uint MovementFlagsOffset = 0x00;
    private const uint CyclingRoadFlag = 0x8;
    private const uint ForcedMovementFlag = 0x1;
    private const uint MoveStateOffset = 0x14;
    private const uint PlayerMoveStateOffset = 0x18;
    private const uint SpeedOffset = 0x24;
    private const uint PlayerDataOffset = 0x38;
    private const uint PlayerDataLength = 0x100;
    // As long as the other structures: a battle's reader takes the word at 0x3C for a battler and reads its box there.
    private const uint AvatarLength = 0x1000;
    private const uint SomeTask = 0x02001000;

    private bool _onBridge;
    private readonly FakeMemory _memory;
    private readonly uint _mapHeaderDataAddress;
    private readonly uint _locationAddress;
    private readonly uint _otherScreenAddress;
    private readonly uint _otherStructureAddress;
    private readonly uint _mapMatrixAddress;
    private readonly uint _managerAddress;
    private readonly uint _objectsAddress;
    private readonly uint _avatarAddress;
    private readonly uint _playerDataAddress;
    private (int X, int Z)? _playerObject;
    private bool _busy;
    private int _avatarState;
    private readonly List<FakeObject> _objects = new();
    private readonly FieldSystem _field;
    private readonly SaveData _save;
    private readonly GameFrames _frames;
    private IReadOnlyList<GameDoor> _doors = Array.Empty<GameDoor>();
    private (int X, int Z)? _person;
    private uint _mapMatrix;
    private bool _doorsReadable = true;
    private bool _objectsReadable = true;
    private int _map;
    private bool _inOverworld;
    private IReadOnlyList<GameBgEvent>? _bgEvents;

    public PlacesGame(FakeMemory memory, GameFrames frames, FieldSystem field, SaveData save)
    {
        _memory = memory;
        _mapHeaderDataAddress = memory.Allocate(MapHeaderDataLength);
        _locationAddress = memory.Allocate(LocationLength);
        _otherScreenAddress = memory.Allocate(ScreenLength);
        _otherStructureAddress = memory.Allocate(OtherStructureLength);
        _mapMatrixAddress = memory.Allocate(MapMatrixLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _objectsAddress = memory.Allocate(ObjectLength * ObjectRoom);
        _avatarAddress = memory.Allocate(AvatarLength);
        _playerDataAddress = memory.Allocate(PlayerDataLength);
        _mapMatrix = _mapMatrixAddress;
        _field = field;
        _save = save;
        _frames = frames;
        _frames.Writing += Write;
        WriteGrid();
    }

    public bool InOverworld => _inOverworld;

    /// <summary>Where the location starts, and each object the map has room for.</summary>
    public IReadOnlyList<uint> OverworldAddresses =>
        Enumerable.Range(0, ObjectRoom).Select(slot => _objectsAddress + (ObjectLength * (uint)slot)).Prepend(_locationAddress).ToList();

    public int X { get; private set; }

    public int Z { get; private set; }

    public int Map => _map;

    /// <summary>The name of the Leader of the gym on screen.</summary>
    public string Leader { get; set; } = "";

    /// <summary>The tile of the player's map object: the location's, unless a step is taking it ahead.</summary>
    public (int X, int Z) PlayerObject
    {
        get => _playerObject ?? (X, Z);
        set => _playerObject = value;
    }

    /// <summary>The height of the player's object, in the ground's units of 16 a tile.</summary>
    public int PlayerHeight { get; set; }

    /// <summary>The way the player's object looks: 0 up, 1 down, 2 left, 3 right.</summary>
    public int PlayerFacing { get; set; } = 1;

    /// <summary>The player's object looks another way, and a frame passes.</summary>
    public void TurnPlayer(int facing)
    {
        PlayerFacing = facing;
        _frames.Frame();
    }

    /// <summary>0 on foot, 1 on the bike.</summary>
    public int AvatarState
    {
        get => _avatarState;
        set
        {
            _avatarState = value;
            _memory.WriteUInt32(_avatarAddress + AvatarStateOffset, (uint)value);
        }
    }

    /// <summary>The bike's speed, 0 to 3.</summary>
    public int BikeSpeed { get; set; }

    /// <summary>Whether the game moves the character by itself, as over ice (docs/implementation/snowpoint-gym.md).</summary>
    public bool ForcedMovement { get; set; }

    /// <summary>What the avatar does: 0 nothing, 1 moving, 2 turning.</summary>
    public int MoveState { get; set; }

    /// <summary>How far the avatar's move is: 0 at rest, 1 starting, 2 under way, 3 ending.</summary>
    public int PlayerMoveState { get; set; }

    /// <summary>Whether the bike is in the fast gear.</summary>
    public bool FastGear { get; set; }

    /// <summary>Whether the player is up on Cycling Road's bridge, where the game takes the bike down.</summary>
    public bool OnCyclingRoad { get; set; }

    /// <summary>Whether the bike's gear can be read.</summary>
    public bool GearReadable { get; set; } = true;

    /// <summary>The map objects can't be read any more, until the screen is written again.</summary>
    public void ForgetTheObjects() => _memory.Forget(LastObjectByte);

    /// <summary>How the player moves can't be read any more, until the screen is written again.</summary>
    public void ForgetTheAvatarState() => _memory.Forget(_avatarAddress + AvatarStateOffset);

    /// <summary>What the avatar does can't be read any more, until the screen is written again.</summary>
    public void ForgetTheMotion() => _memory.Forget(_avatarAddress + PlayerMoveStateOffset);

    /// <summary>Whether the overworld runs a task: a conversation, the start menu, a door.</summary>
    public bool Busy
    {
        get => _busy;
        set
        {
            _busy = value;
            _memory.WriteUInt32(_field.Address + TaskOffset, value ? SomeTask : 0);
        }
    }

    /// <summary>Whether someone stands on a tile, in the player's way: not from another floor, two tiles of height away or more.</summary>
    public bool Occupied(int x, int z) => _objects.Any(each => each.InUse && each.Shown && each.Solid && each.X == x && each.Z == z
        && (each.Height is not { } height || Math.Abs(height - PlayerHeight) < HeightOutOfReach));

    public bool InUse(int id) => _objects[id - 1].InUse;

    /// <summary>Where an object stands now.</summary>
    public (int X, int Z) ObjectTile(int id) => (_objects[id - 1].X, _objects[id - 1].Z);

    /// <summary>The location catches up with the player's object; no frame passes.</summary>
    public void MoveLocation(int x, int z)
    {
        X = x;
        Z = z;
    }

    /// <summary>A step into the next map over a connection, the location and the map changing together.</summary>
    public void CrossTo(int map, int x, int z)
    {
        _objects.Clear();
        _map = map;
        _doors = Array.Empty<GameDoor>();
        X = x;
        Z = z;
        WriteEvents();
    }

    /// <summary>The player stands on `map` at (x, z): the overworld runs it, and a frame passes.</summary>
    public void Show(int map, IReadOnlyList<GameDoor> doors, int x, int z)
    {
        if (_inOverworld && _map == map)
        {
            _map = ElsewhereMap;
            _frames.Frame();
        }

        _map = map;
        _bgEvents = null;
        _doors = doors;
        X = x;
        Z = z;
        _objects.Clear();
        _memory.Fill(_field.Address, ScreenLength);
        Busy = false;
        _playerObject = null;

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
        _objects.Clear();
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

    /// <summary>A cell of the matrix belongs to another map, as an outdoor matrix holds several, and a frame passes.</summary>
    public void SetCellMap(int cellX, int cellZ, int map)
    {
        _memory.WriteUInt16(_mapMatrixAddress + CellMapsOffset + (2 * (uint)((cellZ * CellsPerRow) + cellX)), (ushort)map);
        _frames.Frame();
    }

    /// <summary>The map has these bg events, in this order, and a frame passes.</summary>
    public void SetBgEvents(IReadOnlyList<GameBgEvent> events)
    {
        _bgEvents = events;
        WriteEvents();
        _frames.Frame();
    }

    /// <summary>The matrix becomes one of this size holding these lands, by rows, and a frame passes.</summary>
    public void SetMatrix(int width, int height, IReadOnlyList<int> lands)
    {
        _memory.Write(_mapMatrixAddress + WidthOffset, (byte)width);
        _memory.Write(_mapMatrixAddress + HeightOffset, (byte)height);
        for (var cell = 0; cell < lands.Count; cell++)
        {
            _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * (uint)cell), (ushort)lands[cell]);
            _memory.WriteUInt16(_mapMatrixAddress + CellMapsOffset + (2 * (uint)cell), lands[cell] == NoLand ? NoLand : (ushort)_map);
        }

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

    /// <summary>The player is up on a bridge, as the player's own object keeps it.</summary>
    public void PutOnBridge()
    {
        _onBridge = true;
        WriteObjects();
    }

    public void StandAt(int x, int z)
    {
        _playerObject = null;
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
        _memory.WriteUInt32(_otherScreenAddress + 0x0C, _save.Address);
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

        _memory.WriteUInt32(_field.Address + 0x0C, _save.Address);
        _memory.WriteUInt32(_field.Address + 0x14, _mapHeaderDataAddress);
        _memory.WriteUInt32(_field.Address + 0x1C, _locationAddress);
        _memory.WriteUInt32(_field.Address + 0x2C, _mapMatrix);
        _memory.WriteUInt32(_field.Address + 0x38, _managerAddress);
        _memory.WriteUInt32(_field.Address + AvatarOffset, _avatarAddress);
        _memory.WriteUInt32(_avatarAddress + AvatarStateOffset, (uint)AvatarState);
        _memory.WriteUInt32(_avatarAddress + MovementFlagsOffset, (OnCyclingRoad ? CyclingRoadFlag : 0) | (ForcedMovement ? ForcedMovementFlag : 0));
        _memory.WriteUInt32(_avatarAddress + MoveStateOffset, (uint)MoveState);
        _memory.WriteUInt32(_avatarAddress + PlayerMoveStateOffset, (uint)PlayerMoveState);
        _memory.WriteUInt32(_avatarAddress + SpeedOffset, (uint)BikeSpeed);
        _memory.WriteUInt32(_avatarAddress + PlayerDataOffset, GearReadable ? _playerDataAddress : 0);
        _memory.WriteUInt16(_playerDataAddress, (ushort)(FastGear ? 1 : 0));
        WriteObjects();
        _memory.WriteUInt32(_locationAddress + 0x00, (uint)_map);
        _memory.WriteUInt32(_locationAddress + 0x04, 0xFFFFFFFF);
        _memory.WriteUInt32(_locationAddress + 0x08, (uint)X);
        _memory.WriteUInt32(_locationAddress + 0x0C, (uint)Z);
        _memory.WriteUInt32(_locationAddress + 0x10, 0);
    }

    /// <summary>
    /// A person or a thing of the map appears at a tile, looking the way (0 up, 1 down, 2 left, 3 right), and a frame passes;
    /// the handle the other calls take, its place among the map's objects. `data` is the word the map keeps with it, and `height` where it stands, on a map with floors.
    /// </summary>
    public int AddObject(int looks, int x, int z, int facing, bool shown = true, int? localId = null, int data = 0, int script = ObjectScript, int? height = null, bool solid = true)
    {
        _objects.Add(new FakeObject(localId ?? _objects.Count + 1, looks, x, z, facing, shown, data, script, height) { Solid = solid });
        _frames.Frame();
        return _objects.Count;
    }

    /// <summary>An object is on another tile from the next frame on, where it began unchanged.</summary>
    public void MoveObjectTo(int id, int x, int z) => (_objects[id - 1].X, _objects[id - 1].Z) = (x, z);

    /// <summary>The game stops using an object from the next frame on.</summary>
    public void FreeObject(int id) => _objects[id - 1].InUse = false;

    /// <summary>The overworld runs the task at this address.</summary>
    public void RunTask(uint address)
    {
        Busy = true;
        _memory.WriteUInt32(_field.Address + TaskOffset, address);
    }

    /// <summary>An object walks, and a frame passes.</summary>
    public void WalkObject(int id, int dx, int dz)
    {
        var each = _objects[id - 1];
        each.X += dx;
        each.Z += dz;
        _frames.Frame();
    }

    /// <summary>An object turns to look a way, and a frame passes.</summary>
    public void TurnObject(int id, int facing)
    {
        _objects[id - 1].Facing = facing;
        _frames.Frame();
    }

    /// <summary>The game uses an object again, where it left it, and a frame passes.</summary>
    public void ReturnObject(int id)
    {
        _objects[id - 1].InUse = true;
        _frames.Frame();
    }

    /// <summary>The player walks up to an object and picks it up: a frame passes, the game stops using it, and another passes.</summary>
    public void PickUpObject(int id)
    {
        _frames.Frame();
        RemoveObject(id);
    }

    /// <summary>The last object's last byte can't be read, or can again, and a frame passes.</summary>
    public void SetObjectsReadable(bool readable)
    {
        _objectsReadable = readable;
        _frames.Frame();
    }

    /// <summary>The game stops using an object (its slot is free), and a frame passes.</summary>
    public void RemoveObject(int id)
    {
        _objects[id - 1].InUse = false;
        _frames.Frame();
    }

    private uint LastObjectByte => _objectsAddress + (ObjectLength * (ObjectRoom - 1)) + 0x6F;

    // The manager: the room for objects and the array; the player first, then the objects, then free slots (status 0).
    private void WriteObjects()
    {
        _memory.WriteUInt32(_managerAddress + 0x04, ObjectRoom);
        _memory.WriteUInt32(_managerAddress + 0x124, _objectsAddress);
        var (playerX, playerZ) = PlayerObject;
        WriteObject(0, StatusInUse | (_onBridge ? StatusOnBridge : 0), PlayerLocalId, 1, 0, PlayerFacing, X, Z, playerX, playerZ, 0);
        // pos.y of the map object, 12 bits of fraction (docs/implementation/pastoria-gym.md).
        _memory.WriteUInt32(_objectsAddress + ObjectHeightOffset, (uint)(PlayerHeight * HeightFraction));
        for (var slot = 1; slot < ObjectRoom; slot++)
        {
            if (slot - 1 < _objects.Count)
            {
                var each = _objects[slot - 1];
                var status = (each.InUse ? StatusInUse : 0) | (each.Shown ? 0 : StatusHidden) | (each.Solid ? 0 : StatusNotSolid);
                WriteObject(slot, status, (uint)each.LocalId, (uint)_map, each.Looks, each.Facing, each.InitialX, each.InitialZ, each.X, each.Z, each.Data, each.Script);
                if (each.Height is { } height)
                {
                    _memory.WriteUInt32(_objectsAddress + (ObjectLength * (uint)slot) + ObjectHeightOffset, (uint)(height * HeightFraction));
                }
            }
            else
            {
                _memory.WriteUInt32(_objectsAddress + (ObjectLength * (uint)slot), 0);
            }
        }

        if (_objectsReadable)
        {
            _memory.Write(LastObjectByte, FakeMemory.Filler);
        }
        else
        {
            _memory.Forget(LastObjectByte);
        }
    }

    private void WriteObject(int slot, uint status, uint localId, uint map, int looks, int facing, int initialX, int initialZ, int x, int z, int data, int script = ObjectScript)
    {
        var address = _objectsAddress + (ObjectLength * (uint)slot);
        _memory.WriteUInt32(address + 0x00, status);
        _memory.WriteUInt32(address + 0x08, localId);
        _memory.WriteUInt32(address + 0x0C, map);
        _memory.WriteUInt32(address + 0x10, (uint)looks);
        _memory.WriteUInt32(address + 0x20, (uint)script);
        _memory.WriteUInt32(address + 0x28, (uint)facing);
        _memory.WriteUInt32(address + ObjectDataOffset, (uint)data);
        _memory.WriteUInt32(address + 0x4C, (uint)initialX);
        _memory.WriteUInt32(address + 0x54, (uint)initialZ);
        _memory.WriteUInt32(address + 0x64, (uint)x);
        _memory.WriteUInt32(address + 0x6C, (uint)z);
    }

    // The script behind A of every object: any but 0, which means none, and 0xFFFF, a neighbour map's copy.
    private const int ObjectScript = 1;

    private sealed class FakeObject
    {
        public FakeObject(int localId, int looks, int x, int z, int facing, bool shown, int data, int script, int? height)
        {
            Height = height;
            Data = data;
            Script = script;
            LocalId = localId;
            Looks = looks;
            InitialX = X = x;
            InitialZ = Z = z;
            Facing = facing;
            Shown = shown;
        }

        public int? Height { get; }

        public int LocalId { get; }

        public int Looks { get; }

        public int Data { get; }

        public int Script { get; }

        public int InitialX { get; }

        public int InitialZ { get; }

        public int X { get; set; }

        public int Z { get; set; }

        public int Facing { get; set; }

        public bool Shown { get; }

        public bool Solid { get; init; } = true;

        public bool InUse { get; set; } = true;
    }

    private void WriteEvents()
    {
        var counts = new[] { _bgEvents?.Count ?? BgEvents, ObjectEvents, _doors.Count, CoordEvents };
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

                if (kind == 0 && _bgEvents is not null)
                {
                    var bg = _bgEvents[i];
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + BgScriptOffset, 0);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + BgTypeOffset, (ushort)bg.Type);
                    _memory.WriteUInt32(_mapHeaderDataAddress + offset + BgXOffset, (uint)bg.X);
                    _memory.WriteUInt32(_mapHeaderDataAddress + offset + BgZOffset, (uint)bg.Z);
                    _memory.WriteUInt32(_mapHeaderDataAddress + offset + BgYOffset, 0);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + BgDirOffset, (ushort)bg.Dir);
                    _memory.WriteUInt16(_mapHeaderDataAddress + offset + BgPaddingOffset, 0);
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
        _memory.Write(_mapMatrixAddress + WidthOffset, CellsPerRow);
        _memory.Write(_mapMatrixAddress + HeightOffset, CellsPerRow);
        for (uint cell = 0; cell < CellsPerRow * CellsPerRow; cell++)
        {
            _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * cell), OtherLand);
        }

        _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * ((22 * CellsPerRow) + 23)), 176);
        _memory.WriteUInt16(_mapMatrixAddress + LandOffset + (2 * ((15 * CellsPerRow) + 28)), 115);
    }
}
