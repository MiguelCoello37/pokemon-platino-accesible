using System;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A team Pokémon's data as the game keeps them in memory: personality, checksum and the four blocks shuffled and
/// encrypted (docs/implementation/pokemon-data-screen.md). Written from the note, apart from the Core's reader,
/// and checked against a real Pokémon in PartyPokemonBlocksTests.
/// </summary>
public static class EncryptedPokemon
{
    public const int BlockLength = 32;
    public const int Length = 8 + (4 * BlockLength);

    private static readonly string[] Orders =
    {
        "ABCD", "ABDC", "ACBD", "ACDB", "ADBC", "ADCB", "BACD", "BADC", "BCAD", "BCDA", "BDAC", "BDCA",
        "CABD", "CADB", "CBAD", "CBDA", "CDAB", "CDBA", "DABC", "DACB", "DBAC", "DBCA", "DCAB", "DCBA",
    };

    /// <summary>The bytes of a Pokémon, given its blocks A to D in that order, 32 bytes each.</summary>
    public static byte[] Write(uint personality, byte[] blocksAToD, ushort? checksum = null)
    {
        var sum = (ushort)Enumerable.Range(0, blocksAToD.Length / 2).Sum(word => BitConverter.ToUInt16(blocksAToD, word * 2));
        var key = checksum ?? sum;
        var order = Orders[(int)(((personality >> 13) & 31) % 24)];
        var bytes = new byte[Length];
        BitConverter.GetBytes(personality).CopyTo(bytes, 0);
        BitConverter.GetBytes(key).CopyTo(bytes, 6);
        for (var place = 0; place < 4; place++)
        {
            Array.Copy(blocksAToD, (order[place] - 'A') * BlockLength, bytes, 8 + (place * BlockLength), BlockLength);
        }

        var seed = (uint)key;
        for (var word = 0; word < 64; word++)
        {
            seed = unchecked((seed * 0x41C64E6D) + 0x6073);
            var at = 8 + (word * 2);
            BitConverter.GetBytes((ushort)(BitConverter.ToUInt16(bytes, at) ^ (seed >> 16))).CopyTo(bytes, at);
        }

        return bytes;
    }
}
