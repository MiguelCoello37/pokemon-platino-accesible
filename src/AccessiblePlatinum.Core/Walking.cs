using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The one walk under way to a point of interest (ST-63): looks at the game after each frame, decides what the pad
/// holds and says how the walk ended. It knows nothing of what is selected: it is given the point's key.
/// </summary>
internal sealed class Walking
{
    // About a second without moving or turning: whatever holds the character, there is no way (plan core/st-63, D5).
    private const int MostStillFrames = 60;

    // Before turning to what a walk in motion would push: longer than a step, 16 frames walking (traced, ST-73).
    private const int TurnRestFrames = 24;

    private enum Phase
    {
        None,
        Going,

        // Pushed into a door or out of a warp: the pad is the player's again, and the map is about to change.
        Passing,

        // The player stopped it: the directions stay held empty until they let the D-pad go (D3).
        LettingGo,
    }

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly IPad _pad;
    private readonly WayOfMap _ways;
    private readonly LiftWatch _lifts;
    private readonly ISpeech _speech;
    private readonly string _language;

    private Phase _phase;
    private PointKey _key;
    private Func<OverworldView, IReadOnlyList<IPointOfInterest>?> _points = _ => null;
    private LandCells _cells = new();
    private uint _map;
    private Tile _location;
    private Tile _tile;
    private int _facing;
    private int _still;
    private int _sinceStep;
    private IReadOnlyList<MapObjectRecord> _seen = Array.Empty<MapObjectRecord>();
    private IPointOfInterest? _point;
    private IReadOnlyList<Stretch> _way = Array.Empty<Stretch>();

    // Whether one step is left: a map that changes during it is the goal's (a connection's tile is on the next map).
    private bool _lastStep;

    // Whether the push under way goes into a door or out of a warp, so the game taking the character is the way's end.
    private bool _entering;

    // Kept from the push that goes ashore, and from the pushes and presses that use a move on the way, so the busy frames
    // they cause don't end the walk.
    private Landing? _landing;
    private UsingAMove? _usingAMove;

    // The character has stepped on a lift that is about to carry them: until it does, memory looks as after a ride.
    private bool _boarding;
    private LiftRide? _ride;

