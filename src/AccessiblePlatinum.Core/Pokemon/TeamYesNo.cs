namespace AccessiblePlatinum.Core;

/// <summary>
/// The Yes/No the team screen asks, as before swapping a held item or forgetting a move: a `Menu` of the application, with its window outside
/// it, drawn on the application's layers (docs/implementation/party-screen.md).
/// </summary>
internal static class TeamYesNo
{
    // To swap an item; and to teach, to forget, to give up and, in a trade, over a ball capsule.
    private const uint SwapItemState = 10;
    private const uint YesNoState = 27;

    // PartyMenuApplication: its BgConfig and its Menu (pointers).
    private const uint BgConfigOffset = 0x00;
    private const uint MenuOffset = 0x700;

    /// <summary>The Yes/No the team screen has open; null when there is none, or when anything can't be read.</summary>
    public static ListView? Find(IMemory memory, AddressTable addresses) =>
        TeamScreen.FindApplication(memory, addresses) is var (screen, _)
            && screen.State is SwapItemState or YesNoState
            && MainRam.TryReadPointer(memory, screen.Data + BgConfigOffset, out var bgConfig)
            && MainRam.TryReadPointer(memory, screen.Data + MenuOffset, out var menu)
            ? YesNoMenus.Read(memory, menu, bgConfig)
            : null;
}
