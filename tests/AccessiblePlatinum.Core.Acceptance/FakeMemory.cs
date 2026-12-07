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

    private readonly Dictionary<uint, byte> _bytes = new();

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

    public bool TryReadBytes(uint address, byte[] bytes)
    {
        for (var i = 0; i < bytes.Length; i++)
        {
            if (!TryReadByte(address + (uint)i, out bytes[i]))
            {
                return false;
            }
        }

        return true;
    }

    public bool TryReadByte(uint address, out byte value)
    {
        if (Readable && _bytes.TryGetValue(address, out value))
        {
            return true;
        }

        value = 0;
        return false;
    }
}
