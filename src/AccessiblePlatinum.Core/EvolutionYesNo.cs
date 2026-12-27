namespace AccessiblePlatinum.Core;

/// <summary>
/// The Yes/No of an evolution, which is the running screen (`EvolutionData`, pret/pokeplatinum, commit 79f40c4:
/// include/evolution.h; docs/implementation/pokemon-data-screen.md).
/// </summary>
internal static class EvolutionYesNo
{
    private const uint BgConfigOffset = 0x00;
    private const uint MenuOffset = 0x40;

    /// <summary>The Yes/No the evolution has open; null when there is none, or when anything can't be read.</summary>
    public static ListView? Find(IMemory memory, AddressTable addresses) =>
        DrawnScreen.Find(memory, addresses, addresses.EvolutionDrawing) is { } evolution
            && MainRam.TryReadPointer(memory, evolution + BgConfigOffset, out var bgConfig)
            && MainRam.TryReadPointer(memory, evolution + MenuOffset, out var menu)
            ? YesNoMenus.Read(memory, menu, bgConfig)
            : null;
}
