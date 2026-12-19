namespace AccessiblePlatinum.Core;

/// <summary>
/// The screen where a battling Pokémon forgets a move to learn another. It is a task over the battle, told by
/// its argument, a `BattleParty` whose context is the battle's and is learning a move
/// (src/battle_sub_menus/battle_party.c in pret/pokeplatinum, commit 79f40c4). Offsets traced in the Spanish
/// Platinum (docs/implementation/forget-move-screen.md).
/// </summary>
internal static class ForgetMoveScreen
{
    // A Pokémon of the party has its four moves from +0x30.
    private const uint MovesOffset = 0x30;
    private const uint MoveLength = 8;
    private const uint PokemonOffset = BattlePartyTask.PokemonOffset;
    private const uint PokemonLength = BattlePartyTask.PokemonLength;
    private const uint StateOffset = BattlePartyTask.StateOffset;
    private const uint CursorPointerOffset = BattlePartyTask.CursorPointerOffset;
    private const int StateLength = BattlePartyTask.StateLength;
    private const int PartySize = 6;

    // A move of a Pokémon: its number (2 bytes), PP left and maximum PP.
    private const int MoveFieldsLength = 4;
    private const int PpLeftOffset = 2;
    private const int PpMaximumOffset = 3;

    // BattlePartyContext.
    private const uint PartySlotOffset = 0x11;
    private const uint MoveToLearnOffset = 0x24;
    private const uint ChosenSlotOffset = 0x34;
    private static readonly byte[] LearningMode = [3];

    private const uint CursorOffset = BattlePartyTask.CursorOffset;
    private const byte ChangingState = BattlePartyTask.ChangingState;
    private const byte FirstClosingState = BattlePartyTask.FirstClosingState;
    private const byte LastClosingState = BattlePartyTask.LastClosingState;

    private const byte ListState = 19;
    private const byte SheetState = 20;
    private const byte ListScreen = 6;
    private const byte SheetScreen = 7;

    /// <summary>The screen over the battle on screen; null when there is none or it can't be read.</summary>
    public static ForgetMoveView? Find(IMemory memory, AddressTable addresses)
    {
        return BattlePartyTask.Find(memory, addresses, LearningMode) is { } found ? Read(memory, found.Party, found.Context) : null;
    }

    private static ForgetMoveView? Read(IMemory memory, uint party, uint context)
    {
        // The state, the one it is changing to and the screen follow one another.
        var state = new byte[StateLength];
        if (!memory.TryReadBytes(party + StateOffset, state))
        {
            return null;
        }
        var (current, next, screen) = (state[0], state[1], state[2]);
        var closing = current is FirstClosingState or LastClosingState || (current == ChangingState && next == FirstClosingState);
        var shown = (current, screen) switch
        {
            (ListState, ListScreen) => ForgetMoveShown.List,
            (SheetState, SheetScreen) => ForgetMoveShown.Sheet,
            _ => ForgetMoveShown.Neither,
        };
        var refusing = current == ChangingState && next == SheetState && screen == SheetScreen;

        if (!TryReadOption(memory, party, shown, out var option) || TryReadMoves(memory, party, context) is not { } moves)
        {
            return null;
        }

        byte slot = 0;
        if ((shown == ForgetMoveShown.Sheet || refusing)
            && (!memory.TryReadByte(context + ChosenSlotOffset, out slot) || slot > ForgetMoveView.NewMoveSlot))
        {
            return null;
        }
        return new ForgetMoveView(shown, closing, option, slot, moves, refusing);
    }

    private static bool TryReadOption(IMemory memory, uint party, ForgetMoveShown shown, out int? option)
    {
        option = null;
        if (shown == ForgetMoveShown.Neither)
        {
            return true;
        }

        var cursor = new byte[2];
        if (!MainRam.TryReadPointer(memory, party + CursorPointerOffset, out var address)
            || !memory.TryReadBytes(address + CursorOffset, cursor))
        {
            return false;
        }
        if (cursor[0] == 0)
        {
            return true;
        }

        option = cursor[1];
        return option <= (shown == ForgetMoveShown.List ? ForgetMoveView.GoBackPosition : ForgetMoveView.SheetGoBackPosition);
    }

    private static ForgetMove[]? TryReadMoves(IMemory memory, uint party, uint context)
    {
        var toLearn = new byte[2];
        if (!memory.TryReadByte(context + PartySlotOffset, out var partySlot) || partySlot >= PartySize
            || !memory.TryReadBytes(context + MoveToLearnOffset, toLearn))
        {
            return null;
        }

        var moves = new ForgetMove[ForgetMoveView.NewMoveSlot + 1];
        var first = party + PokemonOffset + (partySlot * PokemonLength) + MovesOffset;
        var fields = new byte[MoveFieldsLength];
        for (var slot = 0; slot < ForgetMoveView.NewMoveSlot; slot++)
        {
            if (!memory.TryReadBytes(first + ((uint)slot * MoveLength), fields))
            {
                return null;
            }
            moves[slot] = new ForgetMove(LittleEndian.UInt16(fields, 0), fields[PpLeftOffset], fields[PpMaximumOffset]);
        }

        moves[ForgetMoveView.NewMoveSlot] = new ForgetMove(LittleEndian.UInt16(toLearn, 0), null, null);
        return moves;
    }
}
