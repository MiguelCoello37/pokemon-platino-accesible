namespace AccessiblePlatinum.Core;

/// <summary>
/// Where things live in one ROM version's cartridge: the numbers of its files,
/// of the text banks inside its texts file, and of the entries in them. Each
/// entry is named; <see cref="RomVersions"/> cites where it comes from.
/// </summary>
public sealed class RomTable
{
    public RomTable(int textsFile, int moveDataFile, int moveNamesBank, int typeNamesBank, int speciesNamesBank, BattleTexts battleTexts, ItemTexts itemTexts, int landDataFile, int itemDataFile, TeamTexts teamTexts, int moveDescriptionsBank, ForgetMoveTexts forgetMoveTexts, BattleSwitchTexts battleSwitchTexts, BattleBagTexts battleBagTexts, MainMenuTexts mainMenuTexts, PokemonDataTexts pokemonDataTexts, RegionMapTexts regionMapTexts, int speciesDataFile, int evolutionsFile)
    {
        SpeciesDataFile = speciesDataFile;
        EvolutionsFile = evolutionsFile;
        RegionMapTexts = regionMapTexts;
        MainMenuTexts = mainMenuTexts;
        BattleBagTexts = battleBagTexts;
        BattleSwitchTexts = battleSwitchTexts;
        PokemonDataTexts = pokemonDataTexts;
        MoveDescriptionsBank = moveDescriptionsBank;
        ForgetMoveTexts = forgetMoveTexts;
        ItemTexts = itemTexts;
        TeamTexts = teamTexts;
        LandDataFile = landDataFile;
        ItemDataFile = itemDataFile;
        TextsFile = textsFile;
        MoveDataFile = moveDataFile;
        MoveNamesBank = moveNamesBank;
        TypeNamesBank = typeNamesBank;
        SpeciesNamesBank = speciesNamesBank;
        BattleTexts = battleTexts;
    }

    /// <summary>The file of every text bank, `msgdata/pl_msg.narc`.</summary>
    public int TextsFile { get; }

    /// <summary>The file of the moves' data, `poketool/waza/pl_waza_tbl.narc`: one member per move.</summary>
    public int MoveDataFile { get; }

    /// <summary>The file of the maps' terrain, `fielddata/land_data/land_data.narc`: one member per land.</summary>
    public int LandDataFile { get; }

    /// <summary>The file of the items' data, `itemtool/itemdata/pl_item_data.narc`: one member per item with data.</summary>
    public int ItemDataFile { get; }

    /// <summary>The file of the species' data, `poketool/personal/pl_personal.narc`: one member per species, then those of some forms.</summary>
    public int SpeciesDataFile { get; }

    /// <summary>The file of the species' evolutions, `poketool/personal/evo.narc`: one member per species.</summary>
    public int EvolutionsFile { get; }

    /// <summary>The bank of the moves' names, by move number.</summary>
    public int MoveNamesBank { get; }

    /// <summary>The bank of the moves' descriptions, by move number.</summary>
    public int MoveDescriptionsBank { get; }

    /// <summary>The bank of the types' names, by type.</summary>
    public int TypeNamesBank { get; }

    /// <summary>The bank of the species' names, by species number.</summary>
    public int SpeciesNamesBank { get; }

    /// <summary>The battle menus' words.</summary>
    public BattleTexts BattleTexts { get; }

    /// <summary>The items' descriptions and the Bag's words.</summary>
    public ItemTexts ItemTexts { get; }

    /// <summary>The forget-move screen's words.</summary>
    public ForgetMoveTexts ForgetMoveTexts { get; }

    /// <summary>The battle's switch screen's words.</summary>
    public BattleSwitchTexts BattleSwitchTexts { get; }

    /// <summary>The battle Bag's words.</summary>
    public BattleBagTexts BattleBagTexts { get; }

    /// <summary>The words of a Pokémon's data.</summary>
    public PokemonDataTexts PokemonDataTexts { get; }

    /// <summary>The team screen's words.</summary>
    public TeamTexts TeamTexts { get; }

    public RegionMapTexts RegionMapTexts { get; }

    /// <summary>The main menu's words.</summary>
    public MainMenuTexts MainMenuTexts { get; }
}
