using AccessiblePlatinum.Core;
using BizHawk.Client.Common;

namespace AccessiblePlatinum.Tool;

/// <summary>The loaded cartridge, read through BizHawk's memory API.</summary>
public sealed class BizHawkRom : IRom
{
    /// <summary>
    /// The cartridge's domain in BizHawk 2.11.1's melonDS core, from its first byte
    /// (docs/implementation/bizhawk-memory.md).
    /// </summary>
    public const string RomDomain = "ROM";

    private readonly BizHawkDomain _domain;

    public BizHawkRom(IMemoryApi api) => _domain = new BizHawkDomain(api, RomDomain);

    public bool TryReadBytes(uint offset, byte[] bytes) => _domain.TryReadBytes(offset, bytes);
}
