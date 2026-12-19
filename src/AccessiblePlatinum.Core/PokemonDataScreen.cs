using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The screen "Datos" opens, as the game keeps it (pret/pokeplatinum, commit 79f40c4:
/// applications/pokemon_summary_screen; docs/implementation/pokemon-data-screen.md). It runs over the overworld
/// and is told apart by its data pointing back to its arguments. Found in the Spanish Platinum only.
/// </summary>
internal static class PokemonDataScreen
{
    // The screen's states, as traced.
    private const uint FadingOut = 18;
    private const uint FadedOut = 19;

    // PokemonSummary, the arguments: the data type and mode (bytes), how many Pokémon and which is shown (bytes),
    // and the Pokédex mode (4 bytes).
    private const int ArgumentsLength = 0x20;
    private const int DataTypeOffset = 0x11;
    private const int ModeOffset = 0x12;
    private const int CountOffset = 0x13;
    private const int ShownOffset = 0x14;
    private const int PokedexModeOffset = 0x1C;
    private const int PartyOffset = 0x00;
    private const int PlayerNameOffset = 0x08;
    private const int PlayerIdOffset = 0x0C;
    private const int PlayerGenderOffset = 0x10;
    private const int PlayerNameCharacters = 8;
    private const byte TeamPokemon = 1;
    private const byte NormalMode = 0;

    // PokemonSummaryScreen: the arguments it was opened with, the fields of the Pokémon shown and the page.
    private const uint ArgumentsPointerOffset = 0x24C;
    private const uint FieldsOffset = 0x250;
    private const int FieldsLength = 0x54;
    private const uint PageOffset = 0x6A4;
    private const uint CursorOffset = 0x6A5;
    private const byte LeavingPage = 7;

    // The moves page's steps with a move selected and with a move marked.
    private const uint MoveSelectedState = 7;
    private const uint MoveMarkedState = 8;
    private const int CursorMask = 0x0F;
    private const int MarkedShift = 4;

    // Within the fields, from 0x250.
    private const int SpeciesNameOffset = 0x00;
    private const int NicknameOffset = 0x04;
    private const int TrainerNameOffset = 0x08;
    private const int SpeciesOffset = 0x0C;
    private const int HeldItemOffset = 0x0E;
    private const int TypeOneOffset = 0x10;
    private const int TypeTwoOffset = 0x11;
    private const int LevelOffset = 0x12;
    private const int GenderAndBallOffset = 0x13;
    private const int TrainerIdOffset = 0x14;
    private const int ExperienceOffset = 0x18;
    private const int NextLevelExperienceOffset = 0x20;
    private const int MarkingsOffset = 0x4C;
    private const int StatusOffset = 0x50;
    private const int NatureOffset = 0x33;
    private const int FavouriteFlavourOffset = 0x4B;

    // The four moves, their PP and their maximum PP.
    private const int MovesOffset = 0x34;
    private const int PpOffset = 0x3C;
    private const int MaximumPpOffset = 0x40;
    private const int MovePlaces = 4;

    private const int LevelMask = 0x7F;
    private const int HiddenGenderBit = 0x80;
    private const int GenderMask = 0x3;
    private const int BallShift = 2;
    private const uint ConditionMask = 0x0FFFFFFF;
    private const uint ShinyBit = 1u << 29;
    private const int PokerusShift = 30;
    private const uint EggBit = 1u << 28;

    /// <summary>
    /// The data of a team Pokémon; null when there are none, when they are open for something else, or when
    /// anything but a name can't be read.
    /// </summary>
    public static PokemonDataView? Find(IMemory memory, AddressTable addresses)
    {
        var arguments = new byte[ArgumentsLength];
        var fields = new byte[FieldsLength];
        if (OverworldApplication.Find(memory, addresses) is not { } screen
            || !MainRam.TryReadPointer(memory, screen.Data + ArgumentsPointerOffset, out var opened)
            || opened != screen.Arguments
            || !memory.TryReadBytes(screen.Arguments, arguments)
            || arguments[DataTypeOffset] != TeamPokemon
            || arguments[ModeOffset] != NormalMode
            || arguments[ShownOffset] >= arguments[CountOffset]
            || !memory.TryReadByte(screen.Data + PageOffset, out var page)
            || page > LeavingPage
            || !memory.TryReadBytes(screen.Data + FieldsOffset, fields))
        {
            return null;
        }

        return new PokemonDataView(
            (PokemonDataPage)page,
            arguments[ShownOffset],
            screen.State is FadingOut or FadedOut,
            LittleEndian.UInt32(arguments, PokedexModeOffset) != 0,
            ReadPokemon(memory, fields),
            page == (byte)PokemonDataPage.TrainerNotes ? ReadBlocks(memory, arguments) : null,
            page == (byte)PokemonDataPage.TrainerNotes ? ReadPlayer(memory, arguments) : null,
            page == (byte)PokemonDataPage.Moves ? ReadSelection(memory, screen) : null);
    }

    // Outside the two steps the byte keeps the last cursor, so there is no selection to read.
    private static MoveSelection? ReadSelection(IMemory memory, OverworldApplication screen)
    {
        if (screen.State is not (MoveSelectedState or MoveMarkedState)
            || !memory.TryReadByte(screen.Data + CursorOffset, out var cursors)
            || (cursors & CursorMask) > MoveSelection.LeaveEntry)
        {
            return null;
        }

        return new MoveSelection(
            screen.State == MoveMarkedState ? MoveSelectionMode.Marking : MoveSelectionMode.Selected,
            cursors & CursorMask,
            cursors >> MarkedShift);
    }

    // The player is in the arguments (`PokemonSummary`'s OTName, OTID and OTGender): their name is a string of characters,
    // with nothing around it, that the arguments point to.
    private static PlayerTrainer? ReadPlayer(IMemory memory, byte[] arguments)
    {
        var name = new byte[PlayerNameCharacters * GameString.CharacterSize];
        var address = LittleEndian.UInt32(arguments, PlayerNameOffset);
        if (!MainRam.Contains(address) || !memory.TryReadBytes(address, name))
        {
            return null;
        }

        return new PlayerTrainer(
            LittleEndian.UInt32(arguments, PlayerIdOffset), arguments[PlayerGenderOffset], GameString.Name(name, 0, PlayerNameCharacters));
    }

    // The Pokémon's data are in the party the arguments point to; only the notes page needs them.
    private static PokemonBlocks? ReadBlocks(IMemory memory, byte[] arguments)
    {
        var party = LittleEndian.UInt32(arguments, PartyOffset);
        return MainRam.Contains(party) ? PartyPokemonBlocks.Read(memory, party, arguments[ShownOffset]) : null;
    }

    private static PokemonDataFields ReadPokemon(IMemory memory, byte[] fields)
    {
        var genderAndBall = fields[GenderAndBallOffset];
        var gender = genderAndBall & GenderMask;
        var status = LittleEndian.UInt32(fields, StatusOffset);
        var condition = (int)(status & ConditionMask);
        var experience = LittleEndian.UInt32(fields, ExperienceOffset);
        return new PokemonDataFields(
            fields,
            ReadName(memory, fields, SpeciesNameOffset),
            ReadName(memory, fields, NicknameOffset),
            ReadName(memory, fields, TrainerNameOffset))
        {
            Species = LittleEndian.UInt16(fields, SpeciesOffset),
            HeldItem = LittleEndian.UInt16(fields, HeldItemOffset),
            TypeOne = fields[TypeOneOffset],
            TypeTwo = fields[TypeTwoOffset],
            Level = fields[LevelOffset] & LevelMask,
            Gender = (fields[LevelOffset] & HiddenGenderBit) == 0 && Enum.IsDefined(typeof(PokemonGender), gender)
                ? (PokemonGender)gender
                : PokemonGender.None,
            Ball = genderAndBall >> BallShift,
            TrainerId = LittleEndian.UInt32(fields, TrainerIdOffset),
            Experience = experience,
            NextLevelExperience = LittleEndian.UInt32(fields, NextLevelExperienceOffset),
            Markings = fields[MarkingsOffset],
            Condition = Enum.IsDefined(typeof(TeamCondition), condition) ? (TeamCondition)condition : TeamCondition.None,
            IsShiny = (status & ShinyBit) != 0,
            Pokerus = (PokerusState)(status >> PokerusShift),
            Nature = fields[NatureOffset],
            FavouriteFlavour = fields[FavouriteFlavourOffset],
            IsEgg = (status & EggBit) != 0,
            Moves = ReadMoves(fields),
        };
    }

    private static IReadOnlyList<KnownMove> ReadMoves(byte[] fields)
    {
        var moves = new List<KnownMove>();
        for (var place = 0; place < MovePlaces; place++)
        {
            var number = LittleEndian.UInt16(fields, MovesOffset + (2 * place));
            if (number != 0)
            {
                moves.Add(new KnownMove(place, number, fields[PpOffset + place], fields[MaximumPpOffset + place]));
            }
        }

        return moves;
    }

    private static ushort[]? ReadName(IMemory memory, byte[] fields, int offset)
    {
        var address = LittleEndian.UInt32(fields, offset);
        return MainRam.Contains(address) ? GameString.Read(memory, address) : null;
    }
}
