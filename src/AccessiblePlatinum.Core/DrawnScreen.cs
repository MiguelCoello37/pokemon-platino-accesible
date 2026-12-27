namespace AccessiblePlatinum.Core;

/// <summary>
/// A screen told by the function that draws it, whoever opened it: the overworld's child is another application
/// after a battle (docs/implementation/pokemon-data-screen.md).
/// </summary>
internal static class DrawnScreen
{
    /// <summary>The running screen's data when `drawing` is what draws it; null with another function, with none or when it can't be read.</summary>
    public static uint? Find(IMemory memory, AddressTable addresses, uint drawing) =>
        MainRam.TryReadPointer(memory, addresses.ScreenDrawing, out var drawn) && drawn == drawing
            && MainRam.TryReadPointer(memory, addresses.ScreenData, out var data)
            ? data
            : null;
}
