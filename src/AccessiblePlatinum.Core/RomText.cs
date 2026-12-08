namespace AccessiblePlatinum.Core;

/// <summary>
/// One entry of a text bank in the cartridge, decrypted as the game does
/// (pret/pokeplatinum, commit 79f40c4: src/message.c, `DecryptMessageTableEntry` and
/// `DecryptMessage`). A bank holds the number of entries and the seed, then the
/// offset and length of each entry, both encrypted, then the characters, encrypted too.
/// </summary>
public static class RomText
{
    private const int BankHeaderLength = 4;
    private const int SeedOffset = 2;
    private const int EntryLength = 8;
    private const uint EntrySeedFactor = 765;
    private const uint CharacterSeedFactor = 596947;
    private const ushort CharacterSeedStep = 18749;
    private const ushort Terminator = 0xFFFF;

    /// <summary>
    /// The characters of `entry` of text bank `bank`, a member of the archive that is file
    /// `file` of the cartridge, up to its terminator. Null when the file, the bank or the entry
    /// isn't there, when the entry is longer than <see cref="GameString.MaxCharacters"/>,
    /// or when anything can't be read.
    /// </summary>
    public static ushort[]? Read(IRom rom, int file, int bank, int entry) =>
        RomArchive.TryFindMember(rom, file, bank, out var bankOffset, out _) ? ReadEntry(rom, bankOffset, entry) : null;

    private static ushort[]? ReadEntry(IRom rom, uint bank, int entry)
    {
        var header = new byte[BankHeaderLength];
        if (entry < 0 || !rom.TryReadBytes(bank, header) || entry >= LittleEndian.UInt16(header, 0))
        {
            return null;
        }
        var entryBytes = new byte[EntryLength];
        if (!rom.TryReadBytes(bank + BankHeaderLength + ((uint)entry * EntryLength), entryBytes))
        {
            return null;
        }
        var entrySeed = (LittleEndian.UInt16(header, SeedOffset) * EntrySeedFactor * (uint)(entry + 1)) & 0xFFFF;
        entrySeed |= entrySeed << 16;
        var offset = LittleEndian.UInt32(entryBytes, 0) ^ entrySeed;
        var length = LittleEndian.UInt32(entryBytes, 4) ^ entrySeed;
        if (length > GameString.MaxCharacters)
        {
            return null;
        }
        var bytes = new byte[(int)length * GameString.CharacterSize];
        return rom.TryReadBytes(bank + offset, bytes) ? Decrypt(bytes, entry) : null;
    }

    private static ushort[] Decrypt(byte[] bytes, int entry)
    {
        var seed = (ushort)((uint)(entry + 1) * CharacterSeedFactor);
        var characters = new System.Collections.Generic.List<ushort>(bytes.Length / GameString.CharacterSize);
        for (var i = 0; i < bytes.Length; i += GameString.CharacterSize)
        {
            var character = (ushort)(LittleEndian.UInt16(bytes, i) ^ seed);
            if (character == Terminator)
            {
                break;
            }
            characters.Add(character);
            seed += CharacterSeedStep;
        }
        return characters.ToArray();
    }
}
