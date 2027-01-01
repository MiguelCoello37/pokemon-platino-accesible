using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The three rooms of Iron Island's cave with a lift, as the game keeps them: the heights of the ground, where the lift is
/// in the saved game, and what stepping on it does, with the frames of the trace (docs/implementation/iron-island-lifts.md).
/// The rooms are made up: the lift's six tiles, one corridor to each door and, beside the lift, the floor of the other
/// part, where only the height stops a step (decision 0003). Which steps the heights allow is said here by a rule of the
/// suite's own, so a wrong one in the core doesn't hide.
/// </summary>
public sealed class IronIslandGame : IWalkingGym
{
    public const int LowHeight = 16;
    public const int HighHeight = 144;

    private const int FeaturesId = 7;
    private const int MostDifference = 20;

    // Counted from the frame the character takes the lift's tile; the location is 2 frames behind.
    private const int TaskOnFoot = 15;
    private const int TaskOnBikeAtFullSpeed = 3;
    private const int TaskOnBikeSlower = 5;
    private const int FramesPerUnit = 2;
    private const int TaskFrames = 262;

    // The lift's own tiles; the other chars are the floor of the parts around it.
    private const char LiftTile = 'L';

    private static readonly IReadOnlyDictionary<char, int> Heights = new Dictionary<char, int>
    {
        [LiftTile] = LowHeight,
        ['l'] = LowHeight,
        ['h'] = 128,
        ['s'] = 136,
        ['u'] = HighHeight,
    };

    private static readonly IReadOnlyDictionary<char, ushort> Terrain = Heights.Keys.ToDictionary(each => each, _ => (ushort)0);

    private static readonly IReadOnlyDictionary<string, Room> Rooms = new[]
    {
        new Room("B3F", 294, 2, (8, 11), (9, 11),
            Corridor((9, 10), (9, 9), 'u'), Corridor((9, 8), (9, 8), 's'), Corridor((9, 7), (9, 5), 'h'),
            Corridor((3, 5), (8, 5), 'h'), Corridor((2, 5), (2, 5), 'D'),
            Corridor((9, 13), (9, 15), 'l'), Corridor((10, 15), (13, 15), 'l'), Corridor((14, 15), (14, 15), 'M')),
        new Room("B1F's right room", 291, 0, (10, 23), (11, 23),
            Corridor((11, 25), (11, 26), 'l'), Corridor((7, 26), (10, 26), 'l'), Corridor((6, 26), (6, 26), 'M')),
        new Room("B2F's left room", 293, 1, (18, 44), (19, 44),
            Corridor((19, 46), (19, 48), 'l'), Corridor((15, 48), (18, 48), 'l'), Corridor((14, 48), (14, 48), 'M')),
    }.ToDictionary(each => each.Name);

    private readonly PlacesGame _places;
    private readonly SaveData _save;
    private readonly DrawnMap _drawn;
    private readonly WalkingGame _walking;
    private Room _room = Rooms["B3F"];
    private (int X, int Z) _stoodOn;
    private bool _up;
    private int _frame = -1;
    private int _taskStarts;

    public IronIslandGame(PlacesGame places, SaveData save, DrawnMap drawn, WalkingGame walking)
    {
        _places = places;
        _save = save;
        _drawn = drawn;
        _walking = walking;
    }

    /// <summary>The character is on the lift and its ride hasn't ended.</summary>
    public bool Riding => _frame >= 0;

    /// <summary>The game has taken the character.</summary>
    public bool Moving => Riding && _frame >= _taskStarts;

    /// <summary>Stepping on the lift does nothing: something else may take the character there.</summary>
    public bool LiftStandsStill { get; set; }

    bool IWalkingGym.Hitting => false;

    void IWalkingGym.Tick()
    {
    }

    bool IWalkingGym.TryHit(int x, int z, Heading heading) => false;

    // Past the drawing and at a door, the drawn map decides.
    bool? IWalkingGym.CanStep((int X, int Z) from, (int X, int Z) to)
    {
        if (_places.Map != _room.Map)
        {
            return null;
        }

        if (Riding)
        {
            return false;
        }

        if (HeightFor(to, _places.PlayerHeight) is not { } there)
        {
            return null;
        }

        return Math.Abs(there - _places.PlayerHeight) < MostDifference;
    }

    /// <summary>The player is in a room, in its low or high part, with the lift in that part.</summary>
    public void Show(string room, bool high, int x, int z)
    {
        _room = Rooms[room];
        _walking.Gym = this;
        _frame = -1;
        _stoodOn = (x, z);
        _up = high;
        WriteLift();

        // The ground of the tile the player stands on, of the two a lift that is up gives its own.
        var tile = _room.Drawing.Split('\n')[z][x];
        _places.PlayerHeight = tile == LiftTile && high ? HighHeight : Heights[tile];
        _places.PlayerObject = (x, z);
        Draw(_room.Drawing);
    }

    /// <summary>A bookshelf stands on a tile of the room shown: what the player faces from rest to examine.</summary>
    public void PutABookshelf(int x, int z)
    {
        var rows = _room.Drawing.Split('\n');
        rows[z] = rows[z].Remove(x, 1).Insert(x, "b");
        Draw(string.Join("\n", rows));
    }

    private void Draw(string drawing) =>
        _drawn.Show(drawing, _room.Map, (0, 0), (0, 0), Terrain, heights: Heights, standing: _places.PlayerObject);

