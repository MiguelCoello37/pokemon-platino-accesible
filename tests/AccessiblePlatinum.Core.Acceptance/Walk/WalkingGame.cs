using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The character as the game moves it with the D-pad, frame by frame over the drawn map (plan core/st-63, section 1):
/// its map object takes a tile as the step starts and the location follows 2 frames later; a step from another facing
/// turns first; pushing into a door, or out of an exit mat, sets the overworld's task and changes the map later.
/// </summary>
public sealed class WalkingGame
{
    private const int WalkFrames = 16;
    private const int RunFrames = 8;
    private const int SurfFrames = 8;
    // Going ashore is a task of the game's: the character takes the shore's tile on the next frame and the task is over
    // this long after it began (traced, ST-83).
    private const int AshoreFrames = 15;
    private const int OnFoot = 0;
    private const int JumpFrames = 16;
    private const int TurnFrames = 6;
    private const char LedgeDown = 'v';
    private const int LocationLag = 2;
    private const int FramesToEnter = 36;
    private const int SettlingFrames = 10;
    private const int MostFramesToWait = 400;

    // Behaviours of the drawing's characters that can be walked on; "X" is an exit mat, pushed down to leave. A tree's
    // and a rock's tile are walked on once their object is gone.
    private const string Floor = ".@,CXQTR";
    private const string Doors = "DMd";

    private readonly PlacesGame _places;
    private readonly DrawnMap _map;
    private readonly FakePad _pad;
    private readonly GameFrames _frames;
    private readonly SurfShore? _surfShore;
    private readonly FieldObstacles? _obstacles;
    private readonly RiddenBike _bike;
    private (int X, int Z)? _landing;
    private (int X, int Z)? _shore;
    private int _ashoreFrames;
    private int _stepFrames;
    private int _stepLength;
    private int _turning;
    private int _entering;
    private uint _destination;

    public WalkingGame(PlacesGame places, DrawnMap map, FakePad pad, GameFrames frames, SurfShore? surfShore = null,
        FieldObstacles? obstacles = null)
    {
        _obstacles = obstacles;
        _surfShore = surfShore;
        _bike = new RiddenBike(places, pad);
        _places = places;
        _map = map;
        _pad = pad;
        _frames = frames;
    }

    public bool HasRunningShoes { get; set; }

    /// <summary>How long the task that takes a surfing player ashore lasts; longer, as with an event waiting there.</summary>
    public int FramesAshore { get; set; } = AshoreFrames;

    /// <summary>How long a walk may last before the test gives it up.</summary>
    public int MostFrames { get; set; } = 2000;

    /// <summary>What the map's gym does to the character, when it is one with a puzzle on its floor.</summary>
    internal IWalkingGym? Gym { get; set; }

    // A direction held when a step ended: the character turns and walks into what is there without coming to rest.
    private Heading? _inMotion;

    private Heading? _bikeRollsTo;

    /// <summary>A door that doesn't open: pushing into it sets the task, which ends on the same map.</summary>
    public bool DoorsLocked { get; set; }

    /// <summary>Something the walker doesn't see holds the character where it is.</summary>
    public bool Stuck { get; set; }

    /// <summary>The map the connection drawn with "C" leads to; the character crosses to it on that tile.</summary>
    public int? BeyondTheConnection { get; set; }

    /// <summary>The headings of the steps taken, in order.</summary>
    public List<Heading> Steps { get; } = new();

    public List<bool> Ran { get; } = new();

    /// <summary>One frame: the game moves the character by what the D-pad holds, and the tool looks at it.</summary>
    public void Frame()
    {
        _bike.Frame();
        Advance();
        Gym?.FramePassed();
        _surfShore?.Frame(_stepLength == 0);
        _obstacles?.Frame(_stepLength == 0);
        _frames.Frame();
    }

    /// <summary>Frames until the walk has let the D-pad go and the game has finished what it started.</summary>
    public void WalkToTheEnd()
    {
        Frames(SettlingFrames);
        for (var frame = 0; _pad.Holding || _stepLength > 0 || _bikeRollsTo is not null || _entering > 0 || _shore is not null; frame++)
        {
            NUnit.Framework.Assert.That(frame, NUnit.Framework.Is.LessThan(MostFrames), "the walk doesn't end");
            Frame();
        }

        Frames(SettlingFrames);
    }

