using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The Canalave Gym as the game keeps it: its walls and the table of its lifts, where each lift is in the saved game, and
/// what stepping on one does, with the frames of the trace (docs/implementation/canalave-gym.md). Which steps a floor
/// allows is said here by a rule of the suite's own, so a wrong one in the core doesn't hide.
/// </summary>
public sealed class CanalaveGymGame : IWalkingGym
{
    public const int Map = 35;
    public const int FloorHeight = 160;

    // The Spanish Platinum's, plain numbers on purpose, as every address of the suite.
    private const uint WallsAddress = 0x0224D255;
    private const uint LiftsAddress = 0x0224CD88;
    private const uint LiftLength = 16;
    private const int HeightInTiles = 10;
    private const int FeaturesId = 3;
    private const uint BitsOnComingIn = 0x00AD0DC0;

    // Counted from the frame the character takes the lift's tile; the location is 2 frames behind.
    private const int StepEnds = 16;
    private const int TaskStarts = 18;
    private const int FramesUpOneFloor = 44;
    private const int FramesUpThreeFloors = 124;
    private const int FramesPerTile = 4;
    private const int FramesAfterSliding = 5;

    private const int LongWalk = 8000;

    private static readonly (int X, int Z) Exit = (16, 27);

    // The lifts the scenarios ride, by number: each end's tile and floor. The others go from wall to wall.
    private static readonly Dictionary<int, (LiftStop A, LiftStop B)> Ridden = new()
    {
        [0] = (new(16, 9, 0), new(16, 9, 3)),
        [1] = (new(11, 13, 0), new(11, 13, 1)),
        [4] = (new(24, 13, 0), new(24, 13, 1)),
        [5] = (new(21, 22, 0), new(21, 22, 1)),
        [6] = (new(25, 9, 0), new(25, 9, 1)),
        [8] = (new(29, 22, 0), new(29, 22, 1)),
        [9] = (new(5, 26, 1), new(5, 26, 2)),
        [10] = (new(11, 22, 1), new(18, 22, 1)),
        [11] = (new(29, 9, 1), new(29, 9, 2)),
        [12] = (new(10, 4, 2), new(14, 4, 2)),
        [13] = (new(19, 4, 2), new(22, 4, 2)),
        [16] = (new(2, 19, 2), new(2, 22, 2)),
        [17] = (new(26, 16, 2), new(26, 22, 2)),
        [18] = (new(29, 16, 2), new(29, 22, 2)),
    };

    private static readonly (LiftStop A, LiftStop B)[] Lifts = Enumerable.Range(0, 24)
        .Select(lift => Ridden.TryGetValue(lift, out var ends) ? ends : (new LiftStop(lift, 31, 0), new LiftStop(lift, 31, 1)))
        .ToArray();

    private readonly FakeMemory _memory;
    private readonly PlacesGame _places;
    private readonly SaveData _save;
    private readonly DrawnMap _drawn;
    private readonly WalkingGame _walking;
    private (int X, int Z) _stoodOn;
    private uint _bits;
    private int _lift = -1;
    private int _frame;
    private LiftStop _from;
    private LiftStop _to;

    public CanalaveGymGame(FakeMemory memory, PlacesGame places, SaveData save, DrawnMap drawn, WalkingGame walking)
    {
        _memory = memory;
        _places = places;
        _save = save;
        _drawn = drawn;
        _walking = walking;
    }

    /// <summary>A lift is about to move or moving, with the character on it.</summary>
    public bool Riding => _lift >= 0;

    /// <summary>The ride under way has begun: the game has taken the character.</summary>
    public bool Moving => Riding && _frame >= TaskStarts;

    /// <summary>The floor the character is on, from 1 as the scenarios count them.</summary>
    public int Floor => (_places.PlayerHeight / FloorHeight) + 1;

    /// <summary>What the game does on the frame a ride ends, before the character is free.</summary>
    public Action? AsTheLiftStops { get; set; }

    /// <summary>Stepping on a lift does nothing: something else may take the character there.</summary>
    public bool LiftsStandStill { get; set; }

    bool IWalkingGym.Hitting => Riding && _frame >= StepEnds;

    void IWalkingGym.Tick()
    {
    }

    bool IWalkingGym.TryHit(int x, int z, Heading heading) => false;

    // Pushed down from the exit's mat, the drawn map decides.
    bool? IWalkingGym.CanStep((int X, int Z) from, (int X, int Z) to) =>
        _places.Map != Map || (from == Exit && to == (Exit.X, Exit.Z + 1)) ? null : CanalaveGymFloors.IsOpen(Floor - 1, to.X, to.Z);

    /// <summary>The player is in the gym as on coming in from the city, but for the lifts ridden since, on a floor from 1.</summary>
    public void Show(int x, int z, int floor, params int[] ridden)
    {
        _walking.Gym = this;
        _walking.MostFrames = LongWalk;
        _lift = -1;
        _stoodOn = (x, z);
        _places.PlayerHeight = (floor - 1) * FloorHeight;
        WriteTheFloors();
        SetBits(ridden.Aggregate(BitsOnComingIn, (bits, lift) => bits ^ (1u << lift)));

        // The land's terrain has no wall in the gym.
        var rows = Enumerable.Range(0, CanalaveGymFloors.Side).Select(row => row == Exit.Z
            ? new string('.', Exit.X) + "X" + new string('.', CanalaveGymFloors.Side - Exit.X - 1)
            : new string('.', CanalaveGymFloors.Side));
        _drawn.Show(string.Join("\n", rows), Map, (0, 0), (0, 0), standing: (x, z));
    }

