using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The Snowpoint Gym as the game keeps it, and a slide over its ice with the frames and the words of the trace
/// (docs/implementation/snowpoint-gym.md). Its rule for where a slide goes is written apart from the core's but from the same
/// note: what tells that both are right is the ways of the scenarios, which the real game slid.
/// </summary>
public sealed class SnowpointGymGame : IWalkingGym
{
    public const int Map = 167;

    public const int Snowball = 118;
    private const int FirstSnowballId = 8;

    private const int FirstTileFrames = 16;
    private const int SlideBackFrames = 32;
    private const int LocationLag = 2;
    private const int TopSpeed = 3;

    // By speed.
    private static readonly int[] TileFrames = { 8, 6, 4, 4 };

    private readonly PlacesGame _places;
    private readonly DrawnMap _drawn;
    private readonly WalkingGame _walking;
    private readonly Dictionary<(int X, int Z), int> _snowballs = new();
    private Heading _heading;
    private int _speed;
    private int _frame;
    private int _length;
    private bool _goingBack;
    private bool _justStopped;

    public SnowpointGymGame(PlacesGame places, DrawnMap drawn, WalkingGame walking)
    {
        _places = places;
        _drawn = drawn;
        _walking = walking;
    }

    /// <summary>In the order the game keeps them.</summary>
    public static IReadOnlyList<(int X, int Z)> Snowballs { get; } = new[]
    {
        (9, 4), (9, 8), (10, 8), (10, 15), (10, 21), (11, 8), (11, 11), (11, 14), (11, 16), (12, 8),
        (12, 18), (12, 21), (13, 4), (13, 8), (17, 17), (17, 18), (17, 19), (17, 20), (20, 23),
    };

    /// <summary>A push onto the ice hasn't ended.</summary>
    public bool Sliding { get; private set; }

    /// <summary>The way the character slides once the game moves them by itself; null before that, and at rest.</summary>
    public Heading? SlidesTowards => Sliding && _places.ForcedMovement && !_goingBack ? _heading : null;

    public int Speed => _speed;

    /// <summary>The tile where a trainer stops the character, once.</summary>
    public (int X, int Z)? TrainerStopsAt { get; set; }

    bool IWalkingGym.Hitting => Sliding;

    /// <summary>The gym over the scenarios' floor, with its snowballs standing.</summary>
    public void Show(int x, int z)
    {
        ShowFloor(SnowpointGymFloor.Drawing, (0, 0), (x, z));
        for (var i = 0; i < Snowballs.Count; i++)
        {
            AddSnowball(Snowballs[i].X, Snowballs[i].Z, FirstSnowballId + i);
        }
    }

    /// <summary>Any floor as if it were the gym's, its first character on a tile and nobody on it.</summary>
    public void ShowFloor(string drawing, (int X, int Z) first, (int X, int Z) player)
    {
        _walking.Gym = this;
        _snowballs.Clear();
        TrainerStopsAt = null;
        Rest(playerMoveState: 0);
        _drawn.Show(drawing, Map, (0, 0), first, SnowpointGymFloor.Terrain, standing: player,
            ground: SnowpointGymFloor.HeightsOf(drawing, first.X, first.Z).After);
    }

    public void AddSnowball(int x, int z, int? localId = null) =>
        _snowballs[(x, z)] = _places.AddObject(Snowball, x, z, facing: 1, localId: localId);

    public void Break(int x, int z) => _places.FreeObject(_snowballs[(x, z)]);

    public bool IsStanding(int x, int z) => _places.InUse(_snowballs[(x, z)]);

    bool? IWalkingGym.CanStep((int X, int Z) from, (int X, int Z) to)
    {
        if (_places.Map != Map || _drawn.At(to.X, to.Z) is null or '#')
        {
            return null;
        }

        var heading = System.Enum.GetValues<Heading>().Single(each => WalkingGame.Next(from.X, from.Z, each) == to);
        return IsOpen(from, heading);
    }