    /// <summary>Frames until something has happened, far sooner than a whole walk.</summary>
    public void WaitUntil(Func<bool> done, string otherwise)
    {
        for (var frame = 0; !done(); frame++)
        {
            NUnit.Framework.Assert.That(frame, NUnit.Framework.Is.LessThan(MostFramesToWait), otherwise);
            Frame();
        }
    }

    /// <summary>Frames until the character has started this many steps.</summary>
    public void WalkSteps(int steps)
    {
        for (var frame = 0; Steps.Count < steps; frame++)
        {
            NUnit.Framework.Assert.That(frame, NUnit.Framework.Is.LessThan(MostFrames), $"the character has taken {Steps.Count} steps");
            Frame();
        }
    }

    /// <summary>Frames until the game takes the character from the player.</summary>
    public void WalkUntilBusy()
    {
        for (var frame = 0; !_places.Busy; frame++)
        {
            NUnit.Framework.Assert.That(frame, NUnit.Framework.Is.LessThan(MostFrames), "the game never takes the character");
            Frame();
        }
    }

    public void Frames(int count)
    {
        for (var frame = 0; frame < count; frame++)
        {
            Frame();
        }
    }

    private void Advance()
    {
        if (_entering > 0)
        {
            Enter();
        }
        else if (_shore is { } shore)
        {
            GoAshore(shore);
        }
        else if (Gym is { Hitting: true })
        {
            Gym.Tick();
        }
        else if (_stepLength > 0)
        {
            Step();
            if (_stepLength == 0 && _bike.IsRidden)
            {
                _bikeRollsTo = _bike.Next();
            }
            else if (_stepLength == 0)
            {
                _inMotion = _pad.GameDirection;
            }
        }
        else if (_bikeRollsTo is { } onwards)
        {
            _bikeRollsTo = null;
            Ride(onwards);
        }
        else if (_inMotion is { } turned && TurnsInMotionInto(turned))
        {
            _inMotion = null;
        }
        else if (_inMotion is { } held && _pad.GameDirection == held && _places.PlayerFacing != Facing(held) && IsOpen(held))
        {
            // Without having come to rest, a turn is a step (plan core/st-82, section 2).
            _inMotion = null;
            _places.PlayerFacing = Facing(held);
            Move(held);
        }
        else if (_places.InOverworld && !_places.Busy && !Stuck && _pad.GameDirection is { } heading)
        {
            Move(heading);
        }
        else if (_places.InOverworld && !_places.Busy && _bike.SlidesDown)
        {
            _bike.StartSliding();
            Ride(Heading.Down);
        }
    }

    // In motion, a corner is a step like any other, and what is in the way stops the bike dead.
    private void Ride(Heading heading)
    {
        if (_places.InOverworld && !_places.Busy && !Stuck)
        {
            _places.PlayerFacing = Facing(heading);
            Move(heading);
        }

        if (_stepLength == 0)
        {
            _bike.Stop();
        }
    }

    private int StepLength()
    {
        if (_bike.IsRidden)
        {
            // The frame that takes the next tile is one of the step's.
            return _bike.StepFrames - 1;
        }

        return _places.AvatarState == DrawnMap.Surfing ? SurfFrames : _pad.BHeld && HasRunningShoes ? RunFrames : WalkFrames;
    }

    // Turning to a bag without having come to rest hits it at once, whatever the pad holds by then (traced, ST-73).
    private bool TurnsInMotionInto(Heading heading)
    {
        var (x, z) = Next(_places.PlayerObject.X, _places.PlayerObject.Z, heading);
        if (_places.PlayerFacing == Facing(heading) || Gym?.TryHit(x, z, heading) != true)
        {
            return false;
        }

        _places.PlayerFacing = Facing(heading);
        return true;
    }

    private bool IsOpen(Heading heading)
    {
        var (x, z) = Next(_places.PlayerObject.X, _places.PlayerObject.Z, heading);
        return CanGo(x, z) && !_places.Occupied(x, z);
    }

    private bool CanGo(int x, int z) => _map.At(x, z) is { } there
        && (_places.AvatarState == DrawnMap.Surfing
            ? _map.IsWater(x, z) || IsShore(there)
            : Floor.Contains(there) && !_map.IsWater(x, z));

    private static bool IsShore(char there) => Floor.Contains(there) || there == 'P';

    private void GoAshore((int X, int Z) shore)
    {
        _ashoreFrames++;
        if (_ashoreFrames == 1)
        {
            _places.PlayerHeight = DrawnMap.LandHeight;
            _places.PlayerObject = shore;
            _places.MoveLocation(shore.X, shore.Z);
        }
        else if (_ashoreFrames == FramesAshore)
        {
            _places.AvatarState = OnFoot;
            _places.Busy = false;
            _shore = null;
            _inMotion = _pad.GameDirection;
        }
    }

