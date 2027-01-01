using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's layout of a text in memory, a `String`, the same in every ROM
/// version (pret/pokeplatinum: include/string_gf.h, src/string_gf.c): its room,
/// its length, an integrity value, then the characters, 2 bytes each.
/// </summary>
internal static class GameString
{
    public const int LengthOffset = 2;
    public const int IntegrityOffset = 4;
    public const int CharactersOffset = 8;
    public const uint Integrity = 0xB6F8D2EC;

    /// <summary>The most characters the game gives a text.</summary>
    public const int MaxCharacters = 1024;
    public const int CharacterSize = 2;

    /// <summary>The characters of the text at `address`; null without the integrity value, with a length over the most, or when it can't be read.</summary>
    public static ushort[]? Read(IMemory memory, uint address)
    {
        var header = new byte[CharactersOffset];
        if (!memory.TryReadBytes(address, header) || LittleEndian.UInt32(header, IntegrityOffset) != Integrity)
        {
            return null;
        }

        var length = LittleEndian.UInt16(header, LengthOffset);
        if (length > MaxCharacters)
        {
            return null;
        }

        var bytes = new byte[length * CharacterSize];
        if (!memory.TryReadBytes(address + CharactersOffset, bytes))
        {
            return null;
        }

        var characters = new ushort[length];
        for (var i = 0; i < length; i++)
        {
            characters[i] = LittleEndian.UInt16(bytes, i * CharacterSize);
        }

        return characters;
    }

    /// <summary>Whether two readings are the same text; two that couldn't be read are.</summary>
    public static bool Same(ushort[]? first, ushort[]? second) =>
        first is null || second is null ? first == second : first.SequenceEqual(second);

    /// <summary>
    /// A trainer's name as the game keeps it in a fixed room, with no `String` around it: up to `capacity` characters
    /// from `offset`, ended by the terminator, which isn't part of it.
    /// </summary>
    public static ushort[] Name(byte[] bytes, int offset, int capacity) =>
        Enumerable.Range(0, capacity)
            .Select(at => LittleEndian.UInt16(bytes, offset + (CharacterSize * at)))
            .TakeWhile(character => character != CharCodes.End)
            .ToArray();
}
