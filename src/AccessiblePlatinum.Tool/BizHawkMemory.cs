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
            if (!HasArm9Bus())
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

    public bool TryReadBytes(uint address, byte[] bytes)
    {
        try
        {
            if (!HasArm9Bus())
            {
                return false;
            }

            var range = _api.ReadByteRange(address, bytes.Length, Arm9SystemBus);
            if (range.Count != bytes.Length)
            {
                return false;
            }

            for (var i = 0; i < bytes.Length; i++)
            {
                bytes[i] = range[i];
            }

            return true;
        }
        catch (Exception)
        {
            // The same boundary as TryReadByte.
            return false;
        }
    }

    // BizHawk 2.11.1's ReadByte doesn't fail on an unknown domain: it reads
    // the current one instead. So the domain is checked first; with no ROM
    // loaded, the domain list throws.
    private bool HasArm9Bus() => _api.GetMemoryDomainList().Contains(Arm9SystemBus);
}