    public Walking(IMemory memory, AddressTable addresses, IPad pad, WayOfMap ways, LiftWatch lifts, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _pad = pad;
        _ways = ways;
        _lifts = lifts;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether a walk holds the D-pad: once the character goes through a door, there is nothing left to stop.</summary>
    public bool UnderWay => _phase == Phase.Going;

    /// <summary>The point the walk under way goes to; null when none is.</summary>
    public PointKey? Goal => _phase == Phase.Going ? _key : null;

    /// <summary>Whether a character looking this way, with this way left, is already where a walk to the point ends.</summary>
    public static bool IsAtEnd(IPointOfInterest point, IReadOnlyList<Stretch> way, int facing) =>
        way.Count == 0 || (EndsFacing(point) && OneStepLeft(way) && facing == way[0].Heading.Facing());

    /// <summary>Walks to the point with this key from the next frame on, among the points `points` reads each time.</summary>
    public void Start(PointKey key, Func<OverworldView, IReadOnlyList<IPointOfInterest>?> points, uint map, Tile player)
    {
        // The pad may still be held empty by a walk the player has just stopped.
        _pad.Release();
        _phase = Phase.Going;
        _key = key;
        _points = points;
        _cells = new LandCells();
        _map = map;
        _location = player;
        _still = 0;
        _sinceStep = 0;
        _point = null;
        _seen = Array.Empty<MapObjectRecord>();
        _lastStep = false;
        _entering = false;
        _landing = null;
        _usingAMove = null;
        _boarding = false;
        _ride = null;
        _lifts.Forget();
    }

    /// <summary>The player stops the walk where the character is, interrupting. False when it couldn't be spoken.</summary>
    public bool Stop()
    {
        End();
        return Say(MessageId.Stopped, interrupt: true);
    }

    /// <summary>
    /// One frame of the walk (plan core/st-63, section 2). `view` is null on another screen, and also when the memory
    /// can't be read, which `readable` tells. False when something couldn't be spoken.
    /// </summary>
    public bool AfterFrame(bool readable, OverworldView? view)
    {
        if (_phase == Phase.None)
        {
            return true;
        }

        if (_phase == Phase.LettingGo)
        {
            LetGo();
            return true;
        }

        if (!readable)
        {
            return Unreadable();
        }

        if (_phase == Phase.Passing)
        {
            return Pass(view);
        }

        if (view is { Busy: true } && _landing is not null)
        {
            if (view.ReadMapObjects() is not { } objects || MapObjects.Player(objects) is not { } player)
            {
                return Unreadable();
            }

            if (_landing.CanStillBe(player.Tile))
            {
                return !_pad.PlayerHoldsDirection || StopForThePlayer();
            }
        }

        if (view is { Busy: true } && _usingAMove is not null)
        {
            return _pad.PlayerHoldsDirection ? StopForThePlayer() : Apply(_usingAMove.OnBusy());
        }

        if (view is { Busy: true })
        {
            if (view.ReadMapObjects() is not { } objects || MapObjects.Player(objects) is not { } player)
            {
                if (_ride is not null)
                {
                    return Unreadable();
                }
            }
            else if (Rides(view, player, out var spoken))
            {
                return spoken;
            }
        }

        if (view is null || view.Busy)
        {
            if (_entering)
            {
                _phase = Phase.Passing;
                _pad.Release();
            }
            else
            {
                End();
            }

            return true;
        }

        // The move's script is over and it wasn't used: the player answered No, and isn't asked again.
        if (_usingAMove is { Started: true })
        {
            if (_usingAMove.Worked(view) is not { } worked)
            {
                return Unreadable();
            }

            if (!worked)
            {
                End();
                return true;
            }

            // What the move got the character past opens another way.
            _usingAMove = null;
            _point = null;
        }

        // Another map, or a save state loaded: the walk was of somewhere else. A connection's goal is on the next map.
        if (view.Map != _map || view.Player.StepsFrom(_location) > 1)
        {
            var arrived = view.Map != _map && _lastStep;
            End();
            return !arrived || Say(MessageId.Arrived, interrupt: false);
        }

        _location = view.Player;
        if (_ride is not null)
        {
            // Up or down the tile is the same, and the way isn't.
            _ride = null;
            _boarding = false;
            _point = null;
        }

        if (!_lifts.See(view))
        {
            return Unreadable();
        }

        return _pad.PlayerHoldsDirection ? StopForThePlayer() : Go(view);
    }

    // Without this the busy frames of a lift would end the walk, as those of a battle do.
    private bool Rides(OverworldView view, MapObjectRecord player, out bool spoken)
    {
        spoken = true;
        if (_ride is null)
        {
            _ride = _lifts.Started(view, player);
            if (_ride is null)
            {
                if (!_lifts.IsAboutToMove(view, player))
                {
                    return false;
                }

                spoken = HoldStill();
                return true;
            }

            spoken = _speech.Speak(WaySentence.Announcing(_ride.Ride, _language), interrupt: false);
        }

        if (!_ride.CanStillBe(FloorTile.Of(player)))
        {
            return false;
        }

        // A platform that slides takes the location many tiles away.
        _location = view.Player;
        spoken &= HoldStill();
        return true;
    }

    // While the game carries the character the D-pad is held empty, and a direction of the player's stops the walk.
    private bool HoldStill()
    {
        if (_pad.PlayerHoldsDirection)
        {
            return StopForThePlayer();
        }

        _pad.Hold(null);
        return true;
    }

    private bool Apply(MoveFrame frame)
    {
        if (frame == MoveFrame.Over)
        {
            End();
        }
        else if (frame == MoveFrame.PressA)
        {
            _pad.HoldA();
        }
        else
        {
            _pad.Hold(null);
        }

        return true;
    }

    private bool StopForThePlayer()
    {
        _phase = Phase.LettingGo;
        _pad.Hold(null);
        return Say(MessageId.Stopped, interrupt: true);
    }

    private void LetGo()
    {
        if (_pad.PlayerHoldsDirection)
        {
            _pad.Hold(null);
        }
        else
        {
            End();
        }
    }

    // The map changes some frames after the push; a locked door's task ends on the same map.
    private bool Pass(OverworldView? view)
    {
        if (view is null)
        {
            return true;
        }

        if (view.Map != _map)
        {
            End();
            return Say(MessageId.Arrived, interrupt: false);
        }

        if (!view.Busy)
        {
            End();
        }

        return true;
    }

    private bool Go(OverworldView view)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return Unreadable();
        }

        if (MapObjects.Player(objects) is not { } player)
        {
            return Unreadable();
        }

        // The player's object takes the tile it goes to as the step starts; the location follows (plan core/st-63, section 1).
        var moved = player.Tile != _tile || player.Facing != _facing;
        _still = moved || _point is null ? 0 : _still + 1;
        // Not where the walk starts nor where a ride has left them: that lift has already moved.
        _boarding = player.Tile == _tile ? _boarding : _point is not null && _lifts.RestsAt(view, player);
        _sinceStep = player.Tile != _tile ? 0 : _sinceStep + 1;
        _tile = player.Tile;
        _facing = player.Facing;

        if (_boarding)
        {
            _pad.Hold(null);
            return _still < MostStillFrames || NoWay();
        }

