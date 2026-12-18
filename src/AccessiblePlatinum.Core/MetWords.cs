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
    private const int MetPlace = 4;
    private const int EggYear = 5;
    private const int EggMonth = 6;
    private const int EggDay = 7;
    private const int EggPlace = 8;
    private const int ValueCount = 9;

    // The year is two digits, from 2000, and the messages write the "20" before it; the others take the room they need.
    private const int YearDigits = 100;
    private const string YearFormat = "D2";

    // The last of the sixteen: a Pokémon that came from another game, whose place is the name of that game.
    private const int OtherGameOrigin = 15;

    // The numbers of the places by their kind: the games' own from 1, the special ones from 2000 and the events' from 3000.
    private const int SpecialPlaces = MetOrigin.OtherGamesFirstPlace;
    private const int EventPlaces = 3000;

    // The special place that names each game a Pokémon may come from (`SpecialMetLoc_GetId(1, n)`).
    private const int SinnohGamesPlace = 7;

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

    /// <summary>The sentence of a Pokémon not hatched from an egg of the notes; null when anything it is made of can't be read.</summary>
    public string? Sentence(PokemonBlocks blocks, PlayerTrainer player)
    {
        var origin = MetOrigin.Of(blocks.IsPlayers(player), blocks.IsFateful, blocks.EggPlace, blocks.MetPlace);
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
        values[MetYear] = (blocks.MetYear % YearDigits).ToString(YearFormat);
        values[MetDay] = blocks.MetDay.ToString();
        values[MetLevel] = blocks.MetLevel.ToString();
        values[MetMonth] = Month(blocks.MetMonth);
        values[MetPlace] = origin == OtherGameOrigin ? Place(SpecialPlaces + GamePlace(blocks.OriginGame)) : Place(blocks.MetPlace);
        if (values[MetMonth] is null || values[MetPlace] is null)
        {
            return null;
        }

        if (blocks.EggPlace == 0)
        {
            return values;
        }

        values[EggYear] = (blocks.EggYear % YearDigits).ToString(YearFormat);
        values[EggDay] = blocks.EggDay.ToString();
        values[EggMonth] = Month(blocks.EggMonth);
        values[EggPlace] = Place(blocks.EggPlace);
        return values[EggMonth] is null || values[EggPlace] is null ? null : values;
    }

    // As the game does: a month out of 1 to 12 is January.
    private string? Month(int month) => _words.Text(_texts.MonthNamesBank, month is >= 1 and <= 12 ? month - 1 : 0);

    // The special place whose name is the game a Pokémon came from, by the game's number (`InitializeAlternateMetInfoString`).
    private static int GamePlace(int game) => game switch
    {
        4 or 5 => 3,
        7 or 8 => 4,
        1 or 2 or 3 => 5,
        15 => 8,
        _ => SinnohGamesPlace,
    };

    // As `StringTemplate_SetMetLocationName` does: the place's number says which bank its name is in, and the mystery zone and
    // a place the bank has no name for have the game's own.
    private string? Place(int place)
    {
        var (bank, entry) = place < SpecialPlaces ? (_texts.LocationNamesBank, place)
            : place < EventPlaces ? (_texts.SpecialNamesBank, place - SpecialPlaces)
            : (_texts.EventNamesBank, place - EventPlaces);
        if (place == 0)
        {
            return _words.Text(_texts.SpecialNamesBank, _texts.MysteryZoneEntry);
        }

        return _words.Text(bank, entry) ?? _words.Text(_texts.EventNamesBank, _texts.UnknownEventEntry);
    }
}
