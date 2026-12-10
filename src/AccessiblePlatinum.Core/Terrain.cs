using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The walls and water of the map matrix the player is on: which steps the ground allows. Each cell's
/// land is read once, and only when a step reaches it.
/// </summary>
internal sealed class Terrain
{
    // A tile (include/constants/field/map.h): bit 15 stops the walker, the low byte is its behaviour.
    private const ushort BlockedBit = 0x8000;
    private const int BehaviourMask = 0xFF;

    // A cell of the matrix with no land.
    private const int NoLand = 0xFFFF;

    // Behaviours (include/constants/field/map_tile_behaviors.h, src/map_tile_behavior.c; commit 79f40c4).
    // Water is the surfable ones, except the bridge over it, which is walked on (plan core/st-43, D3).
    private static readonly HashSet<int> Water = new() { 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x19, 0x22, 0x2A, 0x50, 0x51, 0x52, 0x53 };
    private const int FirstLedge = 0x38;
    private const int LastLedge = 0x3B;
    private const int FirstBikeBridge = 0x76;
    private const int LastBikeBridge = 0x7D;
    private const int Counter = 0x80;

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
    private readonly Dictionary<int, ushort[]?> _cells = new();

    private Terrain(OverworldView view, IRom rom, int file, int width, int height)
    {
        _view = view;
        _rom = rom;
        _file = file;
        _width = width;
        _height = height;
    }

    /// <summary>True once a cell's land couldn't be read: what the terrain answered after it isn't to be trusted.</summary>
    public bool Unreadable { get; private set; }

    /// <summary>Null when the map matrix can't be read.</summary>
    public static Terrain? Of(OverworldView view, IRom rom, int landDataFile) =>
        view.ReadMatrixSize() is { } size ? new Terrain(view, rom, landDataFile, size.Width, size.Height) : null;

    /// <summary>Whether the ground lets a step leave `from` in a heading.</summary>
    public bool Allows(Tile from, Heading heading)
    {
        if (Read(from.Step(heading)) is not { } to || (to & BlockedBit) != 0)
        {
            return false;
        }

        var behaviour = to & BehaviourMask;
        if (Water.Contains(behaviour)
            || (behaviour >= FirstLedge && behaviour <= LastLedge)
            || (behaviour >= FirstBikeBridge && behaviour <= LastBikeBridge)
            || Blocking[heading.Opposite()].Contains(behaviour))
        {
            return false;
        }

        return Read(from) is not { } left || !Blocking[heading].Contains(left & BehaviourMask);
    }

    public bool IsCounter(Tile tile) => Read(tile) is { } found && (found & BehaviourMask) == Counter;

    // Null outside the matrix, in a cell with no land, and when the land can't be read.
    private ushort? Read(Tile tile)
    {
        var cellX = tile.X / LandData.TilesPerSide;
        var cellZ = tile.Z / LandData.TilesPerSide;
        if (tile.X < 0 || tile.Z < 0 || cellX >= _width || cellZ >= _height)
        {
            return null;
        }

        var cell = (cellZ * _width) + cellX;
        if (!_cells.TryGetValue(cell, out var tiles))
        {
            var land = _view.ReadLand(cellX, cellZ);
            tiles = land is null or NoLand ? null : LandData.Read(_rom, _file, land.Value);
            Unreadable |= land is null || (land != NoLand && tiles is null);
            _cells[cell] = tiles;
        }

        return tiles?[((tile.Z % LandData.TilesPerSide) * LandData.TilesPerSide) + (tile.X % LandData.TilesPerSide)];
    }
}
