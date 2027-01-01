namespace AccessiblePlatinum.Core;

/// <summary>
/// The numbers the game gives to where a Pokémon was met (`SpecialMetLoc_GetId(kind, number)`, pret/pokeplatinum,
/// src/unk_02017038.c): the places of the game itself are numbered from 1, the special places of other games from 2000 and
/// those of events from 3000. Which bank names a place follows from its kind.
/// </summary>
internal static class MetLocations
{
    /// <summary>`SpecialMetLoc_GetId(0, 55)`: where a Pokémon that arrived from Pal Park is said to be met.</summary>
    public const int PalPark = 55;

    /// <summary>The first number of kind 1, the special places of other games, of trades and of eggs got elsewhere.</summary>
    public const int OtherGamesFirst = 2000;

    /// <summary>The first number of kind 2, the places of events.</summary>
    public const int EventsFirst = 3000;

    public const int Trade = OtherGamesFirst + 1;
    public const int FatefulEgg = OtherGamesFirst + 2;
    public const int EventEgg = EventsFirst + 1;

    /// <summary>
    /// What block D keeps in place of the place of a Pokémon of an event: the game then reads the real one from block B
    /// (`FATEFUL_ENCOUNTER_LOCATION`, src/pokemon.c).
    /// </summary>
    public const int FatefulMarker = EventsFirst + 2;

    // The special places of kind 1 whose names are the games a Pokémon came from.
    private const int Kanto = OtherGamesFirst + 3;
    private const int Johto = OtherGamesFirst + 4;
    private const int Hoenn = OtherGamesFirst + 5;
    private const int Sinnoh = OtherGamesFirst + 7;
    private const int FarAway = OtherGamesFirst + 8;

    // The games, as the game numbers its versions (include/constants/versions.h).
    private const int Sapphire = 1;
    private const int Ruby = 2;
    private const int Emerald = 3;
    private const int FireRed = 4;
    private const int LeafGreen = 5;
    private const int HeartGold = 7;
    private const int SoulSilver = 8;
    private const int GameCube = 15;

    /// <summary>The place whose name is the game a Pokémon came from (`InitializeAlternateMetInfoString`); Sinnoh's for the others.</summary>
    public static int OfGame(int game) => game switch
    {
        FireRed or LeafGreen => Kanto,
        HeartGold or SoulSilver => Johto,
        Sapphire or Ruby or Emerald => Hoenn,
        GameCube => FarAway,
        _ => Sinnoh,
    };
}
