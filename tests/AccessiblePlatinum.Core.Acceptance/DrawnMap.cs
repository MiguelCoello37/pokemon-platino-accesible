using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A map drawn one tile per character (tests/features/ways.feature): its doors, its people and things,
/// and its terrain as the cartridge's land data, with no map past the drawing.
/// </summary>
public sealed class DrawnMap
{
    // The land data's file in the Spanish Platinum, and a land: 32 by 32 tiles of 2 bytes after 0x10 (plan core/st-43, section 1).
    private const int LandDataFile = 321;
    private const int Side = 32;
    private const int TerrainOffset = 0x10;
    private const int NoLand = 0xFFFF;
    private const ushort Wall = 0x8000;
    private const ushort Water = 0x10;
    private const ushort Waterfall = 0x13;
    internal const ushort LandingStage = 0x71;

    private readonly Dictionary<(int X, int Z), char> _drawn = new();

    // The looks of who the drawing places: graphicsID of generated/object_events_gfx.txt.
    private const int Girl = 6;
    private const int Nurse = 26;
    private const int RockToPush = 84;
    private const int RockToBreak = 85;
    private const int TreeToCut = 86;

    // What A runs on each (docs/implementation/breaking-obstacles.md).
    private const int CutTreeScript = 10000;
    private const int BreakRockScript = 10001;
    private const int PushRockScript = 10002;

    // Bit 15 stops the walker; the low byte is the behaviour: tall grass 0x02, water 0x10, a ledge jumped down 0x3B,
    // a door 0x69, a counter 0x80.
    private static readonly Dictionary<char, ushort> Terrain = new()
    {
        ['.'] = 0,
        ['@'] = 0,
        ['C'] = 0,
        ['G'] = 0,
        ['Q'] = 0,
        ['B'] = 0,
        ['N'] = 0,
        ['T'] = 0,
        ['R'] = 0,
        ['S'] = 0,
        [','] = 0x02,
        ['~'] = 0x10,
        ['#'] = Wall,
        // Furnishings, blocked: a PC examined from the north side only, a bookshelf, a trash can (plan core/st-40, section 5).
        ['P'] = Wall | 0x83,
        ['b'] = Wall | 0xE1,
        ['t'] = Wall | 0xE4,
        // A cave painting: a wall with bg events (plan core/st-82, section 5).
        ['c'] = Wall,
        ['v'] = Wall | 0x3B,
        ['D'] = Wall | 0x69,
        ['M'] = Wall | 0x69,
        ['d'] = Wall | 0x69,
        // An exit mat: a warp entrance pushed out of to the south.
        ['X'] = 0x65,
        // A door straight outdoors, heard as the way out from any map.
        ['O'] = Wall | 0x69,
        ['='] = Wall | 0x80,
        ['E'] = 0x70,
        ['H'] = 0x71,
        ['W'] = 0x73,
        ['K'] = 0x76,
        ['A'] = 0x71,
    };

    private static readonly Dictionary<char, string> Buildings = new()
    {
        ['D'] = "JUBILIFE_CITY_POKECENTER_1F",
        ['M'] = "JUBILIFE_CITY_MART",
        ['d'] = "JUBILIFE_CITY_SOUTH_HOUSE_1F",
        ['X'] = "JUBILIFE_CITY_POKECENTER_1F",
        ['O'] = "JUBILIFE_CITY",
    };

    // The ground's heights of a surfing player's drawing, as the game has them: the water and the land beside it, and
    // the two of a bridge over water.
    private const int WaterHeight = 8;
    internal const int LandHeight = 16;
    private const int DeckHeight = 48;

    internal const int Surfing = 2;

    private readonly PlacesGame _places;
    private readonly FakeRom _rom;
    private readonly Dictionary<(int X, int Z), int> _obstacles = new();
    private Action? _redraw;
    private bool _surfing;
    private bool _canSurf;
    private bool _connectionIsWater;

    public DrawnMap(PlacesGame places, FakeRom rom)
    {
        _places = places;
        _rom = rom;
    }

    /// <summary>The tile of the connection the drawing marks with "C".</summary>
    public (int X, int Z) Connection { get; private set; }

