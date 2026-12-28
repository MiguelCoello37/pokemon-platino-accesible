using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The Pastoria Gym as the game keeps it: the water in the saved game, and what stepping on a button does with the
/// frames of the trace (docs/implementation/pastoria-gym.md). Which steps the water allows is said here by a rule of the
/// suite's own, so a wrong one in the core doesn't hide.
/// </summary>
public sealed class PastoriaGymGame : IWalkingGym, IHintedGym
{
    public const int Map = 122;

    // The water as the saved game's byte says it: the button pressed, orange down, green middle, blue up.
    public const int Down = 0;
    public const int Middle = 1;
    public const int Up = 2;

    private const int FeaturesId = 1;
    private const int WaterStep = 32;
    private const int MostDifference = 20;

    // Frames counted from the one the character takes the button's tile: the task starts, the byte changes, the ground
    // takes the height and, 2 frames later, the task ends.
    private const int TaskStarts = 15;
    private const int ByteChanges = 16;
    private const int TaskEnds = 113;
    private const int TaskEndsBetweenDownAndUp = 177;

    private readonly PlacesGame _places;
    private readonly SaveData _save;
    private readonly DrawnMap _drawn;
    private readonly WalkingGame _walking;
    private (int X, int Z) _stoodOn;
    private (int X, int Z) _location;
    private int _frame = -1;
    private int _pressed;
    private int _ends;

    public PastoriaGymGame(PlacesGame places, SaveData save, DrawnMap drawn, WalkingGame walking)
    {
        _places = places;
        _save = save;
        _drawn = drawn;
        _walking = walking;
    }

    public static IReadOnlyList<(int X, int Z, int Colour)> Buttons { get; } = new[]
    {
        (3, 34, Down), (9, 14, Down), (19, 22, Down), (23, 31, Down),
        (10, 30, Middle), (17, 9, Middle), (19, 13, Middle), (19, 24, Middle),
        (3, 6, Up), (9, 24, Up),
    };

    public int Water { get; private set; } = Middle;

    /// <summary>Whether a button's task is coming or running: the water hasn't stopped.</summary>
    public bool Moving => _frame >= 0;

    Type IHintedGym.Follower => typeof(PastoriaHintSteps);

    bool IWalkingGym.Hitting => false;

    void IWalkingGym.Tick()
    {
    }

    bool IWalkingGym.TryHit(int x, int z, Heading heading) => false;

    bool? IWalkingGym.CanStep((int X, int Z) from, (int X, int Z) to) =>
        _places.Map == Map ? CanStep(from, to, _places.PlayerHeight) : null;

    public void Show(int water, int x, int z)
    {
        _walking.Gym = this;
        Water = water;
        _frame = -1;
        _stoodOn = _location = (x, z);
        WriteWater();
        _places.PlayerHeight = StartHeight(x, z);
        _drawn.Show(PastoriaGymFloor.Drawing, Map, (0, 0), (0, 0), PastoriaGymFloor.Terrain,
            heights: PastoriaGymFloor.Heights, standing: (x, z));
    }

    /// <summary>A neighbour of the tile the player can step onto it from, with the water as it is.</summary>
    public (int X, int Z) Beside(int x, int z) =>
        new[] { (x, z - 1), (x - 1, z), (x + 1, z), (x, z + 1) }
            .First(each => _drawn.At(each.Item1, each.Item2) is { } tile && tile != '#'
                && CanStep(each, (x, z), StartHeight(each.Item1, each.Item2)));

    void IWalkingGym.FramePassed()
    {
        if (_places.Map != Map)
        {
            return;
        }

        var stands = _places.PlayerObject;
        if (_frame < 0 && stands != _stoodOn
            && Buttons.FirstOrDefault(each => (each.X, each.Z) == stands) is var button && button.X != 0 && button.Colour != Water)
        {
            _frame = 0;
            _pressed = button.Colour;
            _ends = Math.Abs(_pressed - Water) == 2 ? TaskEndsBetweenDownAndUp : TaskEnds;
        }
        else if (_frame >= 0)
        {
            _frame++;
            if (_frame == TaskStarts)
            {
                _places.Busy = true;
            }
            else if (_frame == ByteChanges)
            {
                Water = _pressed;
                WriteWater();
            }
            else if (_frame == _ends)
            {
                _places.Busy = false;
                _frame = -1;
            }
        }

        _stoodOn = stands;
        if ((_places.X, _places.Z) != _location)
        {
            _location = (_places.X, _places.Z);
            _places.PlayerHeight = HeightFor(_places.X, _places.Z, _places.PlayerHeight);
        }
    }

    // The ground is wall past the drawing; a tile the water covers can't be walked, one level with it can, and no step
    // changes the height by 20 or more.
    internal bool CanStep((int X, int Z) from, (int X, int Z) to, int height)
    {
        if (_drawn.At(to.X, to.Z) is not { } tile || !PastoriaGymFloor.Heights.ContainsKey(tile))
        {
            return false;
        }

        var there = HeightFor(to.X, to.Z, height);
        var covered = PastoriaGymFloor.Terrain.GetValueOrDefault(tile) == PastoriaGymFloor.CoveredByTheWater
            && there == Water * WaterStep && PastoriaGymFloor.Heights[tile] < there;
        return Math.Abs(there - height) < MostDifference && !covered;
    }

    // Of a tile's own height and the water's over it, the nearest to the walker's.
    internal int HeightFor(int x, int z, int height)
    {
        var own = PastoriaGymFloor.Heights[_drawn.At(x, z)!.Value];
        var water = Water * WaterStep;
        var inTheWater = x >= 1 && x < 26 && z >= 2 && z < 40;
        return inTheWater && water > own && Math.Abs(water - height) < Math.Abs(own - height) ? water : own;
    }

    private int StartHeight(int x, int z)
    {
        var tile = PastoriaGymFloor.Drawing.Split('\n')[z][x];
        var own = PastoriaGymFloor.Heights.GetValueOrDefault(tile);
        return tile == 'w' ? Math.Max(own, Water * WaterStep) : own;
    }

    private void WriteWater() => _save.SetMapFeatures(FeaturesId, new[] { (byte)Water });
}
