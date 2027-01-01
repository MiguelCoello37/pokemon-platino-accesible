using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Where a walker is: its tile, where a bridge crosses it whether up on the bridge or underneath, on a ground that
/// minds heights the height (0 where the height decides nothing), whether it is on the water, surfing, and where each gym
/// lift is, a bit each (0 where there are none). `Cleared` is the tile in front of the walker whose obstacle a way has
/// just removed, null everywhere else.
/// </summary>
internal readonly record struct Spot(Tile Tile, bool OnBridge, int Height = 0, bool OnWater = false, uint Lifts = 0, Tile? Cleared = null);

/// <summary>The tiles of each cell of the map matrix read so far, by cell, null where it has no land; and its heights.</summary>
internal sealed class LandCells : Dictionary<int, ushort[]?>
{
    /// <summary>The heights of the cells whose heights were asked for, by cell.</summary>
    public Dictionary<int, LandHeights?> Heights { get; } = new();
}

/// <summary>
/// The walls, water and bridges of the map matrix the player is on: which steps the ground allows. Each cell's
/// land is read once, and only when a step reaches it.
/// </summary>
internal sealed class Terrain : IGround
{
    // A tile (include/constants/field/map.h): bit 15 stops the walker, the low byte is its behaviour.
    private const ushort BlockedBit = 0x8000;
    private const int BehaviourMask = 0xFF;

    /// <summary>The change of height the game turns back a step at (TerrainCollisionManager_WillPlayerCollide, GetVerticalDirection).</summary>
    public const int TooHigh = 20;

    // A cell of the matrix with no land.
    private const int NoLand = 0xFFFF;

    // Behaviours (include/constants/field/map_tile_behaviors.h, src/map_tile_behavior.c; commit 79f40c4).
    // Water is the surfable ones, except the bridge over it, which is walked on (plan core/st-43, D3), and the waterfall,
    // a wall for everyone (plan core/st-83, section 2).
    private static readonly HashSet<int> SurfableWater = new() { 0x10, 0x11, 0x12, 0x14, 0x15, 0x19, 0x22, 0x2A, 0x50, 0x51, 0x52, 0x53 };
    private const int Waterfall = 0x13;
    private const int FirstLedge = 0x38;
    private const int LastLedge = 0x3B;

    // TILE_BEHAVIOR_JUMP_EAST, _WEST, _NORTH and _SOUTH: the ledge each heading jumps.
    private static readonly Dictionary<Heading, int> LedgeOf = new()
    {
        [Heading.Right] = 0x38,
        [Heading.Left] = 0x39,
        [Heading.Up] = 0x3A,
        [Heading.Down] = 0x3B,
    };

    // A bridge's end takes the walker up on it, and the tiles after it keep them there until they step off
    // (src/map_object_move.c, MapObject_DetermineElevatedBridgeStatus).
    private const int BridgeEnd = 0x70;
    private const int FirstBridge = 0x71;
    private const int LastBridge = 0x7D;
    private static readonly HashSet<int> BridgesOverWater = new() { 0x73, 0x78, 0x7C };
    private const int Counter = 0x80;
    private const int Ice = 0x20;

    // How far ahead of a tile's centre the game looks to tell a slope, in units of 16 a tile (PlayerAvatar_TileMove_Ice,
    // src/player_move.c): the centres of two tiles don't tell it (plan core/st-97, section 1).
    private const int SlopeReach = 4;

    // Warps that lead out only when pushed one way from their tile: entrances, warp tiles and stairs. North entrances,
    // escalators and warp panels lead out on being stepped on (src/overlay005/field_control.c,
    // Field_CheckMapTransition and Field_CheckTransition).
    private static readonly Dictionary<int, Heading> WarpPushes = new()
    {
        [0x5E] = Heading.Right,
        [0x5F] = Heading.Left,
        [0x62] = Heading.Right,
        [0x63] = Heading.Left,
        [0x65] = Heading.Down,
        [0x6C] = Heading.Right,
        [0x6D] = Heading.Left,
        [0x6F] = Heading.Down,
    };

    // The behaviours a step can't cross in a heading, whether it leaves their tile that way or enters it
    // from there (src/map_object_move.c, sub_02064004).
    private static readonly Dictionary<Heading, int[]> Blocking = new()
    {
        [Heading.Right] = new[] { 0x30, 0x34, 0x36, 0x4A },
        [Heading.Left] = new[] { 0x31, 0x35, 0x37, 0x4A },
        [Heading.Up] = new[] { 0x32, 0x34, 0x35, 0x49 },
        [Heading.Down] = new[] { 0x33, 0x36, 0x37, 0x49 },
    };

    private readonly OverworldView _view;
    private readonly IRom _rom;
    private readonly int _file;
    private readonly int _width;
    private readonly int _height;
    private readonly LandCells _cells;
    private readonly bool _onBike;
    private IReadOnlyList<ushort>? _cellMaps;

    private Terrain(OverworldView view, IRom rom, int file, int width, int height, LandCells cells, bool onBike)
    {
        _onBike = onBike;
        _cells = cells;
        _view = view;
        _rom = rom;
        _file = file;
        _width = width;
        _height = height;
    }

