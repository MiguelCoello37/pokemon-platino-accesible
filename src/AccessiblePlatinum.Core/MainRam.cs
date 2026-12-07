namespace AccessiblePlatinum.Core;

/// <summary>The DS's main RAM on the ARM9 bus (GBATEK): where every pointer the game keeps to its own structures points.</summary>
internal static class MainRam
{
    public const uint Start = 0x02000000;
    public const uint End = 0x023FFFFF;

    public static bool Contains(uint address) => address >= Start && address <= End;
}
