namespace AccessiblePlatinum.Core;

/// <summary>
/// Which of the sixteen sentences of when and where the game writes for a Pokémon that isn't an egg: the same chain of
/// conditions as `DeterminePokemonStatus` (pret/pokeplatinum, src/unk_02092494.c) without its branch of eggs. Each
/// sentence is named for the pair of cases the game tells apart by whether the player got the Pokémon themselves.
/// </summary>
internal static class MetOrigin
{
    public const int Caught = 0;
    public const int CaughtByAnother = 1;
    public const int Arrived = 2;
    public const int HatchedFromAnEgg = 3;
    public const int HatchedFromAnEggOfAnother = 4;
    public const int HatchedFromAnEggOfAnotherGame = 5;
    public const int HatchedFromAnEggOfAnotherGameOfAnother = 6;
    public const int Fateful = 7;
    public const int FatefulOfAnother = 8;
    public const int FatefulEgg = 9;
    public const int FatefulEggOfAnother = 10;
    public const int EventEgg = 11;
    public const int EventEggOfAnother = 12;
    public const int FatefulTradedEgg = 13;
    public const int FatefulTradedEggOfAnother = 14;

    /// <summary>The sentence of a Pokémon that came from another game, whose place is the name of that game.</summary>
    public const int FromAnotherGame = 15;

    // The places of kind 1 whose eggs have a sentence of their own: the first, the trade and the three last.
    private static readonly int[] EggsGotElsewhere =
    {
        MetLocations.OtherGamesFirst, MetLocations.Trade, MetLocations.OtherGamesFirst + 9, MetLocations.OtherGamesFirst + 10, MetLocations.OtherGamesFirst + 11,
    };

    public static int Of(bool isPlayersOwn, bool fateful, int eggLocation, int metLocation)
    {
        if (eggLocation == 0)
        {
            return NotFromAnEgg(isPlayersOwn, fateful, metLocation);
        }

        return fateful ? FatefulFromAnEgg(isPlayersOwn, eggLocation) : FromAnEgg(isPlayersOwn, eggLocation);
    }

    private static int NotFromAnEgg(bool isPlayersOwn, bool fateful, int metLocation)
    {
        if (metLocation == MetLocations.PalPark)
        {
            return FromAnotherGame;
        }

        if (fateful)
        {
            return isPlayersOwn ? Fateful : FatefulOfAnother;
        }

        if (metLocation == MetLocations.Trade)
        {
            return Arrived;
        }

        return isPlayersOwn ? Caught : CaughtByAnother;
    }

    private static int FatefulFromAnEgg(bool isPlayersOwn, int eggLocation)
    {
        if (eggLocation == MetLocations.FatefulEgg)
        {
            return isPlayersOwn ? FatefulTradedEgg : FatefulTradedEggOfAnother;
        }

        if (eggLocation == MetLocations.EventEgg)
        {
            return isPlayersOwn ? EventEgg : EventEggOfAnother;
        }

        return isPlayersOwn ? FatefulEgg : FatefulEggOfAnother;
    }

    private static int FromAnEgg(bool isPlayersOwn, int eggLocation)
    {
        if (System.Array.IndexOf(EggsGotElsewhere, eggLocation) >= 0)
        {
            return isPlayersOwn ? HatchedFromAnEggOfAnotherGame : HatchedFromAnEggOfAnotherGameOfAnother;
        }

        return isPlayersOwn ? HatchedFromAnEgg : HatchedFromAnEggOfAnother;
    }
}
