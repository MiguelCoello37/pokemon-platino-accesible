namespace AccessiblePlatinum.Core;

/// <summary>
/// Which of the sixteen sentences of when and where the game writes for a Pokémon that isn't an egg: the same chain of
/// conditions as `DeterminePokemonStatus` (pret/pokeplatinum, src/unk_02092494.c) without its branch of eggs.
/// </summary>
internal static class MetOrigin
{
    /// <summary>The places the game keeps for special origins are numbered from here (`SpecialMetLoc_GetId(1, n)`, src/unk_02017038.c): the first of the ones that come from other games.</summary>
    public const int OtherGamesFirstPlace = 2000;

    // `SpecialMetLoc_GetId(0, 55)`, and the places of kind 1 and 2 that tell one origin from another.
    private const int PalPark = 55;
    private const int Trade = OtherGamesFirstPlace + 1;
    private const int FatefulEgg = OtherGamesFirstPlace + 2;
    private const int EventEgg = 3001;

    // The places of kind 1 whose eggs have their own sentence: 0, 1, 9, 10 and 11.
    private static readonly int[] EggsOfOtherGames =
        { OtherGamesFirstPlace, OtherGamesFirstPlace + 1, OtherGamesFirstPlace + 9, OtherGamesFirstPlace + 10, OtherGamesFirstPlace + 11 };

    /// <summary>The number 0 to 15 of the sentence; 15 is the one of a Pokémon that came from another game.</summary>
    public static int Of(bool isPlayersOwn, bool fateful, int eggPlace, int metPlace)
    {
        if (eggPlace == 0)
        {
            return NotFromAnEgg(isPlayersOwn, fateful, metPlace);
        }

        return fateful ? FatefulFromAnEgg(isPlayersOwn, eggPlace) : FromAnEgg(isPlayersOwn, eggPlace);
    }

    private static int NotFromAnEgg(bool isPlayersOwn, bool fateful, int metPlace)
    {
        if (metPlace == PalPark)
        {
            return 15;
        }

        if (fateful)
        {
            return isPlayersOwn ? 7 : 8;
        }

        if (metPlace == Trade)
        {
            return 2;
        }

        return isPlayersOwn ? 0 : 1;
    }

    private static int FatefulFromAnEgg(bool isPlayersOwn, int eggPlace)
    {
        if (eggPlace == FatefulEgg)
        {
            return isPlayersOwn ? 13 : 14;
        }

        if (eggPlace == EventEgg)
        {
            return isPlayersOwn ? 11 : 12;
        }

        return isPlayersOwn ? 9 : 10;
    }

    private static int FromAnEgg(bool isPlayersOwn, int eggPlace)
    {
        if (System.Array.IndexOf(EggsOfOtherGames, eggPlace) >= 0)
        {
            return isPlayersOwn ? 5 : 6;
        }

        return isPlayersOwn ? 3 : 4;
    }
}