        var others = objects.Where(each => each.LocalId != MapObjects.PlayerLocalId).ToList();
        if (_point is null || moved || !StandWhereTheyStood(others, _seen))
        {
            _seen = others;
            if (_points(view) is not { } points)
            {
                return Unreadable();
            }

            _point = points.FirstOrDefault(point => point.Key == _key);
            if (_point is null)
            {
                return NoWay();
            }

            if (!_ways.TryFind(view, _tile, _point, _cells, out var found))
            {
                return Unreadable();
            }

            if (found.Stretches is not { } way)
            {
                End();
                return _speech.Speak(WaySentence.Of(found, _language), interrupt: false);
            }

            _way = way;
        }

        return Push(view, _point);
    }

    private bool Push(OverworldView view, IPointOfInterest point)
    {
        Heading heading;
        _landing = null;
        var under = _usingAMove;
        _usingAMove = null;
        if (_way.Count > 0)
        {
            if (IsAtEnd(point, _way, _facing))
            {
                return Arrive();
            }

            _lastStep = OneStepLeft(_way);
            _entering = _lastStep && point.WalkEnd == WalkEnd.Through;
            heading = _way[0].Heading;
            if (_way[0].Kind == MoveKind.Ashore)
            {
                _landing = new Landing(_tile.Step(heading));
            }
            else
            {
                _usingAMove = MoveFor(_way[0], under);
            }

            if (point.WalkEnd == WalkEnd.FacingFromRest && _lastStep && _sinceStep < TurnRestFrames)
            {
                _pad.Hold(null);
                return true;
            }
        }
        else
        {
            Heading? push = null;
            if (!EndsFacing(point) && !_ways.TryReadWarpPush(view, _tile, _cells, out push))
            {
                return Unreadable();
            }

            if (push is not { } leaving)
            {
                return Arrive();
            }

            _lastStep = true;
            _entering = true;
            heading = leaving;
        }

        if (_still >= MostStillFrames)
        {
            return NoWay();
        }

        // Pushed towards the water or an obstacle the character only turns to it; facing it, A asks for the move.
        if (_usingAMove is not null && _facing == heading.Facing())
        {
            return Apply(_usingAMove.BeforeIt());
        }

        return HoldTowards(heading, view, point);
    }

    // The one under way is kept while the stretch still asks for it: a new one would forget the game has run its script.
    private UsingAMove? MoveFor(Stretch stretch, UsingAMove? under)
    {
        var target = _tile.Step(stretch.Heading);
        if (under?.Kind == stretch.Kind && under.Target == target)
        {
            return under;
        }

        if (stretch.Kind == MoveKind.Surf)
        {
            return new StartingToSurf(_memory, _addresses, target);
        }

        return ObstacleMove.Of(stretch.Kind) is { } obstacle ? new ClearingTheWay(_memory, _addresses, obstacle, target) : null;
    }

    private bool HoldTowards(Heading heading, OverworldView view, IPointOfInterest point)
    {
        if (view.ReadAvatarState() is not { } avatar)
        {
            return Unreadable();
        }

        // B, which runs on foot, changes the bike's gear: the player's is kept (plan core/st-65, D1).
        if (avatar != AvatarState.OnBike)
        {
            _pad.Hold(heading, run: true);
            return true;
        }

        if (view.ReadBike() is not { } bike)
        {
            return Unreadable();
        }

        _pad.Hold(BikeBrake.LetsGo(_way, point.WalkEnd, bike) ? null : heading);
        return true;
    }

    private static bool EndsFacing(IPointOfInterest point) => point.WalkEnd is WalkEnd.Facing or WalkEnd.FacingFromRest;

    private static bool OneStepLeft(IReadOnlyList<Stretch> way) => way.Count == 1 && way[0].Steps == 1;

    // Only who stands where makes the way another one; the way someone looks doesn't.
    private static bool StandWhereTheyStood(IReadOnlyList<MapObjectRecord> now, IReadOnlyList<MapObjectRecord> before) =>
        now.Count == before.Count && now.Zip(before, (a, b) => a.InUse == b.InUse && a.Hidden == b.Hidden && a.Tile == b.Tile).All(same => same);

    private bool Arrive()
    {
        End();
        return Say(MessageId.Arrived, interrupt: false);
    }

    private bool NoWay()
    {
        End();
        return Say(MessageId.NoWay, interrupt: false);
    }

    private bool Unreadable()
    {
        End();
        return Say(MessageId.MemoryUnreadable, interrupt: false);
    }

    private void End()
    {
        _phase = Phase.None;
        _pad.Release();
    }

    private bool Say(MessageId message, bool interrupt) => _speech.Speak(Messages.Text(message, _language), interrupt);
}
