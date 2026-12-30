using System;
using System.Collections.Generic;
using System.Text;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Synthetic memory: the bytes a test puts in it, or none at all.</summary>
public sealed class FakeMemory : IMemory
{
    // The DS cartridge header's own layout (GBATEK): game code at 0x0C, revision at 0x1E.
    // Written here as plain numbers on purpose: a wrong offset in the core must not hide behind a shared constant.
    private const uint GameCodeOffset = 0x0C;
    private const uint RevisionOffset = 0x1E;
    private const int HeaderLength = 0x20;

    /// <summary>What a block reads as until a fake writes it, so a structure never looks zeroed by accident.</summary>
    public const byte Filler = 0xA5;

    // The region the fakes' blocks come from: main RAM that no hand-picked address of the suite uses.
    private const uint RegionStart = 0x02300000;
    private const uint RegionEnd = 0x023F0000;
    private const uint BlockAlignment = 0x100;

    private readonly Dictionary<uint, byte> _bytes = new();
    private uint _nextBlock = RegionStart;
    private List<MemoryRead>? _reads;

    public bool Readable { get; set; } = true;

    public void Write(uint address, byte value) => _bytes[address] = value;

    /// <summary>Two bytes, the low one first, as the DS keeps them.</summary>
    public void WriteUInt16(uint address, ushort value)
    {
        Write(address, (byte)(value & 0xFF));
        Write(address + 1, (byte)(value >> 8));
    }

    /// <summary>Four bytes, the low one first, as the DS keeps them.</summary>
    public void WriteUInt32(uint address, uint value)
    {
        WriteUInt16(address, (ushort)(value & 0xFFFF));
        WriteUInt16(address + 2, (ushort)(value >> 16));
    }

    /// <summary>The start of a block nobody else holds, every byte the filler. Running out is a bug of the suite.</summary>
    public uint Allocate(uint length)
    {
        var start = _nextBlock;
        var rounded = (length + BlockAlignment - 1) / BlockAlignment * BlockAlignment;
        if (rounded > RegionEnd - start)
        {
            throw new InvalidOperationException("The fake memory's region is exhausted: does a fake allocate on every frame?");
        }

        _nextBlock = start + rounded;
        Fill(start, length);
        return start;
    }

    /// <summary>Puts the filler back over a block, for the fakes that rewrite a structure each frame.</summary>
    public void Fill(uint address, uint length)
    {
        for (uint offset = 0; offset < length; offset++)
        {
            Write(address + offset, Filler);
        }
    }

    /// <summary>Takes a byte out, so reading it fails while the rest stays readable.</summary>
    public void Forget(uint address) => _bytes.Remove(address);

    /// <summary>A synthetic ROM header: the game code and revision, the rest zeros.</summary>
    public void WriteRomHeader(string gameCode, byte revision)
    {
        for (uint offset = 0; offset < HeaderLength; offset++)
        {
            Write(RomHeader.Address + offset, 0);
        }

        var letters = Encoding.ASCII.GetBytes(gameCode);
        for (var i = 0; i < letters.Length; i++)
        {
            Write(RomHeader.Address + GameCodeOffset + (uint)i, letters[i]);
        }

        Write(RomHeader.Address + RevisionOffset, revision);
    }

    /// <summary>Every read the tool asks for while something happens, in order, also those that fail.</summary>
    public IReadOnlyList<MemoryRead> ReadsDuring(Action happens)
    {
        var reads = new List<MemoryRead>();
        _reads = reads;
        happens();
        _reads = null;
        return reads;
    }

    public bool TryReadBytes(uint address, byte[] bytes)
    {
        _reads?.Add(new MemoryRead(address, bytes.Length));
        for (var i = 0; i < bytes.Length; i++)
        {
            if (!TryGet(address + (uint)i, out bytes[i]))
            {
                return false;
            }
        }

        return true;
    }

    public bool TryReadByte(uint address, out byte value)
    {
        _reads?.Add(new MemoryRead(address, 1));
        return TryGet(address, out value);
    }

    private bool TryGet(uint address, out byte value)
    {
        if (Readable && _bytes.TryGetValue(address, out value))
        {
            return true;
        }

        value = 0;
        return false;
    }
}

/// <summary>One read of the memory: where it starts and how many bytes it asks for.</summary>
public readonly record struct MemoryRead(uint Address, int Length)
{
    public bool Covers(uint address) => address >= Address && address - Address < Length;
}
