namespace AccessiblePlatinum.Core;

/// <summary>The game's words and numbers of a Pokémon's data, read from the cartridge each time they are asked for.</summary>
internal sealed class PokemonDataWords
{
    private const int NumbersMember = 0;
    private const int NumberSize = 2;
    private const int NatureCount = 25;
    private const int FlavourCount = 5;
    private const int StatCount = 6;

    private readonly IRom _rom;
    private readonly RomWords _words;
    private readonly PokemonDataTexts _texts;
    private readonly ItemWords _items;
    private readonly int _typeNamesBank;

    public PokemonDataWords(IRom rom, RomWords words, PokemonDataTexts texts, ItemWords items, int typeNamesBank)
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

    /// <summary>Whether a nature has a sentence: the game numbers them 0 to 24 and says nothing for any other.</summary>
    public static bool HasNature(int nature) => nature is >= 0 and < NatureCount;

    /// <summary>The sentence of a nature that has one; null when it cannot be read.</summary>
    public string? Nature(int nature) => _words.Text(_texts.Bank, _texts.NatureFirstEntry + nature);

    /// <summary>The sentence of the favourite flavour, 0 to 4, or of none, 5; null when it cannot be read.</summary>
    public string? Flavour(int flavour) =>
        _words.Text(_texts.Bank, flavour is >= 0 and < FlavourCount ? _texts.FlavourFirstEntry + flavour : _texts.NoFlavourEntry);

    /// <summary>The sentence of a characteristic, from its stat and remainder; null when it cannot be read.</summary>
    public string? CharacteristicSentence(int stat, int remainder) =>
        _words.Text(_texts.Bank, _texts.CharacteristicFirstEntry + (stat * Characteristic.SentencesPerStat) + remainder);

    public string? MoveCancel() => _words.Text(_texts.Bank, _texts.MoveCancelEntry);

    /// <summary>The label of a stat, 0 to 5: the HP, Attack, Defense, Special Attack, Special Defense and Speed; null when it cannot be read.</summary>
    public string? StatLabel(int stat) => _words.Text(_texts.Bank, _texts.Skills.LabelFirstEntry + stat);

    public string? AbilityLabel() => _words.Text(_texts.Bank, _texts.Skills.LabelFirstEntry + StatCount);

    public string? AbilityName(int ability) => _words.Text(_texts.Skills.AbilityNamesBank, ability);

    public string? AbilityDescription(int ability) => _words.Text(_texts.Skills.AbilityDescriptionsBank, ability);

    public string? NoItem() => _words.Text(_texts.Bank, _texts.NoItemEntry);

    public string? UnknownNumber() => _words.Text(_texts.Bank, _texts.UnknownNumberEntry);

    public string? Item(int item) => _items.Name(item);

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
