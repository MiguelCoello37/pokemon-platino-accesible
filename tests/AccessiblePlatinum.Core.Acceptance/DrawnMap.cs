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

    private readonly Dictionary<(int X, int Z), char> _drawn = new();

    // The looks of who the drawing places: graphicsID of generated/object_events_gfx.txt.
    private const int Girl = 6;
    private const int Nurse = 26;

    // Bit 15 stops the walker; the low byte is the behaviour: tall grass 0x02, water 0x10, a ledge jumped down 0x3B,
    // a door 0x69, a counter 0x80.
    private static readonly Dictionary<char, ushort> Terrain = new()
    {
        ['.'] = 0,
        ['@'] = 0,
        ['C'] = 0,
        ['G'] = 0,
        ['B'] = 0,
        ['N'] = 0,
        [','] = 0x02,
        ['~'] = 0x10,
        ['#'] = Wall,
        // Furnishings, blocked: a PC examined from the north side only, a bookshelf, a trash can (plan core/st-40, section 5).
        ['P'] = Wall | 0x83,
        ['b'] = Wall | 0xE1,
        ['t'] = Wall | 0xE4,
        ['v'] = Wall | 0x3B,
        ['D'] = Wall | 0x69,
        ['M'] = Wall | 0x69,
        ['d'] = Wall | 0x69,
        // An exit mat: a warp entrance pushed out of to the south.
        ['X'] = 0x65,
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
    };

    private readonly PlacesGame _places;
    private readonly FakeRom _rom;

    public DrawnMap(PlacesGame places, FakeRom rom)
    {
        _places = places;
        _rom = rom;
    }

    /// <summary>The tile of the connection the drawing marks with "C".</summary>
    public (int X, int Z) Connection { get; private set; }

    /// <summary>The character the drawing has on a tile; null past the drawing.</summary>
    public char? At(int x, int z) => _drawn.TryGetValue((x, z), out var found) ? found : null;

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
        IReadOnlyDictionary<char, int>? heights = null, (int X, int Z)? standing = null)
    {
        var rows = drawing.Replace("\r", string.Empty).Split('\n');
        var drawn = (from row in Enumerable.Range(0, rows.Length)
                     from column in Enumerable.Range(0, rows[row].Length)
                     select (Character: rows[row][column], X: tile.X - at.Column + column, Z: tile.Z - at.Row + row)).ToList();

        _drawn.Clear();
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
                extra is not null && extra.TryGetValue(each.Character, out var added) ? added : Terrain[each.Character];
        }

        var cells = Enumerable.Repeat(NoLand, matrixSize * matrixSize).ToArray();
        var members = new List<byte[]>();
        foreach (var (cell, tiles) in lands)
        {
            cells[cell] = members.Count;
            var member = new byte[TerrainOffset + (2 * Side * Side)];
            Buffer.BlockCopy(tiles, 0, member, TerrainOffset, 2 * tiles.Length);
            members.Add(heights is null ? member : WithHeights(member, (x, z) => HeightAt(cell, x, z, matrixSize, heights)));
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

        foreach (var each in drawn)
        {
            switch (each.Character)
            {
                case 'G': _places.AddObject(Girl, each.X, each.Z, facing: 1); break;
                case 'N': _places.AddObject(Nurse, each.X, each.Z, facing: 1); break;
                case 'B': _places.AddObject(MapItemSteps.PokeBall, each.X, each.Z, facing: 1); break;
                case 'C': Connection = (each.X, each.Z); break;
            }
        }
    }

    private int? HeightAt(int cell, int x, int z, int matrixSize, IReadOnlyDictionary<char, int> heights) =>
        At(((cell % matrixSize) * Side) + x, ((cell / matrixSize) * Side) + z) is { } found && heights.TryGetValue(found, out var height)
            ? height
            : null;

    // The land's header gives the size of each part; the heights come after the terrain, with no props nor model, as
    // one flat plate per tile and one strip per row (plan core/st-78, section 5). Positions are from the land's middle.
    private static byte[] WithHeights(byte[] land, Func<int, int, int?> heightAt)
    {
        const int Tile = 16;
        const int One = 4096;
        const int Middle = Side * Tile / 2;
        var points = new List<int>();
        var constants = new List<int>();
        var plates = new List<ushort>();
        var strips = new List<(int Scanline, ushort Count, ushort Start)>();
        var list = new List<ushort>();
        for (var z = 0; z < Side; z++)
        {
            var start = (ushort)list.Count;
            for (var x = 0; x < Side; x++)
            {
                if (heightAt(x, z) is not { } height)
                {
                    continue;
                }

                var constant = -height * One;
                if (!constants.Contains(constant))
                {
                    constants.Add(constant);
                }

                var first = (ushort)(points.Count / 2);
                points.AddRange(new[] { ((x * Tile) - Middle) * One, ((z * Tile) - Middle) * One, (((x + 1) * Tile) - Middle) * One, (((z + 1) * Tile) - Middle) * One });
                list.Add((ushort)(plates.Count / 4));
                plates.AddRange(new[] { first, (ushort)(first + 1), (ushort)0, (ushort)constants.IndexOf(constant) });
            }

            strips.Add(((((z + 1) * Tile) - Middle) * One, (ushort)(list.Count - start), start));
        }

        var bdhc = new System.IO.MemoryStream();
        var writer = new System.IO.BinaryWriter(bdhc);
        writer.Write("BDHC".ToCharArray());
        foreach (var count in new[] { points.Count / 2, 1, constants.Count, plates.Count / 4, strips.Count, list.Count })
        {
            writer.Write((ushort)count);
        }

        points.ForEach(writer.Write);
        foreach (var normal in new[] { 0, One, 0 })
        {
            writer.Write(normal);
        }

        constants.ForEach(writer.Write);
        plates.ForEach(writer.Write);
        foreach (var (scanline, count, start) in strips)
        {
            writer.Write(scanline);
            writer.Write(count);
            writer.Write(start);
        }

        list.ForEach(writer.Write);

        var member = land.Concat(bdhc.ToArray()).ToArray();
        BitConverter.GetBytes(land.Length - TerrainOffset).CopyTo(member, 0);
        BitConverter.GetBytes((int)bdhc.Length).CopyTo(member, 12);
        return member;
    }
}
