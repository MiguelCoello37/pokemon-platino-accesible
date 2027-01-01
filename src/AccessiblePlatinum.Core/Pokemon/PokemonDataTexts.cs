namespace AccessiblePlatinum.Core;

/// <summary>Where the words of a Pokémon's data are in a ROM version: its bank of the texts file and the file of Sinnoh's numbers.</summary>
public sealed class PokemonDataTexts
{
    public PokemonDataTexts(int bank, int informationTitle, int notesTitle, int statsTitle, int conditionTitle, int movesTitle,
        int contestMovesTitle, int ribbonsTitle, int leaveEntry, int noItemEntry, int unknownNumberEntry, int sinnohNumbersFile,
        int natureFirstEntry, int flavourFirstEntry, int noFlavourEntry, int characteristicFirstEntry, int moveCancelEntry, int hmWarningEntry, MetTexts met, SkillsTexts skills)
    {
        Met = met;
        Skills = skills;
        Bank = bank;
        InformationTitle = informationTitle;
        NotesTitle = notesTitle;
        StatsTitle = statsTitle;
        ConditionTitle = conditionTitle;
        MovesTitle = movesTitle;
        ContestMovesTitle = contestMovesTitle;
        RibbonsTitle = ribbonsTitle;
        LeaveEntry = leaveEntry;
        NoItemEntry = noItemEntry;
        UnknownNumberEntry = unknownNumberEntry;
        SinnohNumbersFile = sinnohNumbersFile;
        NatureFirstEntry = natureFirstEntry;
        FlavourFirstEntry = flavourFirstEntry;
        NoFlavourEntry = noFlavourEntry;
        CharacteristicFirstEntry = characteristicFirstEntry;
        MoveCancelEntry = moveCancelEntry;
        HmWarningEntry = hmWarningEntry;
    }

    /// <summary>The words of when and where a Pokémon was met.</summary>
    public MetTexts Met { get; }

    /// <summary>The words of the stats page.</summary>
    public SkillsTexts Skills { get; }

    /// <summary>The data screen's own bank.</summary>
    public int Bank { get; }

    public int InformationTitle { get; }

    public int NotesTitle { get; }

    public int StatsTitle { get; }

    public int ConditionTitle { get; }

    public int MovesTitle { get; }

    public int ContestMovesTitle { get; }

    public int RibbonsTitle { get; }

    /// <summary>The word of the page that leaves.</summary>
    public int LeaveEntry { get; }

    /// <summary>What the screen shows with no item held.</summary>
    public int NoItemEntry { get; }

    /// <summary>What the screen shows for a species without a Pokédex number.</summary>
    public int UnknownNumberEntry { get; }

    /// <summary>The file of Sinnoh's Pokédex numbers, `poketool/pl_pokezukan.narc`: its first member, 2 bytes per species.</summary>
    public int SinnohNumbersFile { get; }

    /// <summary>The sentence of nature 0; the others follow it in the order of the natures.</summary>
    public int NatureFirstEntry { get; }

    /// <summary>The sentence of the favourite flavour 0 (spicy); the others follow it.</summary>
    public int FlavourFirstEntry { get; }

    /// <summary>The sentence of a Pokémon without a favourite flavour.</summary>
    public int NoFlavourEntry { get; }

    /// <summary>The characteristic of stat 0 with remainder 0; five per stat follow it, stat after stat.</summary>
    public int CharacteristicFirstEntry { get; }

    /// <summary>The label the moves page shows for the entry that leaves the selection.</summary>
    public int MoveCancelEntry { get; }

    /// <summary>What the page to choose a move to forget warns of an HM move.</summary>
    public int HmWarningEntry { get; }
}
