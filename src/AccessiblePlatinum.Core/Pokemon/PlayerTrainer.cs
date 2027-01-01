using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The player as the data screen holds them in its arguments, to tell which Pokémon they got themselves
/// (docs/implementation/pokemon-data-screen.md): the trainer ID, the gender and the name.
/// </summary>
internal sealed class PlayerTrainer
{
    public PlayerTrainer(uint id, int gender, ushort[] name)
    {
        Id = id;
        Gender = gender;
        Name = name;
    }

    public uint Id { get; }

    public int Gender { get; }

    /// <summary>In the game's characters, without the terminator.</summary>
    public ushort[] Name { get; }

    /// <summary>The game's own comparison (`DoesMonOTMatchPlayer`, src/applications/pokemon_summary_screen/window.c): the trainer's ID, gender and name are the player's.</summary>
    public bool Owns(PokemonBlocks pokemon) =>
        pokemon.TrainerId == Id && pokemon.TrainerGender == Gender && pokemon.TrainerName.SequenceEqual(Name);

    public bool SameAs(PlayerTrainer other) => Id == other.Id && Gender == other.Gender && Name.SequenceEqual(other.Name);
}