    /// <summary>A person or a thing on a floor from 1.</summary>
    public int AddPerson(int looks, int x, int z, int floor) =>
        _places.AddObject(looks, x, z, facing: 1, height: (floor - 1) * FloorHeight);

    /// <summary>A tile of a floor from 1 becomes something no wall is.</summary>
    public void WriteWall(int floor, int x, int z, byte value) => _memory.Write(WallAddress(floor - 1, x, z), value);

    /// <summary>A lift of the table goes between other two tiles, each on a floor from 1.</summary>
    public void WriteLift(int lift, (int X, int Z, int Floor) a, (int X, int Z, int Floor) b) =>
        WriteLift(lift, new LiftStop(a.X, a.Z, a.Floor - 1), new LiftStop(b.X, b.Z, b.Floor - 1));

    /// <summary>The saved game keeps another map's features.</summary>
    public void KeepOtherFeatures() => _save.SetMapFeatures(FeaturesId + 1, BitConverter.GetBytes(_bits));

    void IWalkingGym.FramePassed()
    {
        if (_places.Map != Map)
        {
            return;
        }

        var stands = _places.PlayerObject;
        if (!Riding)
        {
            var here = new LiftStop(stands.X, stands.Z, Floor - 1);
            var rests = stands == _stoodOn ? -1 : Array.FindIndex(Lifts, each => here == each.A || here == each.B);
            _stoodOn = stands;
            if (rests >= 0 && here == EndOf(rests) && !LiftsStandStill)
            {
                _lift = rests;
                _frame = 0;
                _from = here;
            }

            return;
        }

        _frame++;
        if (_frame == TaskStarts)
        {
            _places.Busy = true;
            SetBits(_bits ^ (1u << _lift));
            _to = EndOf(_lift);
        }
        else if (_frame > TaskStarts)
        {
            Move(_frame - TaskStarts);
        }
    }

    private void Move(int frame)
    {
        int length;
        if (_from.Floor != _to.Floor)
        {
            length = Math.Abs(_to.Floor - _from.Floor) == 1 ? FramesUpOneFloor : FramesUpThreeFloors;
            _places.PlayerHeight = ((_from.Floor * length) + ((_to.Floor - _from.Floor) * frame)) * FloorHeight / length;
        }
        else
        {
            var tiles = Math.Abs(_to.X - _from.X) + Math.Abs(_to.Z - _from.Z);
            var crossed = Math.Min(tiles, frame / FramesPerTile);
            var tile = (_from.X + (Math.Sign(_to.X - _from.X) * crossed), _from.Z + (Math.Sign(_to.Z - _from.Z) * crossed));
            _places.PlayerObject = tile;
            _places.MoveLocation(tile.Item1, tile.Item2);
            length = (tiles * FramesPerTile) + FramesAfterSliding;
        }

        if (frame == length)
        {
            _lift = -1;
            _stoodOn = _places.PlayerObject;
            _places.Busy = false;
            AsTheLiftStops?.Invoke();
        }
    }

    private LiftStop EndOf(int lift) => (_bits & (1u << lift)) != 0 ? Lifts[lift].B : Lifts[lift].A;

    private void SetBits(uint bits)
    {
        _bits = bits;
        _save.SetMapFeatures(FeaturesId, BitConverter.GetBytes(bits));
    }

    private void WriteTheFloors()
    {
        for (var floor = 0; floor < CanalaveGymFloors.Count; floor++)
        {
            for (var z = 0; z < CanalaveGymFloors.Side; z++)
            {
                for (var x = 0; x < CanalaveGymFloors.Side; x++)
                {
                    _memory.Write(WallAddress(floor, x, z), (byte)(CanalaveGymFloors.IsOpen(floor, x, z) ? 0 : 1));
                }
            }
        }

        for (var lift = 0; lift < Lifts.Length; lift++)
        {
            WriteLift(lift, Lifts[lift].A, Lifts[lift].B);
        }
    }

    // The model (4 bytes), each end's x, height in tiles and z, the floor of each, whether it starts at B, and padding.
    private void WriteLift(int lift, LiftStop a, LiftStop b)
    {
        var address = LiftsAddress + (LiftLength * (uint)lift);
        _memory.WriteUInt32(address, 0x101);
        var bytes = new[]
        {
            a.X, a.Floor * HeightInTiles, a.Z, b.X, b.Floor * HeightInTiles, b.Z, a.Floor, b.Floor,
            (int)((BitsOnComingIn >> lift) & 1), 0, 0, 0,
        };
        for (var i = 0; i < bytes.Length; i++)
        {
            _memory.Write(address + 4 + (uint)i, (byte)bytes[i]);
        }
    }

    private static uint WallAddress(int floor, int x, int z) =>
        WallsAddress + (uint)((((floor * CanalaveGymFloors.Side) + z) * CanalaveGymFloors.Side) + x);
}

/// <summary>A tile of the Canalave Gym and its floor, from 0.</summary>
internal readonly record struct LiftStop(int X, int Z, int Floor);
