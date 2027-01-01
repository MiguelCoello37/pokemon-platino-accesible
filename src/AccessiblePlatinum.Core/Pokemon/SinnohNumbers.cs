namespace AccessiblePlatinum.Core;

/// <summary>The cartridge's table of each species' number in Sinnoh's Pokédex (docs/implementation/pokemon-data-screen.md).</summary>
internal sealed class SinnohNumbers
{
    private const int NumbersMember = 0;
    private const int NumberSize = 2;

    private readonly IRom _rom;
    private readonly int _file;

    public SinnohNumbers(IRom rom, int file)
    {
        _rom = rom;
        _file = file;
    }

    /// <summary>The number of a species, 0 for none; null when it can't be read.</summary>
    public int? Of(int species)
    {
        var bytes = new byte[NumberSize];
        if (!RomArchive.TryFindMember(_rom, _file, NumbersMember, out var offset, out var length)
            || (species + 1) * NumberSize > length
            || !_rom.TryReadBytes(offset + (uint)(species * NumberSize), bytes))
        {
            return null;
        }

        return LittleEndian.UInt16(bytes, 0);
    }
}
