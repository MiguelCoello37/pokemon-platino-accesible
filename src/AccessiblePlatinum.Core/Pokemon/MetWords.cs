namespace AccessiblePlatinum.Core;

/// <summary>
/// The sentence of when and where a Pokémon was met, made as the game makes it from its own words
/// (`InitializePokemonMetInfoString` and `InitializeAlternateMetInfoString`, pret/pokeplatinum, src/unk_02092494.c): the
/// message of its origin, with the dates, the level and the places' names in the places the message holds for them.
/// </summary>
internal sealed class MetWords
{
    // The values the messages hold, by their number (`StringTemplate_SetNumber` and the like, with these indexes).
    private const int MetYear = 0;
    private const int MetMonth = 1;
    private const int MetDay = 2;
    private const int MetLevel = 3;
    private const int MetLocation = 4;
    private const int EggYear = 5;
    private const int EggMonth = 6;
    private const int EggDay = 7;
    private const int EggLocation = 8;
    private const int ValueCount = 9;

    // The game keeps the year as two digits since 2000, and its messages write the "20" before it.
    private const int YearModulus = 100;
    private const string YearFormat = "D2";

    private readonly IRom _rom;
    private readonly int _textsFile;
    private readonly int _dataBank;
    private readonly RomWords _words;
    private readonly MetTexts _texts;

    public MetWords(IRom rom, int textsFile, int dataBank, RomWords words, MetTexts texts)
    {
        _rom = rom;
        _textsFile = textsFile;
        _dataBank = dataBank;
        _words = words;
        _texts = texts;
    }

    /// <summary>The sentence of a Pokémon that isn't an egg; null when anything it is made of can't be read.</summary>
    public string? Sentence(PokemonBlocks blocks, PlayerTrainer player)
    {
        var origin = MetOrigin.Of(player.Owns(blocks), blocks.IsFateful, blocks.EggLocation, blocks.MetLocation);
        if (RomText.Read(_rom, _textsFile, _dataBank, _texts.FirstSentenceEntry + origin) is not { } message
            || Values(blocks, origin) is not { } values)
        {
            return null;
        }

        var sentence = GameTemplate.Format(message, values);
        return sentence.Length == 0 ? null : sentence;
    }

    private string?[]? Values(PokemonBlocks blocks, int origin)
    {
        var values = new string?[ValueCount];
        values[MetYear] = Year(blocks.MetYear);
        values[MetDay] = blocks.MetDay.ToString();
        values[MetLevel] = blocks.MetLevel.ToString();
        values[MetMonth] = Month(blocks.MetMonth);
        values[MetLocation] = Location(origin == MetOrigin.FromAnotherGame ? MetLocations.OfGame(blocks.OriginGame) : blocks.MetLocation);
        if (values[MetMonth] is null || values[MetLocation] is null)
        {
            return null;
        }

        if (blocks.EggLocation == 0)
        {
            return values;
        }

        values[EggYear] = Year(blocks.EggYear);
        values[EggDay] = blocks.EggDay.ToString();
        values[EggMonth] = Month(blocks.EggMonth);
        values[EggLocation] = Location(blocks.EggLocation);
        return values[EggMonth] is null || values[EggLocation] is null ? null : values;
    }

    private static string Year(int year) => (year % YearModulus).ToString(YearFormat);

    // As the game does: a month out of 1 to 12 is January.
    private string? Month(int month) => _words.Text(_texts.MonthNamesBank, month is >= 1 and <= 12 ? month - 1 : 0);

    // As `StringTemplate_SetMetLocationName` does: the place's number says which bank its name is in; the place 0 is the
    // mystery zone, and a number the bank has no name for gets the game's own "far away" name.
    private string? Location(int place)
    {
        if (place == 0)
        {
            return _words.Text(_texts.SpecialNamesBank, _texts.MysteryZoneEntry);
        }

        var (bank, entry) = place < MetLocations.OtherGamesFirst ? (_texts.LocationNamesBank, place)
            : place < MetLocations.EventsFirst ? (_texts.SpecialNamesBank, place - MetLocations.OtherGamesFirst)
            : (_texts.EventNamesBank, place - MetLocations.EventsFirst);
        return _words.Text(bank, entry) ?? _words.Text(_texts.EventNamesBank, _texts.UnknownEventEntry);
    }
}
