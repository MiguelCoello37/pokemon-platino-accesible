using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The PC's box screen as the game keeps it (pret/pokeplatinum, commit 79f40c4: include/applications/pc_boxes). It runs
/// over the overworld without being the running screen's data, and is told apart by its structures pointing to each other
/// (plan core/st-68, D1). Found in the Spanish Platinum only (docs/implementation/pc-boxes.md).
/// </summary>
internal static class PcScreen
{
    // Fields of pret/pokeplatinum at 79f40c4: BoxApplicationManager (include/applications/pc_boxes/application_manager.h:370),
    // BoxApplication, BoxCursor and PCMonPreview (include/applications/pc_boxes/defs.h); offsets traced in the Spanish Platinum.
    // BoxApplicationManager: the BoxApplication first; then its session (the application's arguments), PCBoxes and Party.
    private const uint SessionOffset = 0x118;
    private const uint ManagerBoxesOffset = 0x120;
    private const uint ManagerPartyOffset = 0x124;

    // BoxApplication: its PCBoxes and Party (pointers), and the cursor.
    private const uint BoxesOffset = 0x00;
    private const uint PartyOffset = 0x04;
    private const uint CursorSectionOffset = 0x0C;
    private const uint PositionOffset = 0x10;
    private const byte CursorInTeamWindow = 1;

    // The window's positions: the team's Pokémon from 0, and the button that leaves after the six.
    private const int ButtonPosition = 6;
    private const int MaxTeam = 6;

    // Party: its room and how many Pokémon it holds (4 bytes each).
    private const uint PartyCountOffset = 0x04;

    // PCMonPreview, inside the application: species, held item, level, gender and egg, then the nickname (a pointer to a String).
    private const uint PreviewOffset = 0x4C;
    private const int PreviewLength = 0x18;
    private const int HeldItemOffset = 0x06;
    private const int LevelOffset = 0x0A;
    private const int GenderOffset = 0x0E;
    private const int EggOffset = 0x0F;
    private const int NicknameOffset = 0x14;

    /// <summary>
    /// The PC's team window with its cursor on a Pokémon of the team or on the button; null when the PC isn't running, when
    /// the cursor is anywhere else, or when anything but a name can't be read.
    /// </summary>
    public static PcTeamWindowView? Find(IMemory memory, AddressTable addresses)
    {
        if (OverworldApplication.FindChild(memory, addresses) is not { } screen
            || !IsThePc(memory, screen)
            || !memory.TryReadByte(screen.Data + CursorSectionOffset, out var section)
            || section != CursorInTeamWindow
            || !memory.TryReadByte(screen.Data + PositionOffset, out var position)
            || !MainRam.TryReadPointer(memory, screen.Data + PartyOffset, out var party)
            || !TryReadCount(memory, party, out var count)
            || (position >= count && position != ButtonPosition))
        {
            return null;
        }

        if (position == ButtonPosition)
        {
            return new PcTeamWindowView(count, count, null);
        }

        return ReadPokemon(memory, screen.Data) is { } pokemon ? new PcTeamWindowView(count, position, pokemon) : null;
    }

    // Its arguments, the manager's session, and the boxes and party of both are the same (the trace of the PC found no other mark).
    private static bool IsThePc(IMemory memory, OverworldApplication screen) =>
        MainRam.TryReadPointer(memory, screen.Data + SessionOffset, out var session)
        && session == screen.Arguments
        && MainRam.TryReadPointer(memory, screen.Data + BoxesOffset, out var boxes)
        && MainRam.TryReadPointer(memory, screen.Data + ManagerBoxesOffset, out var managerBoxes)
        && boxes == managerBoxes
        && MainRam.TryReadPointer(memory, screen.Data + PartyOffset, out var party)
        && MainRam.TryReadPointer(memory, screen.Data + ManagerPartyOffset, out var managerParty)
        && party == managerParty;

    private static bool TryReadCount(IMemory memory, uint party, out int count)
    {
        count = 0;
        var bytes = new byte[4];
        if (!memory.TryReadBytes(party + PartyCountOffset, bytes))
        {
            return false;
        }

        var read = LittleEndian.UInt32(bytes, 0);
        if (read < 1 || read > MaxTeam)
        {
            return false;
        }

        count = (int)read;
        return true;
    }

    // What the screen shows beside the window, for the Pokémon under the cursor (plan core/st-68, D1).
    private static PcPokemonView? ReadPokemon(IMemory memory, uint application)
    {
        var preview = new byte[PreviewLength];
        if (!memory.TryReadBytes(application + PreviewOffset, preview))
        {
            return null;
        }

        var nickname = LittleEndian.UInt32(preview, NicknameOffset);
        var gender = preview[GenderOffset];
        return new PcPokemonView(
            MainRam.Contains(nickname) ? GameString.Read(memory, nickname) : null,
            preview[LevelOffset],
            Enum.IsDefined(typeof(PokemonGender), (int)gender) ? (PokemonGender)gender : PokemonGender.None,
            LittleEndian.UInt16(preview, HeldItemOffset),
            preview[EggOffset] != 0);
    }
}