    /// <summary>The heights a surfing player's drawing gives to characters, over the ones it has for them; null for none.</summary>
    public Dictionary<char, int?> Heights { get; } = new();

    /// <summary>
    /// The player surfs: "@" is water, "P" a landing stage, "F" a waterfall, and the land has its heights. The drawing
    /// shown is drawn again.
    /// </summary>
    public void PutThePlayerSurfing()
    {
        _surfing = true;
        _places.AvatarState = Surfing;
        _places.PlayerHeight = WaterHeight;
        _redraw!();
    }

    /// <summary>
    /// The player on foot can surf: the drawing has water to go into, and the land its heights. The drawing shown is
    /// drawn again.
    /// </summary>
    public void DrawTheWaterToSurfOn()
    {
        _canSurf = true;
        _places.PlayerHeight = LandHeight;
        _redraw!();
    }

    private bool HasWater => _surfing || _canSurf;

    /// <summary>The tile marked "C" is water, for a surfing player.</summary>
    public void FloodTheConnection()
    {
        _connectionIsWater = true;
        _redraw!();
    }

    /// <summary>Whether the drawing has water on a tile, to surf on.</summary>
    public bool IsWater(int x, int z) =>
        HasWater && At(x, z) is { } found && (found is '~' or 'W' || (found == '@' && _surfing) || (found == 'C' && _connectionIsWater));

    /// <summary>The character the drawing has on a tile; null past the drawing.</summary>
    public char? At(int x, int z) => _drawn.TryGetValue((x, z), out var found) ? found : null;

    /// <summary>The map object of the drawing's only obstacle that is this character.</summary>
    public int ObstacleOf(char character) => _obstacles[TileOf(character)];

    /// <summary>The map object of the obstacle drawn on a tile; null on any other.</summary>
    public int? ObstacleAt(int x, int z) => _obstacles.TryGetValue((x, z), out var id) ? id : null;

    /// <summary>The map the door or exit mat on a tile leads to.</summary>
    public uint DoorAt(int x, int z) => (uint)GameDoors.Maps[Buildings[_drawn[(x, z)]]].Number;

    /// <summary>The tile of the only character of the drawing that is this one.</summary>
    public (int X, int Z) TileOf(char character) => _drawn.Single(each => each.Value == character).Key;