    /// <summary>True once a cell's land couldn't be read: what the terrain answered after it isn't to be trusted.</summary>
    public bool Unreadable { get; private set; }

    /// <summary>Null when the map matrix can't be read. `cells` keeps the land read, for another frame of the same map.</summary>
    public static Terrain? Of(OverworldView view, IRom rom, int landDataFile, LandCells cells, bool onBike = false) =>
        view.ReadMatrixSize() is { } size ? new Terrain(view, rom, landDataFile, size.Width, size.Height, cells, onBike) : null;

    /// <summary>The direction the warp on a tile has to be pushed in to lead out; null where there is none.</summary>
    public Heading? WarpPush(Tile tile) =>
        Read(tile) is { } found && WarpPushes.TryGetValue(found & BehaviourMask, out var heading) ? heading : null;

    // The height decides nothing on the terrain alone.
    public Spot Start(Tile tile, bool onBridge, int height) => new(tile, onBridge);

    public bool AtGoalsLevel(Spot spot) => true;

    public bool CanEnd(Spot from, Heading heading) => KeepsLevel(from, from.Tile.Step(heading));

    /// <summary>The behaviour of a tile; null outside the map and where it can't be read.</summary>
    public int? BehaviourAt(Tile tile) => Read(tile) is { } found ? found & BehaviourMask : null;

    public bool IsIce(Tile tile) => BehaviourAt(tile) == Ice;

    /// <summary>Whether a slide over a tile in a heading goes up, 1, down, -1, or neither, 0.</summary>
    public int SlopeTowards(Tile tile, Heading heading)
    {
        var ahead = default(Tile).Step(heading, SlopeReach);
        var (here, there) = (HeightsAt(tile), HeightsAt(tile, ahead.X, ahead.Z));
        return here.Count == 0 || there.Count == 0 ? 0 : System.Math.Sign(there[0] - here[0]);
    }

    /// <summary>
    /// The ground's own heights at the centre of a tile, or so many units from it; none where it has none, and where they can't be read.
    /// </summary>
    public IReadOnlyList<int> HeightsAt(Tile tile, int fromCentreX = 0, int fromCentreZ = 0)
    {
        if (Read(tile) is null)
        {
            return System.Array.Empty<int>();
        }

        var (cellX, cellZ) = CellOf(tile);
        var cell = (cellZ * _width) + cellX;
        if (!_cells.Heights.TryGetValue(cell, out var heights))
        {
            heights = _view.ReadLand(cellX, cellZ) is { } land ? LandHeights.Read(_rom, _file, land) : null;
            Unreadable |= heights is null;
            _cells.Heights[cell] = heights;
        }

        return heights?.At(tile.X % LandData.TilesPerSide, tile.Z % LandData.TilesPerSide, fromCentreX, fromCentreZ) ?? (IReadOnlyList<int>)System.Array.Empty<int>();
    }

    /// <summary>Where a step in a heading takes the walker; null when the ground doesn't let them take it.</summary>
    public Spot? Step(Spot from, Heading heading)
    {
        var tile = from.Tile.Step(heading);
        if (Read(tile) is not { } to || (to & BlockedBit) != 0 || !KeepsLevel(from, tile))
        {
            return null;
        }

        var behaviour = to & BehaviourMask;
        var onBridge = IsOnBridge(from, behaviour);
        if (SurfableWater.Contains(behaviour)
            || behaviour == Waterfall
            || (behaviour >= FirstLedge && behaviour <= LastLedge)
            || StopsBike(from, heading)
            // On foot a bike bridge is only passed under, and under a bridge over water there is water.
            || (!_onBike && onBridge && BikeTiles.IsBikeBridge(behaviour))
            || (!onBridge && BridgesOverWater.Contains(behaviour))
            || IsOneWay(from.Tile, behaviour, heading))
        {
            return null;
        }

        return new Spot(tile, onBridge);
    }

    /// <summary>Whether the walker is on the bike and the next tile in a heading is one it can't be ridden onto.</summary>
    public bool StopsBike(Spot from, Heading heading) =>
        _onBike && BehaviourAt(from.Tile.Step(heading)) is { } behaviour && BikeTiles.Blocks(behaviour, IsOnBridge(from, behaviour), heading);

    /// <summary>
    /// Where a step onto water, or under a bridge over it, takes a surfing walker, with the terrain's walls and one-way
    /// tiles; null when the next tile has no water to float on. The height is the caller's to set.
    /// </summary>
    public Spot? Float(Spot from, Heading heading)
    {
        var tile = from.Tile.Step(heading);
        return Read(tile) is { } to && (to & BlockedBit) == 0 && IsWater(tile) && KeepsLevel(from, tile)
            && !IsOneWay(from.Tile, to & BehaviourMask, heading)
            ? new Spot(tile, false, OnWater: true)
            : null;
    }

    /// <summary>Whether a tile has water to surf on: the surfable water, and what flows under a bridge over it.</summary>
    public bool IsWater(Tile tile) =>
        BehaviourAt(tile) is { } behaviour && (SurfableWater.Contains(behaviour) || BridgesOverWater.Contains(behaviour));