    // A push onto the ice: it starts as a step, and the game goes on with it.
    bool IWalkingGym.TryHit(int x, int z, Heading heading)
    {
        if (_places.Map != Map || _drawn.At(x, z) is not { } tile || !SnowpointGymFloor.IsIce(tile)
            || !IsOpen(_places.PlayerObject, heading))
        {
            return false;
        }

        _heading = heading;
        _goingBack = false;
        Sliding = true;
        Take((x, z), FirstTileFrames);
        (_places.ForcedMovement, _places.MoveState, _places.PlayerMoveState) = (false, 1, 0);
        return true;
    }

    void IWalkingGym.Tick()
    {
        _frame++;
        if (_frame == 1)
        {
            _places.PlayerMoveState = _places.ForcedMovement ? 2 : 1;
        }

        if (_frame == LocationLag)
        {
            _places.MoveLocation(_places.PlayerObject.X, _places.PlayerObject.Z);
        }
        else if (_frame == _length)
        {
            EndTile();
        }
    }

    void IWalkingGym.FramePassed()
    {
        if (!Sliding && _places.PlayerMoveState == 3)
        {
            // The frame it stops has this state still; the next one is at rest.
            _places.PlayerMoveState = _justStopped ? 3 : 0;
            _justStopped = false;
        }
    }

    private void EndTile()
    {
        var here = _places.PlayerObject;
        if (here == TrainerStopsAt)
        {
            TrainerStopsAt = null;
            Sliding = false;
            _speed = 0;
            _places.Busy = true;
            (_places.MoveState, _places.PlayerMoveState) = (0, 0);
            return;
        }

        var tile = _drawn.At(here.X, here.Z)!.Value;
        if (_goingBack || !SnowpointGymFloor.IsIce(tile))
        {
            Stop();
            return;
        }

        var next = WalkingGame.Next(here.X, here.Z, _heading);
        if (_speed > 0 && _snowballs.ContainsKey(next) && IsStanding(next.X, next.Z))
        {
            Break(next.X, next.Z);
        }

        var falls = SnowpointGymFloor.Falls(tile, _heading);
        var open = IsOpen(here, _heading);
        if (!open && falls >= 0)
        {
            Stop();
            return;
        }

        if (open && _speed + falls >= 0)
        {
            _speed = System.Math.Min(TopSpeed, _speed + falls);
            Take(next, TileFrames[_speed]);
        }
        else if (IsOpen(here, Back))
        {
            _speed = 0;
            _goingBack = true;
            Take(WalkingGame.Next(here.X, here.Z, Back), SlideBackFrames);
        }
        else
        {
            Stop();
            return;
        }

        (_places.ForcedMovement, _places.MoveState) = (true, 1);
        _places.BikeSpeed = _speed;
    }

    private void Take((int X, int Z) tile, int frames)
    {
        _places.PlayerObject = tile;
        _frame = 0;
        _length = frames;
    }

    private void Stop()
    {
        Rest(playerMoveState: 3);
        _justStopped = true;
    }

    private void Rest(int playerMoveState)
    {
        Sliding = false;
        _speed = 0;
        _places.BikeSpeed = 0;
        (_places.ForcedMovement, _places.MoveState, _places.PlayerMoveState) = (false, 0, playerMoveState);
    }

    private Heading Back => _heading switch
    {
        Heading.Left => Heading.Right,
        Heading.Right => Heading.Left,
        Heading.Up => Heading.Down,
        _ => Heading.Up,
    };

    // The one-way tile isn't crossed by its left side.
    private bool IsOpen((int X, int Z) from, Heading heading)
    {
        var (x, z) = WalkingGame.Next(from.X, from.Z, heading);
        return _drawn.At(x, z) is { } there && there != '#' && !_places.Occupied(x, z)
            && !(there == '<' && heading == Heading.Right)
            && !(_drawn.At(from.X, from.Z) == '<' && heading == Heading.Left);
    }
}
