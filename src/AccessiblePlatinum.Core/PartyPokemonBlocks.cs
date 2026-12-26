using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Reads the data blocks of a team Pokémon, which the game keeps encrypted (docs/implementation/pokemon-data-screen.md;
/// pokeplatinum, pokemon.c, `Pokemon_DecryptData` and `BoxPokemon_GetDataBlock`).
/// </summary>
internal static class PartyPokemonBlocks
{
    // The Party: two numbers, then the Pokémon, each with its 8 bytes of header and its four blocks.
    private const uint PartyHeaderLength = 8;
    private const uint PokemonLength = 0xEC;
    private const int ChecksumOffset = 6;
    private const int HeaderLength = 8;
    private const int BlockCount = 4;
    private const int WordCount = BlockCount * PokemonBlocks.Length / 2;
    private const int OrderCount = 24;
    private const int ShuffleShift = 13;
    private const int ShuffleMask = 31;

    private const uint GeneratorMultiplier = 0x41C64E6D;
    private const uint GeneratorIncrement = 0x6073;
    private const int GeneratorHighHalf = 16;

    // Where block A, B, C and D are for each order number, written as the game's shuffle puts them.
    private static readonly string[] Orders =
    {
        "ABCD", "ABDC", "ACBD", "ACDB", "ADBC", "ADCB", "BACD", "BADC", "BCAD", "BCDA", "BDAC", "BDCA",
        "CABD", "CADB", "CBAD", "CBDA", "CDAB", "CDBA", "DABC", "DACB", "DBAC", "DBCA", "DCAB", "DCBA",
    };

    /// <summary>The blocks of the Pokémon in a slot of the party; null when they can't be read or their checksum doesn't add up.</summary>
    public static PokemonBlocks? Read(IMemory memory, uint party, int slot)
    {
        return Read(memory, party + PartyHeaderLength + (uint)(slot * PokemonLength));
    }

    /// <summary>
    /// False when the bytes of a slot can't be read; `blocks` is null when their checksum doesn't add up.
    /// </summary>
    public static bool TryRead(IMemory memory, uint party, int slot, out PokemonBlocks? blocks)
    {
        var bytes = new byte[HeaderLength + (BlockCount * PokemonBlocks.Length)];
        var read = memory.TryReadBytes(party + PartyHeaderLength + (uint)(slot * PokemonLength), bytes);
        blocks = read ? Decrypt(bytes) : null;
        return read;
    }

    /// <summary>The blocks of the Pokémon at an address; null when they can't be read or their checksum doesn't add up.</summary>
    public static PokemonBlocks? Read(IMemory memory, uint address)
    {
        var bytes = new byte[HeaderLength + (BlockCount * PokemonBlocks.Length)];
        return memory.TryReadBytes(address, bytes) ? Decrypt(bytes) : null;
    }

    /// <summary>The blocks of a Pokémon's bytes: its header and the four blocks as the game keeps them; null when the checksum doesn't add up.</summary>
    public static PokemonBlocks? Decrypt(byte[] bytes)
    {
        var personality = LittleEndian.UInt32(bytes, 0);
        var checksum = LittleEndian.UInt16(bytes, ChecksumOffset);
        var seed = (uint)checksum;
        var words = new ushort[WordCount];
        for (var word = 0; word < WordCount; word++)
        {
            seed = unchecked((seed * GeneratorMultiplier) + GeneratorIncrement);
            words[word] = (ushort)(LittleEndian.UInt16(bytes, HeaderLength + (word * 2)) ^ (seed >> GeneratorHighHalf));
        }

        if ((ushort)words.Sum(word => word) != checksum)
        {
            return null;
        }

        var decrypted = new byte[BlockCount * PokemonBlocks.Length];
        Buffer.BlockCopy(words, 0, decrypted, 0, decrypted.Length);
        var order = Orders[(int)(((personality >> ShuffleShift) & ShuffleMask) % OrderCount)];
        return new PokemonBlocks(
            personality, BlockOf('A', order, decrypted), BlockOf('B', order, decrypted), BlockOf('C', order, decrypted), BlockOf('D', order, decrypted));
    }

    private static byte[] BlockOf(char block, string order, byte[] decrypted)
    {
        var bytes = new byte[PokemonBlocks.Length];
        Buffer.BlockCopy(decrypted, order.IndexOf(block) * PokemonBlocks.Length, bytes, 0, bytes.Length);
        return bytes;
    }
}
