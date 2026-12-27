namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A `String` as the game keeps it, for the fakes: its room, its length, the integrity
/// value, the characters and a terminator. Plain numbers, as in every fake.
/// </summary>
public static class FakeStrings
{
    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;
    private const ushort Terminator = 0xFFFF;
    private const uint HeaderLength = 8;

    /// <summary>Writes the text in a block of its own, and returns where.</summary>
    public static uint Write(FakeMemory memory, string value)
    {
        var text = memory.Allocate(HeaderLength + (2 * ((uint)value.Length + 1)));
        WriteInto(memory, text, value);
        return text;
    }

    /// <summary>Writes the text over the `String` at `text`, which has room for it.</summary>
    public static void WriteInto(FakeMemory memory, uint text, string value)
    {
        var characters = TextBoxGame.Page(value);
        memory.WriteUInt16(text + 0, 64);
        memory.WriteUInt16(text + 2, (ushort)characters.Count);
        memory.WriteUInt16(text + 4, Integrity1);
        memory.WriteUInt16(text + 6, Integrity2);
        for (var c = 0; c < characters.Count; c++)
        {
            memory.WriteUInt16(text + 8 + (2 * (uint)c), characters[c]);
        }

        memory.WriteUInt16(text + 8 + (2 * (uint)characters.Count), Terminator);
    }
}
