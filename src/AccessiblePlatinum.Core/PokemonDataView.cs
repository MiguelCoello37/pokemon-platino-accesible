using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What the screen of a Pokémon's data shows: the page and whose it is.</summary>
internal sealed class PokemonDataView
{
    public PokemonDataView(
        PokemonDataPage page, int shown, bool closing, bool nationalPokedex, PokemonDataFields pokemon, PokemonBlocks? blocks, PlayerTrainer? player,
        MoveSelection? selection = null)
    {
        Page = page;
        Shown = shown;
        Closing = closing;
        NationalPokedex = nationalPokedex;
        Pokemon = pokemon;
        Blocks = blocks;
        Player = player;
        Selection = selection;
    }

    public PokemonDataPage Page { get; }

    /// <summary>The Pokémon shown, by its place in the team from 0.</summary>
    public int Shown { get; }

    /// <summary>The data are fading out.</summary>
    public bool Closing { get; }

    public bool NationalPokedex { get; }

    public PokemonDataFields Pokemon { get; }

    /// <summary>The Pokémon's own data blocks, only read for the page that says them; null on the others and when they can't be read.</summary>
    public PokemonBlocks? Blocks { get; }

    /// <summary>The player, to tell which Pokémon they got themselves; read with the blocks, so null in the same cases.</summary>
    public PlayerTrainer? Player { get; }

    /// <summary>The move selected or marked on the moves page; null when none is and on every other page.</summary>
    public MoveSelection? Selection { get; }

    public bool SameSubject(PokemonDataView other) =>
        Page == other.Page && Shown == other.Shown && (Selection is null ? other.Selection is null : Selection.SameAs(other.Selection));

    /// <summary>Whether both read the same of the game: the same page of the same Pokémon, with the same fields.</summary>
    public bool SameReading(PokemonDataView other) =>
        SameSubject(other) && NationalPokedex == other.NationalPokedex && Pokemon.SameReading(other.Pokemon) && SameBlocks(other.Blocks)
        && SamePlayer(other.Player);

    private bool SameBlocks(PokemonBlocks? other) => Blocks is null || other is null ? Blocks == other : Blocks.SameAs(other);

    private bool SamePlayer(PlayerTrainer? other) => Player is null || other is null ? Player == other : Player.SameAs(other);
}

/// <summary>The pages of the data, numbered as the game numbers them.</summary>
internal enum PokemonDataPage
{
    Information = 0,
    TrainerNotes = 1,
    Stats = 2,
    Moves = 3,
    Condition = 4,
    ContestMoves = 5,
    Ribbons = 6,
    Leaving = 7,
}

internal enum PokerusState
{
    None = 0,
    Infected = 1,
    Cured = 2,
}

/// <summary>What the data hold of a Pokémon.</summary>
internal sealed class PokemonDataFields
{
    private readonly byte[] _read;

    public PokemonDataFields(byte[] read, ushort[]? speciesName, ushort[]? nickname, ushort[]? trainerName)
    {
        _read = read;
        SpeciesName = speciesName;
        Nickname = nickname;
        TrainerName = trainerName;
    }

    /// <summary>The names, in the game's characters; null when they can't be read.</summary>
    public ushort[]? SpeciesName { get; }

    public ushort[]? Nickname { get; }

    public ushort[]? TrainerName { get; }

    public int Species { get; init; }

    /// <summary>0 for none.</summary>
    public int HeldItem { get; init; }

    public int TypeOne { get; init; }

    /// <summary>The same as the first for a Pokémon with one type.</summary>
    public int TypeTwo { get; init; }

    public int Level { get; init; }

    public PokemonGender Gender { get; init; }

    /// <summary>The ball, as its item number.</summary>
    public int Ball { get; init; }

    public uint TrainerId { get; init; }

    public uint Experience { get; init; }

    public uint NextLevelExperience { get; init; }

    /// <summary>A bit per mark of the player's: circle, triangle, square, heart, star, diamond.</summary>
    public int Markings { get; init; }

    public TeamCondition Condition { get; init; }

    public bool IsShiny { get; init; }

    public PokerusState Pokerus { get; init; }

    /// <summary>0 to 24; more means none.</summary>
    public int Nature { get; init; }

    /// <summary>0 spicy, 1 dry, 2 sweet, 3 bitter, 4 sour; 5 none.</summary>
    public int FavouriteFlavour { get; init; }

    public bool IsEgg { get; init; }

    /// <summary>The moves it knows, empty places left out.</summary>
    public IReadOnlyList<KnownMove> Moves { get; init; } = new KnownMove[0];

    public int Hp { get; init; }

    public int MaximumHp { get; init; }

    public int Attack { get; init; }

    public int Defense { get; init; }

    public int SpecialAttack { get; init; }

    public int SpecialDefense { get; init; }

    public int Speed { get; init; }

    /// <summary>The ability's number, which is the entry of its name and of its description.</summary>
    public int Ability { get; init; }

    public bool SameReading(PokemonDataFields other) =>
        _read.SequenceEqual(other._read)
        && Same(SpeciesName, other.SpeciesName) && Same(Nickname, other.Nickname) && Same(TrainerName, other.TrainerName);

    private static bool Same(ushort[]? first, ushort[]? second) =>
        first is null || second is null ? first == second : first.SequenceEqual(second);
}