    /// <summary>The map the cell of a tile belongs to; null outside the matrix and when it can't be read.</summary>
    public uint? MapOf(Tile tile)
    {
        var (cellX, cellZ) = CellOf(tile);
        if (tile.X < 0 || tile.Z < 0 || cellX >= _width || cellZ >= _height)
        {
            return null;
        }

        _cellMaps ??= _view.ReadCellMaps();
        Unreadable |= _cellMaps is null;
        return _cellMaps?[(cellZ * _width) + cellX];
    }

    /// <summary>
    /// Where a jump in a heading lands the walker; null when the next tile isn't the ledge of that heading, or the
    /// landing isn't somewhere a step could enter from the ledge. The game jumps whatever else the ledge's tile has and
    /// never looks at the landing (src/player_move.c, PlayerAvatar_WillJump); the way only takes a landing the
    /// player can follow (plan core/st-44, D2). Not up on a bridge, and never onto one.
    /// </summary>
    public Spot? Jump(Spot from, Heading heading)
    {
        var ledge = from.Tile.Step(heading);
        if (from.OnBridge || Read(ledge) is not { } found || (found & BehaviourMask) != LedgeOf[heading])
        {
            return null;
        }

        var landing = Step(new Spot(ledge, false), heading);
        return landing is { OnBridge: false } ? landing : null;
    }

    /// <summary>
    /// Whether the next tile is at the walker's height: up on a bridge they only go along it or to an end,
    /// and from underneath they never go up through an end.
    /// </summary>
    public bool KeepsLevel(Spot from, Tile next)
    {
        if (Read(from.Tile) is not { } left || !IsBridge(left & BehaviourMask) || Read(next) is not { } to)
        {
            return true;
        }

        var behaviour = to & BehaviourMask;
        return from.OnBridge ? behaviour == BridgeEnd || IsBridge(behaviour) : behaviour != BridgeEnd;
    }

    /// <summary>
    /// The tiles of the map's own cells whose behaviour is one of these, with it. A cell belongs to a map when its header
    /// says so, and an outdoor matrix holds several (plan core/st-40, D4). Null when a cell can't be read.
    /// </summary>
    public IReadOnlyList<(Tile Tile, int Behaviour)>? TilesOf(uint map, IReadOnlyCollection<int> behaviours)
    {
        if (_view.ReadCellMaps() is not { } owners)
        {
            return null;
        }

        var found = new List<(Tile, int)>();
        for (var cell = 0; cell < owners.Count; cell++)
        {
            if (owners[cell] != map)
            {
                continue;
            }

            var cellX = cell % _width;
            var cellZ = cell / _width;
            if (Cell(cellX, cellZ) is not { } tiles)
            {
                if (Unreadable)
                {
                    return null;
                }

                continue;
            }

            for (var i = 0; i < tiles.Length; i++)
            {
                var behaviour = tiles[i] & BehaviourMask;
                if (behaviours.Contains(behaviour))
                {
                    found.Add((new Tile((cellX * LandData.TilesPerSide) + (i % LandData.TilesPerSide), (cellZ * LandData.TilesPerSide) + (i / LandData.TilesPerSide)), behaviour));
                }
            }
        }

        return found;
    }

    public bool IsCounter(Tile tile) => Read(tile) is { } found && (found & BehaviourMask) == Counter;

    // Whether a one-way tile stops a step in this heading: the one left, or the one entered.
    private bool IsOneWay(Tile from, int entered, Heading heading) =>
        Blocking[heading.Opposite()].Contains(entered)
        || (Read(from) is { } left && Blocking[heading].Contains(left & BehaviourMask));

    // An end takes the walker up, and the bridge's tiles keep them there.
    private static bool IsOnBridge(Spot from, int entered) => entered == BridgeEnd || (from.OnBridge && IsBridge(entered));

    private static bool IsBridge(int behaviour) => behaviour >= FirstBridge && behaviour <= LastBridge;

    private static (int X, int Z) CellOf(Tile tile) => (tile.X / LandData.TilesPerSide, tile.Z / LandData.TilesPerSide);

    // Null outside the matrix, in a cell with no land, and when the land can't be read.
    private ushort? Read(Tile tile)
    {
        var (cellX, cellZ) = CellOf(tile);
        if (tile.X < 0 || tile.Z < 0 || cellX >= _width || cellZ >= _height)
        {
            return null;
        }

        return Cell(cellX, cellZ)?[((tile.Z % LandData.TilesPerSide) * LandData.TilesPerSide) + (tile.X % LandData.TilesPerSide)];
    }

    // The tiles of a cell, read once; null in a cell with no land and when it can't be read.
    private ushort[]? Cell(int cellX, int cellZ)
    {
        var cell = (cellZ * _width) + cellX;
        if (!_cells.TryGetValue(cell, out var tiles))
        {
            var land = _view.ReadLand(cellX, cellZ);
            tiles = land is null or NoLand ? null : LandData.Read(_rom, _file, land.Value);
            Unreadable |= land is null || (land != NoLand && tiles is null);
            _cells[cell] = tiles;
        }

        return tiles;
    }
}
