using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The punching bags and tyres of the Veilstone Gym as the game keeps them, and what a hit does, with the frames of the
/// traces (docs/implementation/veilstone-gym.md). Where a hit sends a bag is what each scenario says of its rail.
/// </summary>
public sealed class VeilstoneGymGame : IWalkingGym, IHintedGym
{
    public const int Map = 133;

    // OBJ_EVENT_GFX_INVISIBLE, the local id of every bag and stack, and the word that tells them apart.
    public const int Looks = 8192;
    public const int LocalId = 253;
    private const int BagData = 1;
    private const int TyresData = 0;

    // Frames counted from the one the task is set: the bag's tile changes once, the tyres' record is free later, and
    // the task ends after that; a bag that doesn't move swings.
    private const int BagStops = 123;
    private const int TyresGone = 221;
    private const int TaskOver = 229;
    private const int SwingOver = 107;

    // FieldTask: its own data at 0x0C. VeilstoneGym_BagAnimation: the direction at 0x08, the bag's tile at 0x0C and 0x10.
    private const uint TaskLength = 0x20;
    private const uint TaskDataOffset = 0x0C;
    private const uint DataLength = 0x40;

    private readonly PlacesGame _places;
    private readonly FakeMemory _memory;
    private readonly Dictionary<(int X, int Z), int> _bags = new();
    private readonly Dictionary<(int X, int Z), int> _tyres = new();
    private readonly Dictionary<((int X, int Z) Bag, Heading Heading), int> _reach = new();
    private readonly uint _task;
    private readonly uint _data;
    private int _frame;
    private (int X, int Z) _from;
    private (int X, int Z) _to;
    private int _travels;
    private bool _byTheRails;

    public VeilstoneGymGame(PlacesGame places, FakeMemory memory, WalkingGame walking)
    {
        _places = places;
        _memory = memory;
        _task = memory.Allocate(TaskLength);
        _data = memory.Allocate(DataLength);
        walking.Gym = this;
    }

    Type IHintedGym.Follower => typeof(VeilstoneGymSteps);

    public bool Hitting { get; private set; }

    /// <summary>The map is shown with no bag nor tyres yet.</summary>
    public void Show(int x, int z)
    {
        _bags.Clear();
        _tyres.Clear();
        _reach.Clear();
        _byTheRails = false;
        Hitting = false;
        _places.Show(Map, System.Array.Empty<GameDoor>(), x, z);
    }

    /// <summary>The whole gym as it is on coming in, over the suite's floor, with the player on a tile.</summary>
    public void ShowAsOnComingIn(DrawnMap drawn, int x, int z)
    {
        Show(x, z);
        drawn.Show(VeilstoneGymFloor.WithThePlayerAt(x, z), Map, (x, z), (x, z));
        foreach (var (bagX, bagZ) in VeilstoneGymSteps.Bags)
        {
            AddBag(bagX, bagZ);
        }

        foreach (var (tyresX, tyresZ) in VeilstoneGymSteps.Tyres)
        {
            AddTyres(tyresX, tyresZ);
        }

        SendsByTheRails();
    }

    public void AddBag(int x, int z) => _bags[(x, z)] = Add(x, z, BagData);

    public void AddTyres(int x, int z) => _tyres[(x, z)] = Add(x, z, TyresData);

    /// <summary>A hit sends the bag on this tile so many tiles; none otherwise, and tyres right past its end fall.</summary>
    public void Sends((int X, int Z) bag, Heading heading, int tiles) => _reach[(bag, heading)] = tiles;

    /// <summary>Every bag goes as far as the game's rails let it, up to the tyres in the way.</summary>
    public void SendsByTheRails() => _byTheRails = true;

    public void MoveBag((int X, int Z) initial, int x, int z) => _places.MoveObjectTo(_bags[initial], x, z);

    public void KnockDown(int x, int z) => _places.FreeObject(_tyres[(x, z)]);

    public bool Occupied(int x, int z) => Blocks(x, z) || _bags.Values.Any(id => _places.ObjectTile(id) == (x, z));

    public (int X, int Z) BagTile((int X, int Z) initial) => _places.ObjectTile(_bags[initial]);

    bool? IWalkingGym.CanStep((int X, int Z) from, (int X, int Z) to) => Blocks(to.X, to.Z) ? false : null;

    void IWalkingGym.FramePassed()
    {
    }

    public bool Blocks(int x, int z) => _places.Map == Map && _tyres.TryGetValue((x, z), out var id) && _places.InUse(id);

    /// <summary>Walking into the tile hits the bag standing there; false with none.</summary>
    public bool TryHit(int x, int z, Heading heading)
    {
        if (_places.Map != Map || !_bags.Values.Any(id => _places.ObjectTile(id) == (x, z)))
        {
            return false;
        }

        var initial = _bags.Single(each => _places.ObjectTile(each.Value) == (x, z)).Key;
        _from = (x, z);
        var (dx, dz) = Delta(heading);
        _travels = _byTheRails ? RailsReach(x, z, heading) : _reach.GetValueOrDefault(((x, z), heading));
        _to = (x + (dx * _travels), z + (dz * _travels));
        _frame = 0;
        Hitting = true;

        _memory.WriteUInt32(_task + TaskDataOffset, _data);
        _memory.WriteUInt32(_data + 0x00, 0);
        _memory.WriteUInt32(_data + 0x08, (uint)heading.ToFacing());
        _memory.WriteUInt32(_data + 0x0C, (uint)x);
        _memory.WriteUInt32(_data + 0x10, (uint)z);
        _places.RunTask(_task);
        return true;
    }

    public void Tick()
    {
        _frame++;
        if (_travels == 0)
        {
            if (_frame == SwingOver)
            {
                End();
            }

            return;
        }

        var (stepX, stepZ) = (System.Math.Sign(_to.X - _from.X), System.Math.Sign(_to.Z - _from.Z));
        if (_frame == BagStops)
        {
            _places.MoveObjectTo(_bags.Single(each => _places.ObjectTile(each.Value) == _from).Value, _to.X, _to.Z);
        }
        else if (_frame == TyresGone && _tyres.TryGetValue((_to.X + stepX, _to.Z + stepZ), out var tyres))
        {
            _places.FreeObject(tyres);
        }
        else if (_frame == TaskOver)
        {
            End();
        }
    }

    /// <summary>A loaded state takes the hit away, unfinished.</summary>
    public void CutShort() => End();

    private int RailsReach(int x, int z, Heading heading)
    {
        var (dx, dz) = Delta(heading);
        var reach = VeilstoneGymRails.ReachFrom(x, z, heading);
        var tiles = 0;
        while (tiles < reach && !Blocks(x + (dx * (tiles + 1)), z + (dz * (tiles + 1))))
        {
            tiles++;
        }

        return tiles;
    }

    private void End()
    {
        Hitting = false;
        _places.Busy = false;
    }

    private int Add(int x, int z, int data) =>
        _places.AddObject(Looks, x, z, facing: 1, shown: false, localId: LocalId, data: data);

    private static (int Dx, int Dz) Delta(Heading heading) => heading switch
    {
        Heading.Left => (-1, 0),
        Heading.Right => (1, 0),
        Heading.Up => (0, -1),
        _ => (0, 1),
    };
}

internal static class GameFacing
{
    // The suite's own copy of the numbers the game keeps, so a wrong one in the core doesn't hide.
    public static int ToFacing(this Heading heading) => heading switch
    {
        Heading.Up => 0,
        Heading.Down => 1,
        Heading.Left => 2,
        _ => 3,
    };
}
