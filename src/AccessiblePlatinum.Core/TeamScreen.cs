using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The team screen as the game keeps it (pret/pokeplatinum, commit 79f40c4:
/// include/applications/party_menu/defs.h). It runs over the overworld, and is told apart by its
/// structures pointing to each other (plan core/st-52, D1). Found in the Spanish Platinum only
/// (docs/implementation/party-screen.md).
/// </summary>
internal static class TeamScreen
{
    // The screen's two states while it fades out.
    private const uint FadingOut = 32;
    private const uint FadedOut = 33;

    // PartyMenuApplication: its arguments, a PartyMenu (a pointer); six members and the cursor (a byte).
    private const uint PartyMenuOffset = 0x5A4;
    private const uint MembersOffset = 0x704;
    private const uint CursorOffset = 0xB29;
    private const byte LeaveCursor = 7;

    // PartyMenu: the FieldSystem (a pointer) and the mode (a byte), 0 for the screen of the start menu.
    private const uint FieldSystemOffset = 0x1C;
    private const uint ModeOffset = 0x20;
    private const byte StartMenuMode = 0;

    // PartyMenuMember: the name (a pointer to a String), HP, maximum and level (2 bytes each), the held item (2 bytes, 0 for none),
    // 2 bytes of status icon (bits 0 to 11), hidden gender (bit 12) and gender (bits 13 and 14), whether it is an egg and whether the slot is taken.
    private const int Slots = 6;
    private const int MemberSize = 0x2C;
    private const int NameOffset = 0x00;
    private const int HpOffset = 0x06;
    private const int MaximumHpOffset = 0x08;
    private const int LevelOffset = 0x0A;
    private const int HeldItemOffset = 0x0C;
    private const int IconOffset = 0x0E;
    private const int IconMask = 0x0FFF;
    private const int HiddenGenderBit = 1 << 12;
    private const int GenderShift = 13;
    private const int GenderMask = 0x3;
    private const int EggOffset = 0x10;
    private const int PresentOffset = 0x29;

    /// <summary>
    /// The team screen of the start menu; null when there is none, when it is fading out or open for
    /// something else, or when anything but a name can't be read.
    /// </summary>
    public static TeamScreenView? Find(IMemory memory, AddressTable addresses)
    {
        if (OverworldApplication.Find(memory, addresses) is not { } screen
            || screen.State is FadingOut or FadedOut
            || !MainRam.TryReadPointer(memory, screen.Data + PartyMenuOffset, out var partyMenu)
            || screen.Arguments != partyMenu
            || !MainRam.TryReadPointer(memory, partyMenu + FieldSystemOffset, out var owner)
            || owner != screen.FieldSystem
            || !memory.TryReadByte(partyMenu + ModeOffset, out var mode)
            || mode != StartMenuMode)
        {
            return null;
        }

        var members = new byte[Slots * MemberSize];
        if (!memory.TryReadBytes(screen.Data + MembersOffset, members)
            || !memory.TryReadByte(screen.Data + CursorOffset, out var cursor))
        {
            return null;
        }

        var team = ReadTeam(memory, members);
        if (team.Count == 0 || (cursor != LeaveCursor && cursor >= team.Count))
        {
            return null;
        }

        return new TeamScreenView(team, cursor == LeaveCursor ? team.Count : cursor);
    }

    // The team fills the slots from the first one.
    private static IReadOnlyList<TeamMemberView> ReadTeam(IMemory memory, byte[] members)
    {
        var team = new List<TeamMemberView>();
        for (var slot = 0; slot < Slots && members[(slot * MemberSize) + PresentOffset] != 0; slot++)
        {
            var member = slot * MemberSize;
            var name = LittleEndian.UInt32(members, member + NameOffset);
            var bits = LittleEndian.UInt16(members, member + IconOffset);
            var icon = bits & IconMask;
            var gender = (bits >> GenderShift) & GenderMask;
            team.Add(new TeamMemberView(
                MainRam.Contains(name) ? GameString.Read(memory, name) : null,
                LittleEndian.UInt16(members, member + LevelOffset),
                LittleEndian.UInt16(members, member + HpOffset),
                LittleEndian.UInt16(members, member + MaximumHpOffset),
                (bits & HiddenGenderBit) == 0 && Enum.IsDefined(typeof(PokemonGender), gender) ? (PokemonGender)gender : PokemonGender.None,
                Enum.IsDefined(typeof(TeamCondition), icon) ? (TeamCondition)icon : TeamCondition.None,
                LittleEndian.UInt16(members, member + HeldItemOffset) != 0,
                members[member + EggOffset] != 0));
        }

        return team;
    }
}