    private void Move(Heading heading)
    {
        if (_turning > 0)
        {
            _turning--;
            return;
        }

        if (_places.PlayerFacing != Facing(heading))
        {
            _places.PlayerFacing = Facing(heading);
            _turning = TurnFrames;
            return;
        }

        var from = _places.PlayerObject;
        var (x, z) = Next(from.X, from.Z, heading);
        if (Gym is not null && Gym.TryHit(x, z, heading))
        {
            return;
        }

        var allowed = Gym?.CanStep((from.X, from.Z), (x, z));
        if (allowed == false)
        {
            return;
        }

        var here = _map.At(from.X, from.Z);
        var there = _map.At(x, z);
        if (here == 'X' && heading == Heading.Down)
        {
            StartEntering();
        }
        else if (there is { } door && Doors.Contains(door))
        {
            StartEntering();
            _destination = _map.DoorAt(x, z);
            Steps.Add(heading);
        }
        else if (there == LedgeDown && heading == Heading.Down && _map.At(x, z + 1) is { } below && Floor.Contains(below) && !_places.Occupied(x, z + 1))
        {
            // As the trace of a real jump shows (docs/implementation/map-objects.md): the ledge's tile as it starts,
            // the landing 16 frames later, the location one tile behind each by 2 frames.
            _places.PlayerObject = (x, z);
            _landing = (x, z + 1);
            _stepLength = JumpFrames + LocationLag;
            _stepFrames = 0;
            Steps.Add(heading);
            Ran.Add(false);
        }
        else if (_places.AvatarState == DrawnMap.Surfing && !_map.IsWater(x, z) && there is { } land && IsShore(land) && !_places.Occupied(x, z))
        {
            _places.Busy = true;
            _shore = (x, z);
            _ashoreFrames = 0;
            Steps.Add(heading);
        }
        else if ((allowed == true || CanGo(x, z)) && !_places.Occupied(x, z))
        {
            _places.PlayerObject = (x, z);
            _bike.TakeStep(heading);
            _stepLength = StepLength();
            _stepFrames = 0;
            Steps.Add(heading);
            Ran.Add(!_bike.IsRidden && _stepLength == RunFrames);
        }
    }

    private void Step()
    {
        _stepFrames++;
        if (_landing is { } landing)
        {
            if (_stepFrames == JumpFrames)
            {
                _places.PlayerObject = landing;
            }

            if (_stepFrames == LocationLag)
            {
                var (ledgeX, ledgeZ) = (landing.X, landing.Z - 1);
                _places.MoveLocation(ledgeX, ledgeZ);
            }
            else if (_stepFrames == JumpFrames + LocationLag)
            {
                _places.MoveLocation(landing.X, landing.Z);
                _landing = null;
                _stepLength = 0;
            }

            return;
        }

        if (_stepFrames == LocationLag)
        {
            var (x, z) = _places.PlayerObject;
            if (BeyondTheConnection is { } map && _map.At(x, z) == 'C')
            {
                _places.CrossTo(map, x, z);
            }
            else
            {
                _places.MoveLocation(x, z);
            }
        }

        if (_stepFrames >= _stepLength)
        {
            _stepLength = 0;
        }
    }

    private void StartEntering()
    {
        _entering = FramesToEnter;
        _places.Busy = true;
        var (x, z) = _places.PlayerObject;
        if (_map.At(x, z) == 'X')
        {
            _destination = _map.DoorAt(x, z);
        }
    }

    private void Enter()
    {
        if (--_entering > 0)
        {
            return;
        }

        if (DoorsLocked)
        {
            _places.Busy = false;
        }
        else
        {
            _places.GoTo((int)_destination, Array.Empty<GameDoor>(), 5, 5);
        }
    }

    internal static (int X, int Z) Next(int x, int z, Heading heading) => heading switch
    {
        Heading.Left => (x - 1, z),
        Heading.Right => (x + 1, z),
        Heading.Up => (x, z - 1),
        _ => (x, z + 1),
    };

    // The suite's own copy of the numbers the map objects keep, so a wrong one in the core doesn't hide.
    private static int Facing(Heading heading) => heading switch
    {
        Heading.Up => 0,
        Heading.Down => 1,
        Heading.Left => 2,
        _ => 3,
    };
}
