using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground's heights of one land, from the BDHC the cartridge keeps after its tiles, props and model (pret/pokeplatinum,
/// commit 79f40c4: src/overlay005/bdhc.c, include/overlay005/bdhc.h; docs/implementation/pastoria-gym.md). Heights are
/// in units of 16 a tile.
/// </summary>
internal sealed class LandHeights
{
    // The land's header: the sizes of its terrain, props, model and BDHC, 4 bytes each; the parts come after it.
    private const int HeaderLength = 0x10;
    private const int SizeLength = 4;
    private const int PartsBefore = 3;

    // The BDHC: its magic, six counts of 2 bytes and then each table in the counts' order.
    private const string Magic = "BDHC";
    private const int CountsOffset = 4;
    private const int Counts = 6;
    private const int TablesOffset = CountsOffset + (2 * Counts);
    // A point is its x and z, a normal its x, y and z, a plate four indices (its two points, its normal and its
    // constant) and a strip its end, how many plates it lists and where its list starts.
    private const int PointZ = 4;
    private const int NormalYOffset = 4;
    private const int NormalZOffset = 8;
    private const int SecondPoint = 2;
    private const int PlateNormal = 4;
    private const int PlateConstant = 6;
    private const int StripCount = 4;
    private const int StripFirst = 6;
    private const int PointSize = 8;
    private const int NormalSize = 12;
    private const int ConstantSize = 4;
    private const int PlateSize = 8;
    private const int StripSize = 8;
    private const int IndexSize = 2;

    // Positions and heights are fixed point with 12 bits of fraction, and positions count from the middle of the land.
    private const double One = 4096;
    private const int UnitsPerTile = 16;
    private const int Middle = LandData.TilesPerSide * UnitsPerTile / 2;

    // The game weighs no more plates than these (BDHC_NEW_OBJECT_HEIGHT_CANDIDATES_ARRAY_SIZE).
    private const int MostCandidates = 10;

    private readonly Plate[] _plates;
    private readonly Strip[] _strips;

    private LandHeights(Plate[] plates, Strip[] strips)
    {
        _plates = plates;
        _strips = strips;
    }

    /// <summary>Null when the cartridge doesn't give them, or a count or an index goes out of the member.</summary>
    public static LandHeights? Read(IRom rom, int file, int land)
    {
        var header = new byte[HeaderLength];
        if (!RomArchive.TryFindMember(rom, file, land, out var offset, out var length)
            || length < HeaderLength
            || !rom.TryReadBytes(offset, header))
        {
            return null;
        }

        long start = HeaderLength;
        for (var part = 0; part < PartsBefore; part++)
        {
            start += LittleEndian.UInt32(header, part * SizeLength);
        }

        long size = LittleEndian.UInt32(header, PartsBefore * SizeLength);
        if (size < TablesOffset || start + size > length)
        {
            return null;
        }

        var bytes = new byte[size];
        return rom.TryReadBytes(offset + (uint)start, bytes) ? Parse(bytes) : null;
    }

    /// <summary>
    /// The heights the game weighs at the centre of a tile of the land, or so many units from it; none where no plate covers it.
    /// </summary>
    public IReadOnlyList<int> At(int x, int z, int fromCentreX = 0, int fromCentreZ = 0)
    {
        var pointX = (x * UnitsPerTile) + (UnitsPerTile / 2) - Middle + fromCentreX;
        var pointZ = (z * UnitsPerTile) + (UnitsPerTile / 2) - Middle + fromCentreZ;
        var heights = new List<int>();
        if (StripOf(pointZ) is not { } strip)
        {
            return heights;
        }

        foreach (var index in strip.Plates)
        {
            var plate = _plates[index];
            if (pointX >= plate.Left && pointX <= plate.Right && pointZ >= plate.Up && pointZ <= plate.Down)
            {
                // As the game does, a slope too: the plane's equation solved for y.
                var height = -((plate.NormalX * pointX) + (plate.NormalZ * pointZ) + plate.Constant) / plate.NormalY;
                heights.Add((int)Math.Round(height));
                if (heights.Count == MostCandidates)
                {
                    break;
                }
            }
        }

        return heights;
    }

