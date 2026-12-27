namespace AccessiblePlatinum.Core;

/// <summary>
/// The Yes/No the team screen asks before swapping a held item: a `Menu` of the application, with its window outside
/// it, drawn on the application's layers (docs/implementation/party-screen.md).
/// </summary>
internal static class TeamYesNo
{
    private const uint SwapItemState = 10;

    // PartyMenuApplication: its BgConfig and its Menu (pointers).
    private const uint BgConfigOffset = 0x00;
    private const uint MenuOffset = 0x700;

    /// <summary>The Yes/No the team screen has open; null when there is none, or when anything can't be read.</summary>
    public static ListView? Find(IMemory memory, AddressTable addresses) =>
        TeamScreen.FindApplication(memory, addresses) is var (screen, _)
            && screen.State == SwapItemState
            && MainRam.TryReadPointer(memory, screen.Data + BgConfigOffset, out var bgConfig)
            && MainRam.TryReadPointer(memory, screen.Data + MenuOffset, out var menu)
            ? YesNoMenus.Read(memory, menu, bgConfig)
            : null;
}
