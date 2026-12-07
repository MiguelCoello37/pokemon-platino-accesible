namespace AccessiblePlatinum.Core;

/// <summary>The DS's main RAM on the ARM9 bus (GBATEK): where every pointer the game keeps to its own structures points.</summary>
internal static class MainRam
{
    public const uint Start = 0x02000000;
    public const uint End = 0x023FFFFF;

    private const int PointerSize = 4;

    public static bool Contains(uint address) => address >= Start && address <= End;

    /// <summary>Reads a pointer the game keeps at `address`. False when it can't be read or doesn't point into main RAM.</summary>
    public static bool TryReadPointer(IMemory memory, uint address, out uint pointer)
    {
        var bytes = new byte[PointerSize];
        if (memory.TryReadBytes(address, bytes))
        {
            pointer = LittleEndian.UInt32(bytes, 0);
            return Contains(pointer);
        }

        pointer = 0;
        return false;
    }
}
