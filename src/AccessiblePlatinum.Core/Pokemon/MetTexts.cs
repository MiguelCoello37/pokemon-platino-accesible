namespace AccessiblePlatinum.Core;

/// <summary>
/// Where the words of when and where a Pokémon was met are in a ROM version: the banks of the months and of the places'
/// names, and the data screen's own entries for the sixteen sentences (docs/implementation/pokemon-data-screen.md).
/// </summary>
public sealed class MetTexts
{
    public MetTexts(int monthNamesBank, int locationNamesBank, int eventNamesBank, int specialNamesBank, int firstSentenceEntry,
        int mysteryZoneEntry, int unknownEventEntry)
    {
        MonthNamesBank = monthNamesBank;
        LocationNamesBank = locationNamesBank;
        EventNamesBank = eventNamesBank;
        SpecialNamesBank = specialNamesBank;
        FirstSentenceEntry = firstSentenceEntry;
        MysteryZoneEntry = mysteryZoneEntry;
        UnknownEventEntry = unknownEventEntry;
    }

    /// <summary>The twelve months' names, from January.</summary>
    public int MonthNamesBank { get; }

    /// <summary>The names of the places of the game, numbered from 1 (0 is the mystery zone).</summary>
    public int LocationNamesBank { get; }

    /// <summary>The names of the places of the events, from the number 3000 of the place.</summary>
    public int EventNamesBank { get; }

    /// <summary>The names of the special places: of other games, of a trade, of the guardería, from the number 2000 of the place.</summary>
    public int SpecialNamesBank { get; }

    /// <summary>The data screen's entry of the sentence 0; the others follow it, up to the one of another game.</summary>
    public int FirstSentenceEntry { get; }

    /// <summary>The entry of the special places' bank that names the place 0.</summary>
    public int MysteryZoneEntry { get; }

    /// <summary>The entry of the events' bank the game names a place with when it has no name for it.</summary>
    public int UnknownEventEntry { get; }
}
