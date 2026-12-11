namespace AccessiblePlatinum.Core;

/// <summary>
/// A shop of the overworld as the game keeps it (pret/pokeplatinum, commit 79f40c4: include/overlay007/shop_menu.h,
/// src/overlay007/shop_menu.c): the running task's data is the shop's `ShopMenu`. It has no magic number: its
/// BgConfig, the window a menu or list is drawn in and its state tell it apart (docs/implementation/shop-menu.md).
/// </summary>
internal static class ShopScreen
{
    // ShopMenu: the overworld's BgConfig (a pointer), windows[0], listMenu and choiceMenu (pointers), trainerInfo
    // (a pointer, whose money is 4 bytes at 0x14), the number of items, the state and the kind of mart.
    private const int BgConfigOffset = 0x000;
    private const uint WindowOffset = 0x008;
    private const int ListMenuOffset = 0x078;
    private const int ChoiceMenuOffset = 0x080;
    private const int TrainerOffset = 0x20C;
    private const int ItemsCountOffset = 0x230;
    private const int StateOffset = 0x233;
    private const int MartTypeOffset = 0x245;
    private const int Length = 0x246;
    private const uint MoneyOffset = 0x14;

    // The states with input on screen, and the last one the shop has.
    private const byte ClerkMenuState = 1;
    private const byte ListState = 4;
    private const byte LastState = 20;

    private const byte ItemsForMoney = 0;
    private const int ClerkOptions = 3;

    // Each option of the list is a pointer to its text and its value: the item, or this for the entry that leaves.
    private const uint OptionSize = 8;
    private const uint OptionValueOffset = 4;
    private const uint LeaveValue = 0xFFFFFFFE;

    /// <summary>The shop on screen; null when there is none that sells items for money, or when anything can't be read.</summary>
    public static ShopView? Find(IMemory memory, AddressTable addresses)
    {
        var bytes = new byte[Length];
        if (!OverworldTask.TryFind(memory, addresses, out var fieldSystem, out var shop)
            || !OverworldTask.TryReadBgConfig(memory, fieldSystem, out var bgConfig)
            || !MainRam.Contains(shop) || !memory.TryReadBytes(shop, bytes)
            || LittleEndian.UInt32(bytes, BgConfigOffset) != bgConfig
            || bytes[MartTypeOffset] != ItemsForMoney || bytes[StateOffset] > LastState)
        {
            return null;
        }

        var money = new byte[4];
        var trainer = LittleEndian.UInt32(bytes, TrainerOffset);
        if (!MainRam.Contains(trainer) || !memory.TryReadBytes(trainer + MoneyOffset, money))
        {
            return null;
        }

        var state = bytes[StateOffset];
        var window = shop + WindowOffset;
        var clerkMenu = state == ClerkMenuState
            ? ReadClerkMenu(memory, LittleEndian.UInt32(bytes, ChoiceMenuOffset), window)
            : null;
        var onSale = state == ListState
            ? ReadList(memory, LittleEndian.UInt32(bytes, ListMenuOffset), window, bytes[ItemsCountOffset])
            : null;
        return new ShopView(LittleEndian.UInt32(money, 0), state, clerkMenu, onSale);
    }

    private static ListView? ReadClerkMenu(IMemory memory, uint address, uint window)
    {
        if (Menus.Read(memory, address) is not { } menu
            || menu.Window != window || menu.Count != ClerkOptions || menu.CursorPos >= ClerkOptions
            || !MainRam.Contains(menu.Choices)
            || StringLists.ReadOption(memory, menu.Choices, menu.CursorPos) is not { } characters)
        {
            return null;
        }

        return new ListView(menu.Window, menu.Choices, ClerkOptions, menu.CursorPos, characters);
    }

    private static ShopList? ReadList(IMemory memory, uint address, uint window, int itemsCount)
    {
        var value = new byte[4];
        if (ListMenus.Read(memory, address) is not { } list
            || list.WindowAddress != window || list.Count != itemsCount + 1
            || !memory.TryReadBytes(list.OptionsAddress + (OptionSize * (uint)list.Selected) + OptionValueOffset, value))
        {
            return null;
        }

        var item = LittleEndian.UInt32(value, 0);
        return new ShopList(list, item == LeaveValue ? null : (int)item);
    }
}
