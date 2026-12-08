namespace AccessiblePlatinum.Core;

/// <summary>
/// Where things live in one ROM version's cartridge: the numbers of its files,
/// of the text banks inside its texts file, and of the entries in them. Each
/// entry is named; <see cref="RomVersions"/> cites where it comes from.
/// </summary>
public sealed class RomTable
{
    public RomTable(int textsFile, int moveDataFile, int moveNamesBank, int typeNamesBank, int battleTextsBank, int goBackText)
    {
        TextsFile = textsFile;
        MoveDataFile = moveDataFile;
        MoveNamesBank = moveNamesBank;
        TypeNamesBank = typeNamesBank;
        BattleTextsBank = battleTextsBank;
        GoBackText = goBackText;
    }

    /// <summary>The file of every text bank, `msgdata/pl_msg.narc`.</summary>
    public int TextsFile { get; }

    /// <summary>The file of the moves' data, `poketool/waza/pl_waza_tbl.narc`: one member per move.</summary>
    public int MoveDataFile { get; }

    /// <summary>The bank of the moves' names, by move number.</summary>
    public int MoveNamesBank { get; }

    /// <summary>The bank of the types' names, by type.</summary>
    public int TypeNamesBank { get; }

    /// <summary>The bank of the battle's texts.</summary>
    public int BattleTextsBank { get; }

    /// <summary>The moves menu's button to go back (`BattleStrings_Text_Cancel2`), in <see cref="BattleTextsBank"/>.</summary>
    public int GoBackText { get; }
}
