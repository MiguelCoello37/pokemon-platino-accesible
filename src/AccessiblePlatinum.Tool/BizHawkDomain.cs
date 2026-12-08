using System;
using System.Linq;
using BizHawk.Client.Common;

namespace AccessiblePlatinum.Tool;

/// <summary>One of BizHawk's memory domains, by its name, read through its memory API.</summary>
public sealed class BizHawkDomain
{
    private readonly IMemoryApi _api;
    private readonly string _name;

    public BizHawkDomain(IMemoryApi api, string name)
    {
        _api = api;
        _name = name;
    }

    public bool TryReadByte(uint address, out byte value)
    {
        value = 0;
        try
        {
            if (!Exists())
            {
                return false;
            }

            value = (byte)_api.ReadByte(address, _name);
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
            if (!Exists())
            {
                return false;
            }

            var range = _api.ReadByteRange(address, bytes.Length, _name);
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

    // BizHawk 2.11.1's reads don't fail on an unknown domain: they read the
    // current one instead. So the domain is checked first; with no ROM
    // loaded, the domain list throws.
    private bool Exists() => _api.GetMemoryDomainList().Contains(_name);
}
