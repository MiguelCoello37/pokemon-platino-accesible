namespace AccessiblePlatinum.Core;

/// <summary>What the PC's team window shows: how many Pokémon the team has, where the cursor is and the Pokémon under it.</summary>
internal sealed class PcTeamWindowView
{
    public PcTeamWindowView(int count, int position, PcPokemonView? pokemon, PcMenuView? menu = null, PcMessageView? message = null, bool onEmptyPlace = false)
    {
        Count = count;
        Position = position;
        Pokemon = pokemon;
        Menu = menu;
        Message = message;
        OnEmptyPlace = onEmptyPlace;
    }

    public int Count { get; }

    /// <summary>The selected position from 0; the team's size, for the button that leaves.</summary>
    public int Position { get; }

    public bool OnButton => Position >= Count && !OnEmptyPlace;

    /// <summary>The cursor is on a place after the team's last Pokémon that isn't the button: the one that left from the last place.</summary>
    public bool OnEmptyPlace { get; }

    /// <summary>The menu drawn over the window; null when there is none.</summary>
    public PcMenuView? Menu { get; }

    /// <summary>The message the PC's box shows; null when there is none.</summary>
    public PcMessageView? Message { get; }

    /// <summary>The selected Pokémon; null on the button and on an empty place.</summary>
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
