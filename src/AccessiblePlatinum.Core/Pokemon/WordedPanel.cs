namespace AccessiblePlatinum.Core;

/// <summary>
/// The selected Pokémon's panel when it shows a word in the place of the HP: to teach a move, or to use an evolution
/// stone. What the word comes from; <see cref="PanelWords"/> works it out.
/// </summary>
internal sealed class WordedPanel
{
    public WordedPanel(uint party, int slot, int species, int form, PokemonGender gender, bool isEgg, int item, int? move)
    {
        Party = party;
        Slot = slot;
        Species = species;
        Form = form;
        Gender = gender;
        IsEgg = isEgg;
        Item = item;
        Move = move;
    }

    /// <summary>Where the game keeps the party, whose slots are the screen's.</summary>
    public uint Party { get; }

    public int Slot { get; }

    public int Species { get; }

    public int Form { get; }

    public PokemonGender Gender { get; }

    public bool IsEgg { get; }

    /// <summary>The TM, the HM or the stone.</summary>
    public int Item { get; }

    /// <summary>The move to teach; null with a stone.</summary>
    public int? Move { get; }
}
