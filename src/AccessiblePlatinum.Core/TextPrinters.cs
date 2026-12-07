namespace AccessiblePlatinum.Core;

/// <summary>What a text printer is writing: its text, where it has got to, and whether it waits for A.</summary>
internal sealed class TextPrinterView
{
    public TextPrinterView(uint textAddress, ushort[] characters, int nextIndex, bool waiting)
    {
        TextAddress = textAddress;
        Characters = characters;
        NextIndex = nextIndex;
        Waiting = waiting;
    }

    /// <summary>Where the text starts in the game's memory.</summary>
    public uint TextAddress { get; }

    public ushort[] Characters { get; }

    /// <summary>The index of the next character to write; the length when the text is done.</summary>
    public int NextIndex { get; }

    public bool Waiting { get; }
}

/// <summary>
/// The game's layout of its text printers, the same in every ROM version
/// (pret/pokeplatinum: src/text.c, src/render_text.c, include/render_text.h,
/// include/string_gf.h, include/sys_task_manager.h).
/// </summary>
internal static class TextPrinters
{
    public const int SlotCount = 8;

    private const uint MainRamStart = 0x02000000;
    private const uint MainRamEnd = 0x023FFFFF;

    // SysTask.param: the text printer.
    private const uint TaskPrinterOffset = 0x10;

    // TextPrinter: the next character (a pointer), the state and the slot.
    private const uint PrinterNextCharacterOffset = 0x00;
    private const uint PrinterStateOffset = 0x28;
    private const uint PrinterIdOffset = 0x2C;
    private const byte FirstWaitingState = 1;
    private const byte LastWaitingState = 3;

    // String: the length, the integrity value, then the characters, 2 bytes each.
    private const int StringLengthOffset = 2;
    private const int StringIntegrityOffset = 4;
    private const int StringCharactersOffset = 8;
    private const uint StringIntegrity = 0xB6F8D2EC;
    private const int MaxCharacters = 1024;
    private const int CharacterSize = 2;

    private const int PointerSize = 4;

    /// <summary>
    /// What the text printer in the slot is writing; null when the slot is free,
    /// or nothing in memory looks like a text box yet, as at boot.
    /// </summary>
    public static TextPrinterView? Read(IMemory memory, AddressTable addresses, int slot)
    {
        if (!ReadPointer(memory, addresses.TextPrinterSlots + (uint)(slot * PointerSize), out var task)
            || !ReadPointer(memory, task + TaskPrinterOffset, out var printer)
            || !ReadPointer(memory, printer + PrinterNextCharacterOffset, out var next)
            || !ReadByte(memory, printer + PrinterStateOffset, out var state)
            || !ReadByte(memory, printer + PrinterIdOffset, out var id)
            || id != slot)
        {
            return null;
        }

        return ReadText(memory, next, waiting: state >= FirstWaitingState && state <= LastWaitingState);
    }

    private static TextPrinterView? ReadText(IMemory memory, uint next, bool waiting)
    {
        // The text starts at the nearest integrity value before the pointer, within the largest text the game allocates.
        var blockLength = (uint)(MaxCharacters * CharacterSize + StringCharactersOffset);
        var blockStart = next - MainRamStart > blockLength ? next - blockLength : MainRamStart;
        var block = new byte[next - blockStart];
        if (!memory.TryReadBytes(blockStart, block))
        {
            return null;
        }

        for (var at = block.Length - sizeof(uint); at >= StringIntegrityOffset; at--)
        {
            if (LittleEndian(block, at, sizeof(uint)) == StringIntegrity)
            {
                return ReadFrom(memory, blockStart + (uint)(at - StringIntegrityOffset), next, block, at, waiting);
            }
        }

        return null;
    }

    private static TextPrinterView? ReadFrom(IMemory memory, uint text, uint next, byte[] block, int integrityAt, bool waiting)
    {
        var length = (int)LittleEndian(block, integrityAt - StringIntegrityOffset + StringLengthOffset, sizeof(ushort));
        var written = (int)(next - (text + StringCharactersOffset));
        if (length > MaxCharacters || written % CharacterSize != 0 || written / CharacterSize > length)
        {
            return null;
        }

        var bytes = new byte[length * CharacterSize];
        if (!memory.TryReadBytes(text + StringCharactersOffset, bytes))
        {
            return null;
        }

        var characters = new ushort[length];
        for (var i = 0; i < length; i++)
        {
            characters[i] = (ushort)LittleEndian(bytes, i * CharacterSize, sizeof(ushort));
        }

        return new TextPrinterView(text, characters, written / CharacterSize, waiting);
    }

    private static bool ReadPointer(IMemory memory, uint address, out uint pointer)
    {
        var bytes = new byte[PointerSize];
        if (memory.TryReadBytes(address, bytes))
        {
            pointer = LittleEndian(bytes, 0, PointerSize);
            return pointer >= MainRamStart && pointer <= MainRamEnd;
        }

        pointer = 0;
        return false;
    }

    private static bool ReadByte(IMemory memory, uint address, out byte value) => memory.TryReadByte(address, out value);

    private static uint LittleEndian(byte[] bytes, int offset, int size)
    {
        uint value = 0;
        for (var i = size - 1; i >= 0; i--)
        {
            value = (value << 8) | bytes[offset + i];
        }

        return value;
    }
}
