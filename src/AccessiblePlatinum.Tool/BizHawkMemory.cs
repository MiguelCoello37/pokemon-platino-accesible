using AccessiblePlatinum.Core;
using BizHawk.Client.Common;

namespace AccessiblePlatinum.Tool;

/// <summary>The game's memory, read through BizHawk's memory API on the DS ARM9 bus.</summary>
public sealed class BizHawkMemory : IMemory
{
    /// <summary>
    /// The ARM9 bus domain of BizHawk 2.11.1's melonDS core, as named in
    /// dll/BizHawk.Emulation.Cores.dll.
    /// </summary>
    public const string Arm9SystemBus = "ARM9 System Bus";

    private readonly BizHawkDomain _domain;

    public BizHawkMemory(IMemoryApi api) => _domain = new BizHawkDomain(api, Arm9SystemBus);

    public bool TryReadByte(uint address, out byte value) => _domain.TryReadByte(address, out value);

    public bool TryReadBytes(uint address, byte[] bytes) => _domain.TryReadBytes(address, bytes);
}
