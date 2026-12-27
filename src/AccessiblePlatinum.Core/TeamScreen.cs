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
    // The screen's states, as traced (docs/implementation/party-screen.md).
    private const uint FadingIn = 0;
    private const uint ChoosingMember = 1;
    private const uint MemberMenu = 2;
    private const uint ItemMenu = 15;
    private const uint ChoosingDestination = 28;
    private const uint FadingOut = 32;
    private const uint FadedOut = 33;

    // PartyMenuApplication: the question last written (a String), the open menu's options (a StringList) and its
    // Menu (pointers), and the windows the two menus are drawn in, inside the application.
    private const uint QuestionOffset = 0x6A4;
    private const uint OptionsOffset = 0x6FC;
    private const uint MenuOffset = 0x700;
    private const uint MemberMenuWindowOffset = 0x254;
    private const uint ItemMenuWindowOffset = 0x234;

    // PartyMenuApplication: its arguments, a PartyMenu (a pointer); six members and the cursor (a byte).
    private const uint PartyMenuOffset = 0x5A4;
    private const uint MembersOffset = 0x704;
    private const uint CursorOffset = 0xB29;
    private const byte LeaveCursor = 7;

    // PartyMenu: the FieldSystem (a pointer) and the mode (a byte), 0 for the screen of the start menu.
    private const uint FieldSystemOffset = 0x1C;
    private const uint ModeOffset = 0x20;
    private const byte StartMenuMode = 0;
    private const byte GivenItemMode = 10;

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
    /// The application of the team screen of the start menu, or of the one that comes back from the Bag with an item
    /// to give, and its mode; null when there is none, when it is open for something else, or when anything can't be read.
    /// </summary>
    public static (OverworldApplication Screen, byte Mode)? FindApplication(IMemory memory, AddressTable addresses)
    {
        if (OverworldApplication.Find(memory, addresses) is not { } screen
            || !MainRam.TryReadPointer(memory, screen.Data + PartyMenuOffset, out var partyMenu)
            || screen.Arguments != partyMenu
            || !MainRam.TryReadPointer(memory, partyMenu + FieldSystemOffset, out var owner)
            || owner != screen.FieldSystem
            || !memory.TryReadByte(partyMenu + ModeOffset, out var mode)
            || mode is not (StartMenuMode or GivenItemMode))
        {
            return null;
        }

        return (screen, mode);
    }

    /// <summary>
    /// The team screen that <see cref="FindApplication"/> finds; null when there is none, when it is fading out,
    /// or when anything but a name can't be read.
    /// </summary>
    public static TeamScreenView? Find(IMemory memory, AddressTable addresses)
    {
        if (FindApplication(memory, addresses) is not var (screen, mode) || screen.State is FadingOut or FadedOut)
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

        var shown = screen.State switch
        {
            // Fading in with an item to give, the screen writes before the player chooses.
            FadingIn when mode == GivenItemMode => TeamMode.Other,
            FadingIn or ChoosingMember => TeamMode.Choosing,
            MemberMenu or ItemMenu => TeamMode.Menu,
            ChoosingDestination => TeamMode.Moving,
            _ => TeamMode.Other,
        };
        var question = shown is TeamMode.Menu or TeamMode.Moving ? ReadQuestion(memory, screen.Data) : null;
        var menu = shown == TeamMode.Menu && question is not null
            ? ReadMenu(memory, screen.Data, screen.State == ItemMenu ? ItemMenuWindowOffset : MemberMenuWindowOffset)
            : null;

        return new TeamScreenView(team, cursor == LeaveCursor ? team.Count : cursor, shown, question, menu);
    }

    private static ushort[]? ReadQuestion(IMemory memory, uint application) =>
        MainRam.TryReadPointer(memory, application + QuestionOffset, out var text) ? GameString.Read(memory, text) : null;

    // A closed menu leaves its pointer over freed memory: the window and the options tell an open one (plan core/st-53, D1).
    private static ListView? ReadMenu(IMemory memory, uint application, uint windowOffset)
    {
        if (!MainRam.TryReadPointer(memory, application + OptionsOffset, out var options)
            || !MainRam.TryReadPointer(memory, application + MenuOffset, out var address)
            || Menus.Read(memory, address) is not { } menu
            || menu.Choices != options
            || menu.Window != application + windowOffset
            || menu.Columns != 1
            || menu.CursorPos >= menu.Count
            || StringLists.ReadOption(memory, options, menu.CursorPos) is not { } characters)
        {
            return null;
        }

        return new ListView(menu.Window, menu.Choices, menu.Count, menu.CursorPos, characters);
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
