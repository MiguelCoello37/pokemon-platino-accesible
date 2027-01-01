namespace AccessiblePlatinum.Core;

/// <summary>What a text printer is writing: its text, where it has got to, whether it waits for A, and where its text box is.</summary>
internal sealed class TextPrinterView
{
    public TextPrinterView(uint textAddress, ushort[] characters, int nextIndex, bool waiting, uint windowAddress)
    {
        TextAddress = textAddress;
        Characters = characters;
        NextIndex = nextIndex;
        Waiting = waiting;
        WindowAddress = windowAddress;
    }

    /// <summary>Where the text starts in the game's memory.</summary>
    public uint TextAddress { get; }

    public ushort[] Characters { get; }

    /// <summary>The index of the next character to write; the length when the text is done.</summary>
    public int NextIndex { get; }

    public bool Waiting { get; }

    /// <summary>The address of the window the printer writes in: where its text box is. 0 when it can't be read.</summary>
    public uint WindowAddress { get; }
}

/// <summary>
/// The game's layout of its text printers, the same in every ROM version
/// (pret/pokeplatinum: src/text.c, src/render_text.c, include/render_text.h,
/// include/sys_task_manager.h); the text itself is a <see cref="GameString"/>.
/// </summary>
internal static class TextPrinters
{
    public const int SlotCount = 8;

    // SysTask.param: the text printer.
    private const uint TaskPrinterOffset = 0x10;

    // TextPrinter: the next character (a pointer), its window (a pointer), the state and the slot.
    private const uint PrinterNextCharacterOffset = 0x00;
    private const uint PrinterWindowOffset = 0x04;
    private const uint PrinterStateOffset = 0x28;
    private const uint PrinterIdOffset = 0x2C;
    private const byte FirstWaitingState = 1;
    private const byte LastWaitingState = 3;

    private const int PointerSize = 4;

    /// <summary>
    /// What the text printer in the slot is writing; null when the slot is free,
    /// or nothing in memory looks like a text box yet, as at boot.
    /// </summary>
    public static TextPrinterView? Read(IMemory memory, AddressTable addresses, int slot)
    {
        if (!MainRam.TryReadPointer(memory, addresses.TextPrinterSlots + (uint)(slot * PointerSize), out var task)
            || !MainRam.TryReadPointer(memory, task + TaskPrinterOffset, out var printer)
            || !MainRam.TryReadPointer(memory, printer + PrinterNextCharacterOffset, out var next)
            || !memory.TryReadByte(printer + PrinterStateOffset, out var state)
            || !memory.TryReadByte(printer + PrinterIdOffset, out var id)
            || id != slot)
        {
            return null;
        }

        // A window that can't be read leaves the page without a place; the text is still read.
        var window = MainRam.TryReadPointer(memory, printer + PrinterWindowOffset, out var address) ? address : 0;
        return ReadText(memory, next, waiting: state >= FirstWaitingState && state <= LastWaitingState, window);
    }

    private static TextPrinterView? ReadText(IMemory memory, uint next, bool waiting, uint window)
    {
        // The text starts at the nearest integrity value before the pointer, within the largest text the game allocates.
        var blockLength = (uint)(GameString.MaxCharacters * GameString.CharacterSize + GameString.CharactersOffset);
        var blockStart = next - MainRam.Start > blockLength ? next - blockLength : MainRam.Start;
        var block = new byte[next - blockStart];
        if (!memory.TryReadBytes(blockStart, block))
        {
            return null;
        }

        for (var at = block.Length - sizeof(uint); at >= GameString.IntegrityOffset; at--)
        {
            if (LittleEndian.UInt32(block, at) == GameString.Integrity)
            {
                return ReadFrom(memory, blockStart + (uint)(at - GameString.IntegrityOffset), next, waiting, window);
            }
        }

        return null;
    }

    private static TextPrinterView? ReadFrom(IMemory memory, uint text, uint next, bool waiting, uint window)
    {
        var characters = GameString.Read(memory, text);
        var written = (int)(next - (text + GameString.CharactersOffset));
        if (characters is null || written % GameString.CharacterSize != 0 || written / GameString.CharacterSize > characters.Length)
        {
            return null;
        }

        return new TextPrinterView(text, characters, written / GameString.CharacterSize, waiting, window);
    }
}