    /// <summary>
    /// Shows the drawing on `map`, with the character at (column, row) on tile (x, z). `extra` gives the terrain
    /// of the characters a test adds. The matrix is `matrixSize` cells on each side. `heights` gives the ground's height
    /// of the characters that have one, written as the land's BDHC. `standing` places a player the drawing doesn't have.
    /// </summary>
    public void Show(string drawing, int map, (int Column, int Row) at, (int X, int Z) tile, IReadOnlyDictionary<char, ushort>? extra = null, int matrixSize = 30,
        IReadOnlyDictionary<char, int>? heights = null, (int X, int Z)? standing = null, Func<byte[], byte[]>? ground = null)
    {
        _redraw = () => Show(drawing, map, at, tile, extra, matrixSize, heights, standing, ground);
        var rows = drawing.Replace("\r", string.Empty).Split('\n');
        var drawn = (from row in Enumerable.Range(0, rows.Length)
                     from column in Enumerable.Range(0, rows[row].Length)
                     select (Character: rows[row][column], X: tile.X - at.Column + column, Z: tile.Z - at.Row + row)).ToList();

        _drawn.Clear();
        _obstacles.Clear();
        foreach (var each in drawn)
        {
            _drawn[(each.X, each.Z)] = each.Character;
        }

        var lands = new Dictionary<int, ushort[]>();
        foreach (var each in drawn)
        {
            var cell = (each.Z / Side * matrixSize) + (each.X / Side);
            if (!lands.TryGetValue(cell, out var tiles))
            {
                lands[cell] = tiles = Enumerable.Repeat(Wall, Side * Side).ToArray();
            }

            tiles[(each.Z % Side * Side) + (each.X % Side)] =
                extra is not null && extra.TryGetValue(each.Character, out var added) ? added : TerrainOf(each.Character);
        }

        var cells = Enumerable.Repeat(NoLand, matrixSize * matrixSize).ToArray();
        var members = new List<byte[]>();
        foreach (var (cell, tiles) in lands)
        {
            cells[cell] = members.Count;
            var member = new byte[TerrainOffset + (2 * Side * Side)];
            Buffer.BlockCopy(tiles, 0, member, TerrainOffset, 2 * tiles.Length);
            var built = heights is null && !HasWater
                ? member
                : WithHeights(member, (x, z) => HeightsAt(cell, x, z, matrixSize, heights));
            members.Add(ground?.Invoke(built) ?? built);
        }

        _rom.SetFile(LandDataFile, FakeRom.Archive(members));

        var player = standing ?? drawn.Where(each => each.Character is '@' or 'A').Concat(drawn.Where(each => each.Character == 'C'))
            .Select(each => (each.X, each.Z)).First();
        var doors = drawn
            .Where(each => Buildings.ContainsKey(each.Character))
            .Select(each => new GameDoor(each.X, each.Z, GameDoors.Maps[Buildings[each.Character]].Number))
            .ToList();
        _places.Show(map, doors, player.X, player.Z);
        _places.SetMatrix(matrixSize, matrixSize, cells);
        if (standing is null && At(player.X, player.Z) == 'A')
        {
            _places.PutOnBridge();
        }

        // A character a test gives its own terrain is that terrain, and nothing stands on it.
        foreach (var each in drawn.Where(each => extra?.ContainsKey(each.Character) != true))
        {
            switch (each.Character)
            {
                case 'G': _places.AddObject(Girl, each.X, each.Z, facing: 1); break;
                case 'Q': _places.AddObject(Girl, each.X, each.Z, facing: 1, solid: false); break;
                case 'N': _places.AddObject(Nurse, each.X, each.Z, facing: 1); break;
                case 'B': _places.AddObject(MapItemSteps.PokeBall, each.X, each.Z, facing: 1); break;
                case 'C': Connection = (each.X, each.Z); break;
                case 'T': AddObstacle(TreeToCut, CutTreeScript, each.X, each.Z); break;
                case 'R': AddObstacle(RockToBreak, BreakRockScript, each.X, each.Z); break;
                case 'S': AddObstacle(RockToPush, PushRockScript, each.X, each.Z); break;
            }
        }
    }

    private void AddObstacle(int looks, int script, int x, int z) =>
        _obstacles[(x, z)] = _places.AddObject(looks, x, z, facing: 1, script: script);

    private ushort TerrainOf(char character) => character switch
    {
        '@' when _surfing => Water,
        'C' when HasWater && _connectionIsWater => Water,
        'P' when HasWater => LandingStage,
        'F' => Waterfall,
        _ => Terrain[character],
    };

    private IEnumerable<int> HeightsAt(int cell, int x, int z, int matrixSize, IReadOnlyDictionary<char, int>? heights)
    {
        var (tileX, tileZ) = (((cell % matrixSize) * Side) + x, ((cell / matrixSize) * Side) + z);
        if (At(tileX, tileZ) is not { } found)
        {
            yield break;
        }

        if (!HasWater)
        {
            if (heights!.TryGetValue(found, out var height))
            {
                yield return height;
            }

            yield break;
        }

        if (Heights.TryGetValue(found, out var given))
        {
            if (given is { } height)
            {
                yield return height;
            }
        }
        else if (found == 'W')
        {
            yield return WaterHeight;
            yield return DeckHeight;
        }
        else if (found != '#')
        {
            yield return IsWater(tileX, tileZ) || found == 'F' ? WaterHeight : LandHeight;
        }
    }

    // One level plate over each drawn tile for each of its heights (plan core/st-78, section 5).
    private static byte[] WithHeights(byte[] land, Func<int, int, IEnumerable<int>> heightsAt)
    {
        var heights = new LandBdhc();
        for (var z = 0; z < Side; z++)
        {
            for (var x = 0; x < Side; x++)
            {
                foreach (var height in heightsAt(x, z))
                {
                    heights.Flat(x, z, height);
                }
            }
        }

        return heights.After(land);
    }
}
