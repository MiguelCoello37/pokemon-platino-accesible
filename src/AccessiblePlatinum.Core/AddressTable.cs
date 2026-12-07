namespace AccessiblePlatinum.Core;

/// <summary>
/// Where things live in one ROM version's memory. One entry for each thing a
/// story needs to read; each entry is named, and cites where it comes from.
/// </summary>
public sealed class AddressTable
{
    public AddressTable(uint textPrinterSlots, uint pressedButtons)
    {
        TextPrinterSlots = textPrinterSlots;
        PressedButtons = pressedButtons;
    }

    /// <summary>
    /// The game's eight text printer slots (`sTextPrinterTasks` in pret/pokeplatinum's
    /// src/text.c): each holds the address of a text printer's task, or 0 when free.
    /// </summary>
    public uint TextPrinterSlots { get; }

    /// <summary>The buttons the game sees pressed on this frame (`gSystem.pressedKeys`).</summary>
    public uint PressedButtons { get; }
}
