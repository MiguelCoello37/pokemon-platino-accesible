using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A menu's options as the game keeps them, for the fakes of the lists and the
/// start menu: a `StringList`, 8 bytes per option, its String (a pointer) and then
/// its value. Plain numbers, as in every fake.
/// </summary>
public static class FakeOptions
{
    /// <summary>Writes the options at `address`, and their texts, each in a block of its own.</summary>
    public static void Write(FakeMemory memory, uint address, IReadOnlyList<string> options)
    {
        for (var i = 0; i < options.Count; i++)
        {
            memory.WriteUInt32(address + (8 * (uint)i), FakeStrings.Write(memory, options[i]));
            memory.WriteUInt32(address + (8 * (uint)i) + 4, (uint)(i + 1));
        }
    }
}
