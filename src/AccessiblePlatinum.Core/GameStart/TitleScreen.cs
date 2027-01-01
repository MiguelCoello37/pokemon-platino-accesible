namespace AccessiblePlatinum.Core;

/// <summary>The title screen (pret/pokeplatinum, src/applications/title_screen.c; docs/implementation/main-menu.md).</summary>
internal static class TitleScreen
{
    // While "PULSA START" is asked for; its blinking changes no state.
    private const uint StateAsking = 3;

    public static bool IsAsking(IMemory memory, AddressTable addresses) =>
        RunningApplication.Find(memory, addresses, addresses.TitleScreen) is { State: StateAsking };
}
