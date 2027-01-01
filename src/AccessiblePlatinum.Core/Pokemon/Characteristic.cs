namespace AccessiblePlatinum.Core;

/// <summary>
/// The characteristic of a Pokémon, as the game works it out from its personality and its IVs (pokeplatinum,
/// `InitializeIVsString`): the stat whose IV is highest, looking from the stat the personality points to, and
/// that IV's remainder by 5.
/// </summary>
internal static class Characteristic
{
    /// <summary>How many sentences each stat has: the remainder of its IV by this number picks one.</summary>
    public const int SentencesPerStat = 5;

    /// <summary>The stat, 0 to 5 in the order of the IVs, and the remainder, 0 to 4.</summary>
    public static (int Stat, int Remainder) Of(uint personality, int[] ivs)
    {
        var first = (int)(personality % (uint)ivs.Length);
        var best = first;
        for (var step = 1; step < ivs.Length; step++)
        {
            var stat = (first + step) % ivs.Length;
            if (ivs[stat] > ivs[best])
            {
                best = stat;
            }
        }

        return (best, ivs[best] % SentencesPerStat);
    }
}
