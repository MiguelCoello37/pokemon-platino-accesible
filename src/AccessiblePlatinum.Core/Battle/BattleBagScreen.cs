using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The Bag opened from a battle's actions menu, on the touch screen (src/battle_sub_menus/battle_bag*.c in
/// pret/pokeplatinum, commit 79f40c4). It is found through the main task manager, by its argument: the battle's subscreen
/// pointer isn't written when it opens, and leads to it only when the heap gives it the place the subscreen had. Offsets
/// traced in the Spanish Platinum (docs/implementation/battle-bag-screen.md).
/// </summary>
internal static class BattleBagScreen
{
    // BattleSystem: the background settings (`BgConfig`, a pointer) that its screens draw with.
    private const uint BattleBackgroundOffset = 0x04;

    // BattleBag: its context, the battle's background settings and its cursor (pointers); the items, five pockets of 36 of
    // four bytes each; then the state, the one it is changing to, the screen and the pocket shown, the pockets' item counts
    // and last pages.
    private const uint ContextOffset = 0x00;
    private const uint BackgroundOffset = 0x04;
    private const uint CursorPointerOffset = 0x34;
    private const uint ItemsOffset = 0x3C;
    private const uint StateOffset = 0x114A;
    private const int StateLength = 15;
    private const int StateIndex = 0;
    private const int ScreenIndex = 2;
    private const int PocketIndex = 3;
    private const int CountsIndex = 5;
    private const int LastPagesIndex = 10;
    private const int SlotsPerPocket = 36;
    private const int SlotLength = 4;
    private const int QuantityOffset = 2;
    private const int PagesPerPocket = SlotsPerPocket / BattleBagView.PlacesPerPage;

    // The cursor: whether it shows (+0x08, a byte), and its position (+0x09).
    private const uint CursorOffset = 0x08;
    private const int CursorLength = 2;
    private const int CursorShownIndex = 0;
    private const int CursorPositionIndex = 1;

    // BattleBagContext: the battle (a pointer); the item used last (a u16); each pocket's selected place and page.
    private const uint BattleOffset = 0x00;
    private const uint LastUsedItemOffset = 0x20;
    private const uint PlacesOffset = 0x27;
    private const uint PagesOffset = 0x2C;

    private const byte FirstState = 1;
    private const byte PocketState = 2;
    private const byte SheetState = 3;
    private const byte PrintingState = 9;
    private const byte WaitingState = 10;
    private const byte FirstClosingState = 13;
    private const byte LastClosingState = 14;
    private const byte FirstScreen = 0;
    private const byte PocketScreen = 1;
    private const byte SheetScreen = 2;

