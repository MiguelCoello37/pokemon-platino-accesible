namespace AccessiblePlatinum.Core;

/// <summary>The main menu (`MainMenuAppData`; pret/pokeplatinum, src/main_menu/main_menu.c; docs/implementation/main-menu.md).</summary>
internal static class MainMenuScreen
{
    private const uint AdvanceGameOffset = 0x24;
    private const uint FocusedOffset = 0x54;
    private const uint OptionsOffset = 0xDC;
    private const uint AlertsStateOffset = 0x12C;
    private const uint AlertsPendingOffset = 0x130;
    private const int OptionCount = 8;
    private const int ValueSize = 4;

    private const uint StateTakingKeys = 5;
    private const uint StateWarning = 6;
    private const uint AlertsNone = 15;
    private const uint AlertsWarning = 18;

    /// <summary>What is on screen; null when the menu isn't, is loading, fading or leaving, or can't be read.</summary>
    public static MainMenuView? Find(IMemory memory, AddressTable addresses)
    {
        if (RunningApplication.Find(memory, addresses, addresses.MainMenu) is not { } application
            || application.State is not (StateTakingKeys or StateWarning))
        {
            return null;
        }

        var (state, data) = application;
        if (Value(memory, data + AlertsStateOffset) is not { } alerts
            || Value(memory, data + AlertsPendingOffset) is not { } pending)
        {
            return null;
        }

        if (state == StateWarning)
        {
            return new MainMenuView(alerts == AlertsWarning ? MainMenuPhase.Warning : MainMenuPhase.Between, data);
        }

        return alerts == AlertsNone && pending == 0 ? FindOption(memory, data) : new MainMenuView(MainMenuPhase.Between, data);
    }

    private static MainMenuView? FindOption(IMemory memory, uint data)
    {
        var shown = new byte[OptionCount * ValueSize];
        if (Value(memory, data + FocusedOffset) is not { } focused || focused >= OptionCount
            || Value(memory, data + AdvanceGameOffset) is not { } advance || advance > (uint)AdvanceGame.Emerald
            || !memory.TryReadBytes(data + OptionsOffset, shown))
        {
            return null;
        }

        var position = 0;
        var count = 0;
        for (var option = 0; option < OptionCount; option++)
        {
            if (LittleEndian.UInt32(shown, option * ValueSize) == 0)
            {
                continue;
            }

            count++;
            if (option == focused)
            {
                position = count;
            }
        }

        var selected = (MainMenuOption)focused;
        if (position == 0 || (selected == MainMenuOption.AdvanceGame && advance == (uint)AdvanceGame.None))
        {
            return null;
        }

        return new MainMenuView(MainMenuPhase.Option, data, selected, (AdvanceGame)advance, position, count);
    }

    private static uint? Value(IMemory memory, uint address)
    {
        var bytes = new byte[ValueSize];
        return memory.TryReadBytes(address, bytes) ? LittleEndian.UInt32(bytes, 0) : null;
    }
}
