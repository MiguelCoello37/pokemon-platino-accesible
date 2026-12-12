using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A menu's options as the game keeps them, for the fakes of the lists and the
/// start menu: a `StringList`, 8 bytes per option, its String (a pointer) and then
/// its value; each String with its room, its length, the integrity value, the
/// characters and a terminator. Plain numbers, as in every fake.
/// </summary>
public static class FakeOptions
{
    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;
    private const ushort Terminator = 0xFFFF;
    private const uint TextHeaderLength = 8;

    /// <summary>Writes the options at `address`, and their texts, each in a block of its own.</summary>
    public static void Write(FakeMemory memory, uint address, IReadOnlyList<string> options)
    {
        for (var i = 0; i < options.Count; i++)
        {
            memory.WriteUInt32(address + (8 * (uint)i), WriteText(memory, options[i]));
            memory.WriteUInt32(address + (8 * (uint)i) + 4, (uint)(i + 1));
        }
    }
    /// <summary>A String with a text, in a block of its own.</summary>
    public static uint WriteText(FakeMemory memory, string value)
    {
        var characters = TextBoxGame.Page(value);
        var text = memory.Allocate(TextHeaderLength + (2 * ((uint)characters.Count + 1)));
        memory.WriteUInt16(text + 0, 64);
        memory.WriteUInt16(text + 2, (ushort)characters.Count);
        memory.WriteUInt16(text + 4, Integrity1);
        memory.WriteUInt16(text + 6, Integrity2);
        for (var c = 0; c < characters.Count; c++)
        {
            memory.WriteUInt16(text + 8 + (2 * (uint)c), characters[c]);
        }

        memory.WriteUInt16(text + 8 + (2 * (uint)characters.Count), Terminator);
        return text;
    }
}
