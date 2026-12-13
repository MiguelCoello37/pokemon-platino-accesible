namespace AccessiblePlatinum.Core;

/// <summary>The game's words and numbers of a Pokémon's data, read from the cartridge each time they are asked for.</summary>
internal sealed class PokemonDataWords
{
    private const int NumbersMember = 0;
    private const int NumberSize = 2;

    private readonly IRom _rom;
    private readonly RomWords _words;
    private readonly PokemonDataTexts _texts;
    private readonly ItemTexts _items;
    private readonly int _typeNamesBank;

    public PokemonDataWords(IRom rom, RomWords words, PokemonDataTexts texts, ItemTexts items, int typeNamesBank)
    {
        _rom = rom;
        _words = words;
        _texts = texts;
        _items = items;
        _typeNamesBank = typeNamesBank;
    }

    public string? Title(PokemonDataPage page) => _words.Text(_texts.Bank, page switch
    {
        PokemonDataPage.Information => _texts.InformationTitle,
        PokemonDataPage.TrainerNotes => _texts.NotesTitle,
        PokemonDataPage.Stats => _texts.StatsTitle,
        PokemonDataPage.Condition => _texts.ConditionTitle,
        PokemonDataPage.Moves => _texts.MovesTitle,
        PokemonDataPage.ContestMoves => _texts.ContestMovesTitle,
        PokemonDataPage.Ribbons => _texts.RibbonsTitle,
        _ => _texts.LeaveEntry,
    });

    public string? NoItem() => _words.Text(_texts.Bank, _texts.NoItemEntry);

    public string? UnknownNumber() => _words.Text(_texts.Bank, _texts.UnknownNumberEntry);

    public string? Item(int item) => _words.Text(_items.NamesBank, item);

    public string? Type(int type) => _words.Text(_typeNamesBank, type);

    /// <summary>The number of a species in Sinnoh's Pokédex, 0 for none; null when it can't be read.</summary>
    public int? SinnohNumber(int species)
    {
        var bytes = new byte[NumberSize];
        if (!RomArchive.TryFindMember(_rom, _texts.SinnohNumbersFile, NumbersMember, out var offset, out var length)
            || (species + 1) * NumberSize > length
            || !_rom.TryReadBytes(offset + (uint)(species * NumberSize), bytes))
        {
            return null;
        }

        return LittleEndian.UInt16(bytes, 0);
    }
}
