namespace AccessiblePlatinum.Core;

/// <summary>What the ROM header says about the ROM version. Read from the game's memory.</summary>
public sealed class RomHeader
{
    /// <summary>Where the DS keeps its RAM copy of the ROM header.</summary>
    public const uint Address = 0x027FFE00;
}
