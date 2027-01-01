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

        // Gone through the goal: the pad is the player's again, and the map is about to change.
        Passing,

        // The player stopped it: the directions stay held empty until they let the D-pad go (D3).
        LettingGo,
    }

    private readonly IPad _pad;
    private readonly WayOfMap _ways;
    private readonly Func<IReadOnlyList<Takeover>> _makeTakeovers;
    private readonly ISpeech _speech;
    private readonly string _language;

    private Phase _phase;
    private PointKey _key;
    private Func<OverworldView, IReadOnlyList<IPointOfInterest>?> _points = _ => null;
    private LandCells _cells = new();
    private uint _map;
    private Tile _location;
    private int _still;
    private int _sinceStep;

    // In the last free frame. Null before the first, so that a walk counts nothing from where the last one ended.
    private (Tile Tile, int Facing)? _stood;
    private IReadOnlyList<MapObjectRecord> _seen = Array.Empty<MapObjectRecord>();
    private IPointOfInterest? _point;
    private IReadOnlyList<Stretch> _way = Array.Empty<Stretch>();

    // Whether one step is left: a map that changes during it is the goal's (a connection's tile is on the next map).
    private bool _lastStep;

    // In the order they are asked about a frame both could explain.
    private IReadOnlyList<Takeover> _takeovers = Array.Empty<Takeover>();

    private Takeover? _hadTheCharacter;

    public Walking(IPad pad, WayOfMap ways, Func<IReadOnlyList<Takeover>> takeovers, ISpeech speech, string language)
    {
        _makeTakeovers = takeovers;
        _pad = pad;
        _ways = ways;
        _speech = speech;
        _language = language;
    }

    /// <summary>Whether a walk holds the D-pad: once it has gone through its goal, there is nothing left to stop.</summary>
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
        _stood = null;
        _point = null;
        _way = Array.Empty<Stretch>();
        _seen = Array.Empty<MapObjectRecord>();
        _lastStep = false;
        _takeovers = _makeTakeovers();
        _hadTheCharacter = null;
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

        return view is { Busy: false } ? Free(view) : Taken(view);
    }

    private bool Taken(OverworldView? view)
    {
        foreach (var takeover in _takeovers)
        {
            // The ones after it aren't asked, or they would count the frame as theirs.
            if (takeover.OnTaken(view) is { } frame)
            {
                _hadTheCharacter = takeover;
                return ObeyUnlessThePlayerStopsIt(frame, view);
            }
        }

        // A battle, an event, another screen: nothing the walk set off.
        End();
        return true;
    }

    private bool Free(OverworldView view)
    {
        // Before the player's direction: what gave the character back may end the walk in silence with one already held.
        var returned = _hadTheCharacter?.OnGivenBack(view);
        _hadTheCharacter = null;
        if (returned is not { } frame)
        {
            return GoOn(view);
        }

        var spoken = Obey(frame, view);
        return _phase == Phase.Going ? GoOn(view) && spoken : spoken;
    }

    private bool GoOn(OverworldView view)
    {
        // Another map, or a save state loaded: the walk was of somewhere else. A connection's goal is on the next map.
        if (view.Map != _map || view.Player.StepsFrom(_location) > 1)
        {
            var arrived = view.Map != _map && _lastStep;
            End();
            return !arrived || Say(MessageId.Arrived, interrupt: false);
        }

        _location = view.Player;
        var asked = AskAll(each => each.OnFree(view));
        if (asked is { Action: WalkAction.Unreadable })
        {
            return Unreadable();
        }

        return _pad.PlayerHoldsDirection ? StopForThePlayer() : Go(view, asked);
    }

    // All, though the first answer is the one that counts: each keeps what it expects, or lets it go, by being asked.
    private WalkFrame? AskAll(Func<Takeover, WalkFrame?> question)
    {
        WalkFrame? first = null;
        foreach (var takeover in _takeovers)
        {
            var answer = question(takeover);
            first ??= answer;
        }

        return first;
    }

    // What is said, memory that can't be read and having gone through the goal come before a direction of the player's, which
    // comes before the rest.
    private bool ObeyUnlessThePlayerStopsIt(WalkFrame frame, OverworldView? view)
    {
        if (frame.Action is WalkAction.Unreadable or WalkAction.GoThrough || !_pad.PlayerHoldsDirection)
        {
            return Obey(frame, view);
        }

        var spoken = Announce(frame);
        return StopForThePlayer() && spoken;
    }

    private bool Obey(WalkFrame frame, OverworldView? view)
    {
        var spoken = Announce(frame);
        switch (frame.Action)
        {
            case WalkAction.HoldNothing:
                _pad.Hold(null);
                break;
            case WalkAction.PressA:
                _pad.HoldA();
                break;
            case WalkAction.Carried:
                _location = view?.Player ?? _location;
                _pad.Hold(null);
                break;
            case WalkAction.LookAgain:
                _point = null;
                break;
            case WalkAction.GoThrough:
                _phase = Phase.Passing;
                _pad.Release();
                break;
            case WalkAction.End:
                End();
                break;
            case WalkAction.Unreadable:
                spoken &= Unreadable();
                break;
        }

        return spoken;
    }

    private bool Announce(WalkFrame frame) => frame.Says is not { } text || _speech.Speak(text, interrupt: false);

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

    // The map changes some frames after the push, or the character is given back on the same one: the goal was shut.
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

    private bool Go(OverworldView view, WalkFrame? asked)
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
        var moved = _stood != (player.Tile, player.Facing);
        _still = moved || _point is null ? 0 : _still + 1;
        _sinceStep = _stood?.Tile == player.Tile ? _sinceStep + 1 : 0;
        _stood = (player.Tile, player.Facing);

        if (asked is { } frame)
        {
            var spoken = Obey(frame, view);
            if (frame.Action != WalkAction.LookAgain)
            {
                return _phase != Phase.Going || _still < MostStillFrames ? spoken : NoWay() && spoken;
            }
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

            if (!_ways.TryFind(view, player.Tile, _point, _cells, out var found))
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

        return Push(view, player, _point);
    }

    private bool Push(OverworldView view, MapObjectRecord player, IPointOfInterest point)
    {
        Heading heading;
        var kind = MoveKind.Step;
        bool through;
        if (_way.Count > 0)
        {
            if (IsAtEnd(point, _way, player.Facing))
            {
                return Arrive();
            }

            _lastStep = OneStepLeft(_way);
            through = _lastStep && point.WalkEnd == WalkEnd.Through;
            heading = _way[0].Heading;
            kind = _way[0].Kind;
        }
        else
        {
            Heading? push = null;
            if (!EndsFacing(point) && !_ways.TryReadWarpPush(view, player.Tile, _cells, out push))
            {
                return Unreadable();
            }

            if (push is not { } leaving)
            {
                return Arrive();
            }

            _lastStep = true;
            through = true;
            heading = leaving;
        }

        var instead = AskAll(each => each.OnPush(new WalkPush(player.Tile, player.Facing, heading, kind, through)));
        if (point.WalkEnd == WalkEnd.FacingFromRest && _lastStep && _sinceStep < TurnRestFrames)
        {
            _pad.Hold(null);
            return true;
        }

        if (_still >= MostStillFrames)
        {
            return NoWay();
        }

        if (instead is { } frame)
        {
            return Obey(frame, view);
        }

        return HoldTowards(heading, view, point);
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
