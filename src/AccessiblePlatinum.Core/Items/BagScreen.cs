namespace AccessiblePlatinum.Core;

/// <summary>
/// The Bag as the game keeps it (pret/pokeplatinum, commit 79f40c4: include/applications/bag/defs.h,
/// include/bag_context.h, include/bag.h, src/field_system.c, src/applications/bag/main.c). While it is open
/// the running screen's data is its `BagController`, but the state of the Bag is in its `ApplicationManager`,
/// which only the `FieldSystem` leads to (plan core/st-27, section 1), through the PC's or the Poffins' application
/// when one of them runs it (plan core/st-86, section 1). Traced in the Spanish Platinum only.
/// </summary>
internal static class BagScreen
{
    // The Bag's states that matter (traced on 2026-12-08).
    private const uint ListAppearing = 0;
    private const uint ListShown = 1;
    private const uint ChangingPocketState = 2;
    private const uint GivingList = 14;
    private const uint PlantingList = 23;
    private const uint Closing = 24;

    // BagController: the list's window is inside it; the BagContext and the Bag (pointers); the list and its entries (pointers).
    private const uint WindowOffset = 0x04;
    private const uint ContextOffset = 0xC4;
    private const uint BagOffset = 0xC8;
    private const uint ListOffset = 0x15C;
    private const uint EntriesOffset = 0x160;

    // BagContext: 8 pockets of 12 bytes from 0x04: the items (a pointer), the pocket's number (at 8) and its list's entries (at 9);
    // then the current pocket's index and the mode, 0 for the Bag of the start menu. 
    private const int SaveDataOffset = 0x00;
    private const int PocketsOffset = 0x04;
    private const int PocketSize = 12;
    private const int PocketCount = 8;
    private const int PocketNumberOffset = 8;
    private const int PocketEntriesOffset = 9;
    private const int CurrentPocketOffset = 0x64;
    private const int ModeOffset = 0x65;
    private const int ContextLength = 0x66;
    private const byte StartMenuMode = 0;

    // The other modes that open it to choose one item (plan core/st-86, section 1); selling and cooking with others aren't read.
    private const byte GiveMode = 1;
    private const byte PlantMode = 3;
    private const byte CookPoffinsMode = 4;

    // Where the PC's and the Poffins' application keep the manager of the Bag they run, in their data.
    private const uint PcBagManagerOffset = 0x210;
    private const uint PoffinBagManagerOffset = 0x1C;

    // The list has an empty entry first, the one that closes the Bag after the items, and another empty one.
    private const int ExtraEntries = 3;

    // BagItem: the item and the quantity (2 bytes each); Bag: the key item on the Y button (4 bytes).
    private const int BagItemSize = 4;
    private const uint RegisteredItemOffset = 0x770;

    /// <summary>
    /// The Bag of the start menu, or one opened to choose an item; null when there is none, when it is closing or
    /// opened for something else, or when anything can't be read. Its list is null in every state but those that show it.
    /// </summary>
    public static BagView? Find(IMemory memory, AddressTable addresses)
    {
        var context = new byte[ContextLength];
        var found = Read(memory, OverworldApplication.Find(memory, addresses), context)
            ?? Read(memory, OverworldApplication.FindInChild(memory, addresses, PcBagManagerOffset), context)
            ?? Read(memory, OverworldApplication.FindInChild(memory, addresses, PoffinBagManagerOffset), context);
        if (found is not { } application
            || context[ModeOffset] is not (StartMenuMode or GiveMode or PlantMode or CookPoffinsMode))
        {
            return null;
        }

        var controller = application.Data;
        var state = application.State;
        if (state == Closing || context[CurrentPocketOffset] >= PocketCount)
        {
            return null;
        }

        var slot = PocketsOffset + (PocketSize * context[CurrentPocketOffset]);
        if (context[slot + PocketNumberOffset] >= PocketCount)
        {
            return null;
        }

        var showsList = state is ListShown or GivingList or PlantingList;
        var list = showsList || state == ListAppearing
            ? ReadList(memory, controller, context, slot)
            : null;
        var changingPocket = state == ChangingPocketState || (showsList && list is null);
        var savedGame = new SavedGame(memory, LittleEndian.UInt32(context, SaveDataOffset));
        return new BagView(list, changingPocket, context[ModeOffset] == CookPoffinsMode, savedGame);
    }

    // The application, when it is a Bag: its data, the controller, and its arguments point to the same context, read into `context`.
    private static OverworldApplication? Read(IMemory memory, OverworldApplication? application, byte[] context) =>
        application is not null
            && MainRam.TryReadPointer(memory, application.Data + ContextOffset, out var bagContext)
            && application.Arguments == bagContext
            && memory.TryReadBytes(bagContext, context)
            ? application
            : null;

    private static BagList? ReadList(IMemory memory, uint controller, byte[] context, int slot)
    {
        // The byte is how many entries the pocket's list has, the three extra ones included: a trace of the game's
        // empty Medicine pocket found 3, and the list's count the same (plan core/st-27, section 9).
        var entryCount = context[slot + PocketEntriesOffset];
        var itemCount = entryCount - ExtraEntries;
        if (!MainRam.TryReadPointer(memory, controller + ListOffset, out var list)
            || !MainRam.TryReadPointer(memory, controller + EntriesOffset, out var entries)
            || ListMenus.Read(memory, list) is not { } view
            || view.WindowAddress != controller + WindowOffset
            || view.OptionsAddress != entries
            || itemCount < 0 || view.Count != entryCount
            || view.Selected < 1 || view.Selected > itemCount + 1)
        {
            return null;
        }

        var pocket = (Pocket)context[slot + PocketNumberOffset];
        var selected = view.Selected - 1;
        if (selected == itemCount)
        {
            return new BagList(pocket, itemCount, selected, 0, 0, false, view.SelectedCharacters);
        }

        var bytes = new byte[BagItemSize];
        var registered = new byte[4];
        var items = LittleEndian.UInt32(context, slot);
        if (!MainRam.Contains(items)
            || !memory.TryReadBytes(items + (uint)(BagItemSize * selected), bytes)
            || !MainRam.TryReadPointer(memory, controller + BagOffset, out var bag)
            || !memory.TryReadBytes(bag + RegisteredItemOffset, registered))
        {
            return null;
        }

        var item = LittleEndian.UInt16(bytes, 0);
        return new BagList(pocket, itemCount, selected, item, LittleEndian.UInt16(bytes, 2), item != 0 && LittleEndian.UInt32(registered, 0) == item, view.SelectedCharacters);
    }
}
