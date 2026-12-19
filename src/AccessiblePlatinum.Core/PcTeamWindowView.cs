namespace AccessiblePlatinum.Core;

/// <summary>What the PC's team window shows: how many Pokémon the team has, where the cursor is and the Pokémon under it.</summary>
internal sealed class PcTeamWindowView
{
    public PcTeamWindowView(int count, int position, PcPokemonView? pokemon)
    {
        Count = count;
        Position = position;
        Pokemon = pokemon;
    }

    public int Count { get; }

    /// <summary>The selected position from 0; the team's size, for the button that leaves.</summary>
    public int Position { get; }

    public bool OnButton => Position >= Count;

    /// <summary>The selected Pokémon; null on the button.</summary>
    public PcPokemonView? Pokemon { get; }
}

/// <summary>What the PC's preview holds of the Pokémon under the cursor.</summary>
internal sealed class PcPokemonView
{
    public PcPokemonView(ushort[]? name, int level, PokemonGender gender, int heldItem, bool isEgg)
    {
        Name = name;
        Level = level;
        Gender = gender;
        HeldItem = heldItem;
        IsEgg = isEgg;
    }

    /// <summary>Its name in the game's characters; null when it can't be read.</summary>
    public ushort[]? Name { get; }

    public int Level { get; }

    public PokemonGender Gender { get; }

    /// <summary>The held item's number; 0 for none.</summary>
    public int HeldItem { get; }

    public bool IsEgg { get; }
}
