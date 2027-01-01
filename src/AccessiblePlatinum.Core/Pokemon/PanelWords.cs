namespace AccessiblePlatinum.Core;

/// <summary>
/// The word a Pokémon's panel shows in the place of the HP. The screen only keeps it drawn, so it is worked out with
/// the game's own rule (plan core/st-87, D3; docs/implementation/party-screen.md).
/// </summary>
internal sealed class PanelWords
{
    private readonly IMemory _memory;
    private readonly SpeciesData _species;
    private readonly RomWords _words;
    private readonly TeamTexts _texts;

    public PanelWords(IMemory memory, SpeciesData species, RomWords words, TeamTexts texts)
    {
        _memory = memory;
        _species = species;
        _words = words;
        _texts = texts;
    }

    /// <summary>The word, as the cartridge writes it; null when it, or anything it comes from, can't be read.</summary>
    public string? Of(WordedPanel panel) =>
        (panel.Move is { } move ? ToTeach(panel, move) : ForAStone(panel)) is { } entry ? _words.Text(_texts.Bank, entry) : null;

    private int? ToTeach(WordedPanel panel, int move)
    {
        if (panel.IsEgg)
        {
            return _texts.UnableEntry;
        }

        if (PartyPokemonBlocks.Read(_memory, panel.Party, panel.Slot) is not { } pokemon)
        {
            return null;
        }

        if (pokemon.Knows(move))
        {
            return _texts.LearnedEntry;
        }

        return _species.LearnsMachine(panel.Species, panel.Form, panel.Item) is { } learns
            ? learns ? _texts.AbleEntry : _texts.UnableEntry
            : null;
    }

    private int? ForAStone(WordedPanel panel)
    {
        if (panel.IsEgg)
        {
            return _texts.StoneFailsEntry;
        }

        return _species.EvolvesWith(panel.Species, panel.Item, panel.Gender) is { } evolves
            ? evolves ? _texts.StoneWorksEntry : _texts.StoneFailsEntry
            : null;
    }
}
