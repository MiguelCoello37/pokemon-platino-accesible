using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The heights of one land as the cartridge keeps them after its terrain, with no props nor model: plates over tiles,
/// found through one strip per row. Positions are from the land's middle, in the game's 12 bits of fraction.
/// </summary>
internal sealed class LandBdhc
{
    private const int Side = 32;
    private const int Tile = 16;
    private const int One = 4096;
    private const int Middle = Side * Tile / 2;
    private const int HeaderLength = 0x10;

    private readonly List<(int X, int Z, int West, int East, int? Strip, bool Southwards)> _plates = new();
    private readonly Dictionary<int, int> _scanlines = new();

    /// <summary>A level plate over a tile, listed in the strip of its row unless another is given; -1 lists it in none.</summary>
    public LandBdhc Flat(int x, int z, int height, int? strip = null) => Slope(x, z, height, height, strip);

    /// <summary>A plate that goes from a height at the tile's west edge to another at its east one.</summary>
    public LandBdhc Slope(int x, int z, int west, int east, int? strip = null)
    {
        _plates.Add((x, z, west, east, strip, false));
        return this;
    }

    /// <summary>A plate that goes from a height at the tile's north edge to another at its south one.</summary>
    public LandBdhc SlopeSouthwards(int x, int z, int north, int south)
    {
        _plates.Add((x, z, north, south, null, true));
        return this;
    }

    /// <summary>The strip of a row ends at this position, in units from the land's north edge.</summary>
    public LandBdhc StripEndsAt(int row, int units)
    {
        _scanlines[row] = units;
        return this;
    }

    /// <summary>The land's member: its terrain, then these heights, their size in the header.</summary>
    public byte[] After(byte[] terrain)
    {
        var bdhc = Bytes();
        var member = terrain.Concat(bdhc).ToArray();
        BitConverter.GetBytes(terrain.Length - HeaderLength).CopyTo(member, 0);
        BitConverter.GetBytes(bdhc.Length).CopyTo(member, 12);
        return member;
    }

    private byte[] Bytes()
    {
        var points = new List<int>();
        var normals = new List<(int X, int Y, int Z)>();
        var constants = new List<int>();
        var plates = new List<ushort>();
        foreach (var (x, z, start, end, _, southwards) in _plates)
        {
            var (left, right) = ((x * Tile) - Middle, ((x + 1) * Tile) - Middle);
            var first = (ushort)(points.Count / 2);
            points.AddRange(new[] { left * One, ((z * Tile) - Middle) * One, right * One, (((z + 1) * Tile) - Middle) * One });

            // The plane nx*x + ny*y + nz*z + d = 0 through both edges, 16 units apart: y = -(nx*x + nz*z + d) / ny.
            var fall = (start - end) * One / Tile;
            var normal = southwards ? (X: 0, Y: One, Z: fall) : (X: fall, Y: One, Z: 0);
            var constant = -((start * One) + (fall * (southwards ? (z * Tile) - Middle : left)));
            plates.AddRange(new[] { first, (ushort)(first + 1), IndexOf(normals, normal), IndexOf(constants, constant) });
        }

        var strips = new List<(int Scanline, ushort Count, ushort Start)>();
        var list = new List<ushort>();
        for (var row = 0; row < Side; row++)
        {
            var start = (ushort)list.Count;
            list.AddRange(Enumerable.Range(0, _plates.Count).Where(i => (_plates[i].Strip ?? _plates[i].Z) == row).Select(i => (ushort)i));
            var end = _scanlines.TryGetValue(row, out var units) ? units : (row + 1) * Tile;
            strips.Add(((end - Middle) * One, (ushort)(list.Count - start), start));
        }

        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write("BDHC".ToCharArray());
        foreach (var count in new[] { points.Count / 2, normals.Count, constants.Count, plates.Count / 4, strips.Count, list.Count })
        {
            writer.Write((ushort)count);
        }

        points.ForEach(writer.Write);
        foreach (var (x, y, z) in normals)
        {
            writer.Write(x);
            writer.Write(y);
            writer.Write(z);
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
        return stream.ToArray();
    }

    private static ushort IndexOf<T>(List<T> values, T value)
    {
        if (!values.Contains(value))
        {
            values.Add(value);
        }

        return (ushort)values.IndexOf(value);
    }
}
