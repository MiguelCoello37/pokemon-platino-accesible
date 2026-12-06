using System.Collections.Generic;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Synthetic memory: the bytes a test puts in it, or none at all.</summary>
public sealed class FakeMemory : IMemory
{
    private readonly Dictionary<uint, byte> _bytes = new();

    public bool Readable { get; set; } = true;

    public void Write(uint address, byte value) => _bytes[address] = value;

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
