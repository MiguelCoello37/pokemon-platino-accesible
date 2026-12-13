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
    private readonly ISpeech _speech;
    private readonly string _language;

    private Phase _phase;
    private PointKey _key;
    private Func<OverworldView, IReadOnlyList<IPointOfInterest>?> _points = _ => null;
    private Dictionary<int, ushort[]?> _cells = new();
    private uint _map;
    private Tile _location;
    private Tile _tile;
    private int _facing;
    private int _still;
    private IReadOnlyList<MapObjectRecord> _seen = Array.Empty<MapObjectRecord>();
    private IPointOfInterest? _point;
    private IReadOnlyList<Stretch> _way = Array.Empty<Stretch>();

    // Whether the next push takes the character to the goal: into its door, out of its warp or across its connection.
    private bool _lastPush;

    public Walking(IMemory memory, AddressTable addresses, IPad pad, WayOfMap ways, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _pad = pad;
        _ways = ways;
        _speech = speech;
        _language = language;
    }

    public bool UnderWay => _phase is Phase.Going or Phase.Passing;

    /// <summary>Walks to the point with this key from the next frame on, among the points `points` reads each time.</summary>
    public void Start(PointKey key, Func<OverworldView, IReadOnlyList<IPointOfInterest>?> points, OverworldView view)
    {
        // The pad may still be held empty by a walk the player has just stopped.
        _pad.Release();
        _phase = Phase.Going;
        _key = key;
        _points = points;
        _cells = new Dictionary<int, ushort[]?>();
        _map = view.Map;
        _location = view.Player;
        _still = 0;
        _point = null;
        _seen = Array.Empty<MapObjectRecord>();
        _lastPush = false;
    }

    /// <summary>The player stops the walk where the character is, interrupting. False when it couldn't be spoken.</summary>
    public bool Stop()
    {
        End();
        return Say(MessageId.Stopped, interrupt: true);
    }

    /// <summary>One frame of the walk (plan core/st-63, section 2). False when something couldn't be spoken.</summary>
    public bool AfterFrame()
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

        if (!Overworld.TryRead(_memory, _addresses, out var view))
        {
            return Unreadable();
        }

        if (_phase == Phase.Passing)
        {
            return Pass(view);
        }

        if (view is null || view.Busy)
        {
            if (_lastPush)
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

        // Another map, or a save state loaded: the walk was of somewhere else. A connection's goal is on the next map.
        if (view.Map != _map || view.Player.StepsFrom(_location) > 1)
        {
            var arrived = view.Map != _map && _lastPush;
            End();
            return !arrived || Say(MessageId.Arrived, interrupt: false);
        }

        _location = view.Player;
        if (_pad.PlayerHoldsDirection)
        {
            _phase = Phase.LettingGo;
            _pad.Hold(null);
            return Say(MessageId.Stopped, interrupt: true);
        }

        return Go(view);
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

        if (objects.Where(each => each.InUse && each.LocalId == MapObjects.PlayerLocalId).Cast<MapObjectRecord?>().FirstOrDefault() is not { } player)
        {
            return Unreadable();
        }

        // The player's object takes the tile it goes to as the step starts; the location follows (plan core/st-63, section 1).
        var moved = player.Tile != _tile || player.Facing != _facing;
        _still = moved || _point is null ? 0 : _still + 1;
        _tile = player.Tile;
        _facing = player.Facing;

        var others = objects.Where(each => each.LocalId != MapObjects.PlayerLocalId).ToList();
        if (_point is null || moved || !Same(others, _seen))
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

            if (!_ways.TryFind(view, _tile, _point, _cells, out var way))
            {
                return Unreadable();
            }

            if (way is null)
            {
                return NoWay();
            }

            _way = way;
        }

        return Push(view, _point);
    }

    // What the pad holds for the way as it is now, or the end of the walk.
    private bool Push(OverworldView view, IPointOfInterest point)
    {
        var oneStepLeft = _way.Count == 1 && _way[0].Steps == 1;
        Heading heading;
        if (point.Faced)
        {
            if (_way.Count == 0 || (oneStepLeft && _facing == _way[0].Heading.Facing()))
            {
                return Arrive();
            }

            _lastPush = false;
            heading = _way[0].Heading;
        }
        else if (_way.Count == 0)
        {
            if (!_ways.TryReadWarpPush(view, _tile, _cells, out var push))
            {
                return Unreadable();
            }

            if (push is not { } leaving)
            {
                return Arrive();
            }

            _lastPush = true;
            heading = leaving;
        }
        else
        {
            _lastPush = oneStepLeft;
            heading = _way[0].Heading;
        }

        if (_still >= MostStillFrames)
        {
            return NoWay();
        }

        _pad.Hold(heading);
        return true;
    }

    // Only what makes the way another one: who stands where. The way someone looks doesn't.
    private static bool Same(IReadOnlyList<MapObjectRecord> now, IReadOnlyList<MapObjectRecord> before) =>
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