    /// <summary>The saved game has the lift down or up, wherever the player is.</summary>
    public void LeaveTheLift(bool up)
    {
        _up = up;
        WriteLift();
    }

    /// <summary>The saved game keeps another map's features.</summary>
    public void KeepOtherFeatures() => _save.SetMapFeatures(FeaturesId + 1, Buffer(_up ? 1 : 0, _room.Lift));

    /// <summary>The saved game keeps another lift's features.</summary>
    public void KeepAnotherLift() => _save.SetMapFeatures(FeaturesId, Buffer(_up ? 1 : 0, _room.Lift + 1));

    /// <summary>The saved game says the lift is somewhere it can't be.</summary>
    public void KeepAnImpossiblePlace() => _save.SetMapFeatures(FeaturesId, Buffer(2, _room.Lift));

    void IWalkingGym.FramePassed()
    {
        if (_places.Map != _room.Map)
        {
            return;
        }

        var stands = _places.PlayerObject;
        if (!Riding)
        {
            if (stands != _stoodOn)
            {
                _places.PlayerHeight = HeightFor(stands, _places.PlayerHeight) ?? _places.PlayerHeight;
                if (stands == _room.RiddenFrom && !LiftStandsStill)
                {
                    _frame = 0;
                    _taskStarts = _places.AvatarState != RiddenBike.Riding ? TaskOnFoot
                        : _places.BikeSpeed >= 3 ? TaskOnBikeAtFullSpeed : TaskOnBikeSlower;
                }
            }

            _stoodOn = stands;
            return;
        }

        Ride();
    }

    private void Ride()
    {
        _frame++;
        var frame = _frame - _taskStarts;
        if (frame == 0)
        {
            _places.Busy = true;
            _places.BikeSpeed = 0;
        }
        else if (frame == 1)
        {
            _up = !_up;
            WriteLift();
        }
        else if (frame > 1)
        {
            var (start, end) = _up ? (LowHeight, HighHeight) : (HighHeight, LowHeight);
            var moved = Math.Min(Math.Abs(end - start), (frame - 1) / FramesPerUnit);
            _places.PlayerHeight = start + (Math.Sign(end - start) * moved);
        }

        if (frame == TaskFrames)
        {
            _places.Busy = false;
            _frame = -1;
        }
    }

    // Of a tile's own height and the one the lift that is up gives its six, the nearest to the walker's.
    private int? HeightFor((int X, int Z) tile, int walker)
    {
        if (_drawn.At(tile.X, tile.Z) is not { } drawn || !Heights.TryGetValue(drawn, out var own))
        {
            return null;
        }

        return _up && drawn == LiftTile && Math.Abs(HighHeight - walker) < Math.Abs(own - walker) ? HighHeight : own;
    }

    private void WriteLift() => _save.SetMapFeatures(FeaturesId, Buffer(_up ? 1 : 0, _room.Lift));

    // Where the lift is, which it is, whether it is unused and its kind.
    private static byte[] Buffer(int where, int lift) =>
        new[] { (ushort)where, (ushort)lift }.SelectMany(BitConverter.GetBytes)
            .Concat(BitConverter.GetBytes(1)).Concat(BitConverter.GetBytes(0)).ToArray();

    private static IEnumerable<((int X, int Z) Tile, char Char)> Corridor((int X, int Z) one, (int X, int Z) other, char tile) =>
        from x in Enumerable.Range(Math.Min(one.X, other.X), Math.Abs(other.X - one.X) + 1)
        from z in Enumerable.Range(Math.Min(one.Z, other.Z), Math.Abs(other.Z - one.Z) + 1)
        select ((x, z), tile);

    private sealed class Room
    {
        public Room(string name, int map, int lift, (int X, int Z) first, (int X, int Z) riddenFrom,
            params IEnumerable<((int X, int Z) Tile, char Char)>[] corridors)
        {
            Name = name;
            Map = map;
            Lift = lift;
            RiddenFrom = riddenFrom;
            Drawing = Draw(first, corridors.SelectMany(each => each));
        }

        public string Name { get; }

        public int Map { get; }

        public int Lift { get; }

        public (int X, int Z) RiddenFrom { get; }

        public string Drawing { get; }

        // The cliff's floor, north of the lift and at its sides, is at the high part's height, as in the game.
        private static string Draw((int X, int Z) lift, IEnumerable<((int X, int Z) Tile, char Char)> corridors)
        {
            var (x, z) = lift;
            var tiles = new Dictionary<(int X, int Z), char>();
            foreach (var (tile, floor) in Corridor((x, z - 1), (x + 2, z - 1), 'u')
                .Concat(Corridor((x - 1, z), (x - 1, z + 1), 'u'))
                .Concat(Corridor((x + 3, z), (x + 3, z + 1), 'u'))
                .Concat(Corridor((x, z), (x + 2, z + 1), LiftTile))
                .Concat(corridors))
            {
                tiles[tile] = floor;
            }

            var width = tiles.Keys.Max(each => each.X) + 1;
            return string.Join("\n", Enumerable.Range(0, tiles.Keys.Max(each => each.Z) + 1)
                .Select(row => new string(Enumerable.Range(0, width).Select(column => tiles.GetValueOrDefault((column, row), '#')).ToArray())));
        }
    }
}
