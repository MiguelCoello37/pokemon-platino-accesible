using System;
using System.Linq;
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

    private readonly IMemoryApi _api;

    public BizHawkMemory(IMemoryApi api) => _api = api;

    public bool TryReadByte(uint address, out byte value)
    {
        value = 0;
        try
        {
            // BizHawk 2.11.1's ReadByte doesn't fail on an unknown domain: it reads
            // the current one instead. So the domain is checked first; with no ROM
            // loaded, the domain list throws.
            if (!_api.GetMemoryDomainList().Contains(Arm9SystemBus))
            {
                return false;
            }

            value = (byte)_api.ReadByte(address, Arm9SystemBus);
            return true;
        }
        catch (Exception)
        {
            // The boundary with a third-party API: its exceptions become a failed read (plan tool/st-02, D3).
            return false;
        }
    }
}
