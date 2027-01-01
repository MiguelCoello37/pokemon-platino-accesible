namespace AccessiblePlatinum.Core;

/// <summary>What the ROM header says about the ROM version. Read from the game's memory.</summary>
public sealed class RomHeader
{
    /// <summary>Where the DS keeps its RAM copy of the ROM header.</summary>
    public const uint Address = 0x027FFE00;

    // The offsets are the DS cartridge header's own layout (GBATEK, "DS Cartridge Header"):
    // the same for every game, so they are not part of any ROM version's address table.
    private const uint GameCodeOffset = 0x0C;
    private const int GameCodeLength = 4;
    private const uint RevisionOffset = 0x1E;

    // ASCII from space to tilde: what a screen reader can spell.
    private const byte FirstPrintable = 0x20;
    private const byte LastPrintable = 0x7E;

    private RomHeader(string gameCode, byte revision)
    {
        GameCode = gameCode;
        Revision = revision;
    }

    /// <summary>Four characters; '?' stands for a byte that isn't printable ASCII.</summary>
    public string GameCode { get; }

    public byte Revision { get; }

    /// <summary>
    /// Reads the header. Returns null when the memory can't be read, or when
    /// the game code is four zero bytes: there is no header there yet.
    /// </summary>
    public static RomHeader? Read(IMemory memory)
    {
        var letters = new char[GameCodeLength];
        var allZero = true;
        for (var i = 0; i < GameCodeLength; i++)
        {
            if (!memory.TryReadByte(Address + GameCodeOffset + (uint)i, out var letter))
            {
                return null;
            }

            allZero &= letter == 0;
            letters[i] = letter is >= FirstPrintable and <= LastPrintable ? (char)letter : '?';
        }

        if (allZero || !memory.TryReadByte(Address + RevisionOffset, out var revision))
        {
            return null;
        }

        return new RomHeader(new string(letters), revision);
    }
}