    // The game's binary search: the first strip past the position, or the last one (BDHC_FindStripIndexByScanline).
    private Strip? StripOf(double z)
    {
        if (_strips.Length <= 1)
        {
            return _strips.Length == 0 ? null : _strips[0];
        }

        var low = 0;
        var high = _strips.Length - 1;
        var mid = high / 2;
        while (true)
        {
            if (_strips[mid].Scanline > z)
            {
                if (high - 1 <= low)
                {
                    return _strips[mid];
                }

                high = mid;
            }
            else
            {
                if (low + 1 >= high)
                {
                    return _strips[mid + 1];
                }

                low = mid;
            }

            mid = (low + high) / 2;
        }
    }

    private static LandHeights? Parse(byte[] bytes)
    {
        for (var i = 0; i < Magic.Length; i++)
        {
            if (bytes[i] != Magic[i])
            {
                return null;
            }
        }

        var counts = new int[Counts];
        for (var i = 0; i < Counts; i++)
        {
            counts[i] = LittleEndian.UInt16(bytes, CountsOffset + (2 * i));
        }

        var (points, normals, constants, plates, strips, list) = (counts[0], counts[1], counts[2], counts[3], counts[4], counts[5]);
        var normalsAt = TablesOffset + (points * PointSize);
        var constantsAt = normalsAt + (normals * NormalSize);
        var platesAt = constantsAt + (constants * ConstantSize);
        var stripsAt = platesAt + (plates * PlateSize);
        var listAt = stripsAt + (strips * StripSize);
        if (listAt + (list * IndexSize) > bytes.Length)
        {
            return null;
        }

        double Fixed(int at) => (int)LittleEndian.UInt32(bytes, at) / One;

        var read = new Plate[plates];
        for (var i = 0; i < plates; i++)
        {
            var at = platesAt + (i * PlateSize);
            int first = LittleEndian.UInt16(bytes, at);
            int second = LittleEndian.UInt16(bytes, at + SecondPoint);
            int normal = LittleEndian.UInt16(bytes, at + PlateNormal);
            int constant = LittleEndian.UInt16(bytes, at + PlateConstant);
            if (first >= points || second >= points || normal >= normals || constant >= constants)
            {
                return null;
            }

            var (x1, z1) = (Fixed(TablesOffset + (first * PointSize)), Fixed(TablesOffset + (first * PointSize) + PointZ));
            var (x2, z2) = (Fixed(TablesOffset + (second * PointSize)), Fixed(TablesOffset + (second * PointSize) + PointZ));
            var normalAt = normalsAt + (normal * NormalSize);
            var normalY = Fixed(normalAt + NormalYOffset);
            if (normalY == 0)
            {
                return null;
            }

            read[i] = new Plate(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(z1, z2), Math.Max(z1, z2),
                Fixed(normalAt), normalY, Fixed(normalAt + NormalZOffset), Fixed(constantsAt + (constant * ConstantSize)));
        }

        var readStrips = new Strip[strips];
        for (var i = 0; i < strips; i++)
        {
            var at = stripsAt + (i * StripSize);
            int count = LittleEndian.UInt16(bytes, at + StripCount);
            int first = LittleEndian.UInt16(bytes, at + StripFirst);
            if (first + count > list)
            {
                return null;
            }

            var indices = new int[count];
            for (var j = 0; j < count; j++)
            {
                indices[j] = LittleEndian.UInt16(bytes, listAt + ((first + j) * IndexSize));
                if (indices[j] >= plates)
                {
                    return null;
                }
            }

            readStrips[i] = new Strip(Fixed(at), indices);
        }

        return new LandHeights(read, readStrips);
    }

    private readonly record struct Plate(double Left, double Right, double Up, double Down, double NormalX, double NormalY, double NormalZ, double Constant);

    private readonly record struct Strip(double Scanline, int[] Plates);
}
