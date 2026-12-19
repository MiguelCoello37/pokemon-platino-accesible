using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The screen where the player chooses whom to send out in a battle. It is the party screen of the battle
/// (<see cref="BattlePartyTask"/>) in the mode that chooses, with or without the button to go back
/// (src/battle_sub_menus/battle_party.c in pret/pokeplatinum, commit 79f40c4). Offsets traced in the Spanish
/// Platinum (docs/implementation/battle-switch-screen.md).
/// </summary>
internal static class BattleSwitchScreen
{
    private const uint PokemonOffset = BattlePartyTask.PokemonOffset;
    private const uint PokemonLength = BattlePartyTask.PokemonLength;
    private const uint StateOffset = BattlePartyTask.StateOffset;
    private const uint CursorPointerOffset = BattlePartyTask.CursorPointerOffset;
    private const int StateLength = BattlePartyTask.StateLength;
    private const int PartySize = 6;

    // A Pokémon of the party: its data (a pointer), species, HP, maximum, level and the byte of gender, status icon and egg.
    private const uint PokemonDataOffset = 0x00;
    private const uint SpeciesOffset = 0x04;
    private const uint HpOffset = 0x10;
    private const uint MaximumHpOffset = 0x12;
    private const uint LevelOffset = 0x16;
    private const uint BitsOffset = 0x17;
    private const int LevelMask = 0x7F;
    private const int HidesGenderBit = 0x80;
    private const int GenderMask = 0x07;
    private const int ConditionShift = 3;
    private const int ConditionMask = 0x0F;
    private const int EggBit = 0x80;

    // BattlePartyContext: who fights, by party slot (the player's and the partner's), and the party slot of each place of the list.
    private const uint PlayerSlotOffset = 0x14;
    private const uint PartnerSlotOffset = 0x15;
    private const uint PartySlotsOffset = 0x2C;
    private static readonly byte[] ChoosingModes = [0, 1];

    private const uint CursorOffset = BattlePartyTask.CursorOffset;

    private const byte ListState = 1;
    private const byte MenuState = 2;
    private const byte ChangeMessageState = 15;
    private const byte ClearingState = 16;
    private const byte PrintingState = 17;
    private const byte WaitingState = 18;
    private const byte ChangingState = BattlePartyTask.ChangingState;
    private const byte FirstClosingState = BattlePartyTask.FirstClosingState;
    private const byte LastClosingState = BattlePartyTask.LastClosingState;
    private const byte ListScreen = 0;
    private const byte MenuScreen = 1;

    /// <summary>The screen over the battle on screen; null when there is none or it can't be read.</summary>
    public static BattleSwitchView? Find(IMemory memory, AddressTable addresses) =>
        BattlePartyTask.Find(memory, addresses, ChoosingModes) is { } found ? Read(memory, found.Party, found.Context) : null;

    private static BattleSwitchView? Read(IMemory memory, uint party, uint context)
    {
        // The state, the one it is changing to and the screen follow one another.
        var state = new byte[StateLength];
        if (!memory.TryReadBytes(party + StateOffset, state))
        {
            return Unreadable;
        }

        var (current, next, screen) = (state[0], state[1], state[2]);
        var closing = current is FirstClosingState or LastClosingState || (current == ChangingState && next == FirstClosingState);
        var shown = (current, screen) switch
        {
            (ListState, ListScreen) => BattleSwitchShown.List,
            (MenuState, MenuScreen) => BattleSwitchShown.Menu,
            (ChangeMessageState or ClearingState or PrintingState or WaitingState, MenuScreen) => BattleSwitchShown.Message,
            _ => BattleSwitchShown.Neither,
        };
        if (shown == BattleSwitchShown.Neither || closing)
        {
            return new BattleSwitchView(BattleSwitchShown.Neither, closing, null, []);
        }

        if (shown == BattleSwitchShown.Message)
        {
            return new BattleSwitchView(shown, false, null, []);
        }

        // Only the list needs the Pokémon: a bad one never takes the menu's buttons away.
        var members = shown == BattleSwitchShown.List ? TryReadMembers(memory, party, context) : [];
        if (members is null || !TryReadCursor(memory, party, shown, members.Count, out var cursor))
        {
            return Unreadable;
        }

        return new BattleSwitchView(shown, false, cursor, members);
    }

    // A frame that can't be read, as the game rewrites its memory, is not the screen going away.
    private static BattleSwitchView Unreadable => new(BattleSwitchShown.Unreadable, false, null, []);

    private static bool TryReadCursor(IMemory memory, uint party, BattleSwitchShown shown, int members, out int? cursor)
    {
        cursor = null;
        var bytes = new byte[2];
        if (!MainRam.TryReadPointer(memory, party + CursorPointerOffset, out var address)
            || !memory.TryReadBytes(address + CursorOffset, bytes))
        {
            return false;
        }

        if (bytes[0] == 0)
        {
            return true;
        }

        cursor = bytes[1];
        return shown == BattleSwitchShown.List
            ? cursor < members || cursor == BattleSwitchView.ListGoBackPosition
            : cursor <= BattleSwitchView.MenuGoBackPosition;
    }

    // The places of the list, in the order the screen lays them out, up to the first with no Pokémon.
    private static List<BattleSwitchMember>? TryReadMembers(IMemory memory, uint party, uint context)
    {
        var places = new byte[PartySize];
        if (!memory.TryReadBytes(context + PartySlotsOffset, places)
            || !memory.TryReadByte(context + PlayerSlotOffset, out var player)
            || !memory.TryReadByte(context + PartnerSlotOffset, out var partner))
        {
            return null;
        }

        var members = new List<BattleSwitchMember>();
        foreach (var slot in places)
        {
            if (slot >= PartySize)
            {
                break;
            }

            var read = TryReadMember(memory, party + PokemonOffset + (slot * PokemonLength), out var member);
            if (read is null)
            {
                return null;
            }

            if (!read.Value)
            {
                break;
            }

            members.Add(new BattleSwitchMember(member!, slot == player || slot == partner));
        }

        return members;
    }

    // False: no Pokémon in the place. Null: it can't be read.
    private static bool? TryReadMember(IMemory memory, uint address, out TeamMemberView? member)
    {
        member = null;
        var bytes = new byte[BitsOffset + 1];
        if (!memory.TryReadBytes(address, bytes))
        {
            return null;
        }

        if (LittleEndian.UInt16(bytes, (int)SpeciesOffset) == 0)
        {
            return false;
        }

        var (level, bits) = (bytes[LevelOffset], bytes[BitsOffset]);
        var gender = bits & GenderMask;
        var condition = (bits >> ConditionShift) & ConditionMask;
        if (!Enum.IsDefined(typeof(PokemonGender), gender) || !Enum.IsDefined(typeof(TeamCondition), condition))
        {
            return null;
        }

        member = new TeamMemberView(
            NameOf(memory, LittleEndian.UInt32(bytes, (int)PokemonDataOffset)),
            level & LevelMask,
            LittleEndian.UInt16(bytes, (int)HpOffset),
            LittleEndian.UInt16(bytes, (int)MaximumHpOffset),
            (level & HidesGenderBit) == 0 ? (PokemonGender)gender : PokemonGender.None,
            (TeamCondition)condition,
            holdsItem: false,
            isEgg: (bits & EggBit) != 0);
        return true;
    }

    // The nickname is in the Pokémon's data, which the game keeps encrypted; an unreadable one leaves no name.
    private static ushort[]? NameOf(IMemory memory, uint pokemon) =>
        MainRam.Contains(pokemon) ? PartyPokemonBlocks.Read(memory, pokemon)?.Nickname : null;
}
