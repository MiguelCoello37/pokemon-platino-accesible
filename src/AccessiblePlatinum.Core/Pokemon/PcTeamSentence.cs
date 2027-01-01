namespace AccessiblePlatinum.Core;

/// <summary>
/// How the PC's team window is said (ST-68): a Pokémon's name, level, gender, what it holds and its position; an egg and
/// its position; or the word of the button that leaves, with no position.
/// </summary>
internal sealed class PcTeamSentence
{
    private readonly ItemWords _items;
    private readonly string _language;

    public PcTeamSentence(ItemWords items, string language)
    {
        _items = items;
        _language = language;
    }

    public string Entry(PcTeamWindowView view)
    {
        if (view.OnEmptyPlace)
        {
            return Messages.Text(MessageId.PcEmptyPlace, _language);
        }

        if (view.OnButton || view.Pokemon is not { } pokemon)
        {
            return Messages.Text(MessageId.PcTeamBack, _language);
        }

        return Of(pokemon) is { } sentence
            ? Messages.Text(MessageId.ListOption, _language, sentence, view.Position + 1, view.Count)
            : Messages.Text(MessageId.MemoryUnreadable, _language);
    }

    private string? Of(PcPokemonView pokemon)
    {
        if (pokemon.IsEgg)
        {
            return Messages.Text(MessageId.Egg, _language);
        }

        if (pokemon.Name is not { } name
            || PokemonHeading.Of(name, pokemon.Level, pokemon.Gender, _language) is not { } heading
            || Item(pokemon.HeldItem) is not { } item)
        {
            return null;
        }

        return Messages.Text(MessageId.Joined, _language, heading, item);
    }

    private string? Item(int number)
    {
        if (number == 0)
        {
            return Messages.Text(MessageId.NoItem, _language);
        }

        return _items.Name(number) is { } name ? Messages.Text(MessageId.HoldsItemNamed, _language, name) : null;
    }
}