    /// <summary>The Bag over the battle on screen; null when there is none or it can't be read.</summary>
    public static BattleBagView? Find(IMemory memory, AddressTable addresses)
    {
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var battle)
            || !MainRam.TryReadPointer(memory, battle + BattleBackgroundOffset, out var background))
        {
            return null;
        }

        foreach (var bag in MainTasks.Arguments(memory, addresses))
        {
            // The context alone doesn't tell the Bag: another task's argument starts with the battle's subscreen, which
            // points back to the battle too.
            if (MainRam.TryReadPointer(memory, bag + ContextOffset, out var context)
                && MainRam.TryReadPointer(memory, context + BattleOffset, out var owner)
                && owner == battle
                && MainRam.TryReadPointer(memory, bag + BackgroundOffset, out var bagBackground)
                && bagBackground == background)
            {
                return Read(memory, bag, context);
            }
        }

        return null;
    }

    // A frame that can't be read, as the game rewrites its memory, is not the screen going away.
    private static BattleBagView Unreadable => Of(BattleBagShown.Unreadable, closing: false);

    private static BattleBagView Of(BattleBagShown shown, bool closing) =>
        new(shown, closing, null, 0, 0, 0, 0, [], default, 0);

    private static BattleBagView Read(IMemory memory, uint bag, uint context)
    {
        var state = new byte[StateLength];
        if (!memory.TryReadBytes(bag + StateOffset, state))
        {
            return Unreadable;
        }

        var current = state[StateIndex];
        var shown = (current, state[ScreenIndex]) switch
        {
            (FirstState, FirstScreen) => BattleBagShown.First,
            (PocketState, PocketScreen) => BattleBagShown.Pocket,
            (SheetState, SheetScreen) => BattleBagShown.Sheet,
            (PrintingState or WaitingState, SheetScreen) => BattleBagShown.Message,
            _ => BattleBagShown.Neither,
        };
        var closing = current is FirstClosingState or LastClosingState;
        if (shown == BattleBagShown.Neither || closing)
        {
            return Of(BattleBagShown.Neither, closing);
        }

        if (shown == BattleBagShown.Message)
        {
            return Of(shown, closing: false);
        }

        return TryRead(memory, bag, context, shown, state, out var view) ? view : Unreadable;
    }

    private static bool TryRead(IMemory memory, uint bag, uint context, BattleBagShown shown, byte[] state, out BattleBagView view)
    {
        view = Unreadable;
        var pocket = state[PocketIndex];
        var lastUsed = new byte[sizeof(ushort)];
        if (!TryReadCursor(memory, bag, shown, out var cursor) || !memory.TryReadBytes(context + LastUsedItemOffset, lastUsed))
        {
            return false;
        }

        var lastUsedItem = LittleEndian.UInt16(lastUsed, 0);
        if (shown == BattleBagShown.First)
        {
            view = new BattleBagView(shown, false, cursor, 0, 0, 0, 0, [], default, lastUsedItem);
            return true;
        }

        if (pocket >= BattleBagView.PocketCount)
        {
            return false;
        }

        var (count, lastPage) = (state[CountsIndex + pocket], state[LastPagesIndex + pocket]);
        if (count > SlotsPerPocket || lastPage >= PagesPerPocket
            || !memory.TryReadByte(context + PagesOffset + (uint)pocket, out var page) || page > lastPage
            || !memory.TryReadByte(context + PlacesOffset + (uint)pocket, out var place) || place >= BattleBagView.PlacesPerPage
            || !TryReadItems(memory, bag, pocket, page, out var items))
        {
            return false;
        }

        view = new BattleBagView(shown, false, cursor, pocket, page, lastPage, count, items,
            shown == BattleBagShown.Sheet ? items[place] : default, lastUsedItem);
        return true;
    }

    private static bool TryReadItems(IMemory memory, uint bag, int pocket, int page, out List<BattleBagItem> items)
    {
        items = [];
        var bytes = new byte[BattleBagView.PlacesPerPage * SlotLength];
        var first = bag + ItemsOffset + (uint)((((pocket * SlotsPerPocket) + (page * BattleBagView.PlacesPerPage)) * SlotLength));
        if (!memory.TryReadBytes(first, bytes))
        {
            return false;
        }

        for (var place = 0; place < BattleBagView.PlacesPerPage; place++)
        {
            items.Add(new BattleBagItem(LittleEndian.UInt16(bytes, place * SlotLength), LittleEndian.UInt16(bytes, (place * SlotLength) + QuantityOffset)));
        }

        return true;
    }

    private static bool TryReadCursor(IMemory memory, uint bag, BattleBagShown shown, out int? cursor)
    {
        cursor = null;
        var bytes = new byte[CursorLength];
        if (!MainRam.TryReadPointer(memory, bag + CursorPointerOffset, out var address)
            || !memory.TryReadBytes(address + CursorOffset, bytes))
        {
            return false;
        }

        if (bytes[CursorShownIndex] == 0)
        {
            return true;
        }

        cursor = bytes[CursorPositionIndex];
        return cursor <= shown switch
        {
            BattleBagShown.First => BattleBagView.FirstScreenGoBack,
            BattleBagShown.Pocket => BattleBagView.PocketGoBack,
            _ => BattleBagView.SheetGoBack,
        };
    }
}
