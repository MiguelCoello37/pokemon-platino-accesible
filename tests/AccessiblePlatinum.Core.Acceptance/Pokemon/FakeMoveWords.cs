using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The battle menus' words in the cartridge, as the Spanish Platinum keeps them: the
/// moves' names, the types' names and the battle's texts, banks of the texts file; and
/// the moves' data, with each move's type and, for the forget-move screen, its class,
/// power, accuracy, PP and description. Plain numbers, as in every fake (plan core/st-20, section 1;
/// docs/implementation/forget-move-screen.md).
/// </summary>
public static class FakeMoveWords
{
    /// <summary>The moves menu's button to go back, in the battle's texts.</summary>
    public const int MovesGoBackText = 929;

    private const int TextsFile = 379;
    private const int MoveDataFile = 420;
    private const int BattlePartyBank = 3;
    private const int BattleTextsBank = 368;
    private const int TypeNamesBank = 624;
    private const int DescriptionsBank = 646;
    private const int MoveNamesBank = 647;
    private const int MoveDataLength = 16;
    private const int ClassOffset = 2;
    private const int PowerOffset = 3;
    private const int TypeOffset = 4;
    private const int AccuracyOffset = 5;
    private const int PpOffset = 6;

    // By the move's class number: physical, special, status. Their names are entries 54, 56 and 55 of the screen's bank.
    private static readonly (string Name, int Entry)[] Classes = [("físico", 54), ("especial", 56), ("estado", 55)];

    /// <summary>Puts in the cartridge these moves, by number, with their names and types, and these of the battle's texts, by entry.</summary>
    public static void Write(FakeRom rom, IReadOnlyList<(int Move, string Name, string Type)> moves, IReadOnlyDictionary<int, string> battleTexts)
    {
        var types = WriteNames(rom, moves, battleTexts);
        if (moves.Count > 0)
        {
            rom.SetFile(MoveDataFile, FakeRom.Archive(MoveData(moves, types)));
        }
    }

    /// <summary>The same, for the forget-move screen: each move with all its data and its description.</summary>
    public static void WriteSheetMoves(FakeRom rom, IReadOnlyList<(int Number, FakeSheetMove Move)> moves, IReadOnlyDictionary<int, string> battleTexts)
    {
        var named = moves.Select(each => (each.Number, each.Move.Name, each.Move.Type)).ToList();
        var types = WriteNames(rom, named, battleTexts);
        if (moves.Count == 0)
        {
            return;
        }

        var data = MoveData(named, types);
        foreach (var (number, move) in moves)
        {
            data[number][ClassOffset] = (byte)System.Array.FindIndex(Classes, @class => @class.Name == move.Class);
            data[number][PowerOffset] = (byte)move.Power;
            data[number][AccuracyOffset] = (byte)move.Accuracy;
            data[number][PpOffset] = (byte)move.PpMaximum;
            rom.AddText(TextsFile, DescriptionsBank, number, move.Description);
        }

        rom.SetFile(MoveDataFile, FakeRom.Archive(data));
    }

    /// <summary>The forget-move screen's words: the classes, the two buttons that confirm and, once there, the warning of an HM move.</summary>
    public static void WriteForgetMoveScreen(FakeRom rom, string confirm, string confirmNew, string? warning)
    {
        foreach (var (name, entry) in Classes)
        {
            rom.AddText(TextsFile, BattlePartyBank, entry, name);
        }

        rom.AddText(TextsFile, BattlePartyBank, 58, confirm);
        rom.AddText(TextsFile, BattlePartyBank, 59, confirmNew);
        if (warning is not null)
        {
            rom.AddText(TextsFile, BattlePartyBank, 60, warning);
        }
    }

    private static List<string> WriteNames(FakeRom rom, IReadOnlyList<(int Move, string Name, string Type)> moves, IReadOnlyDictionary<int, string> battleTexts)
    {
        var types = moves.Select(move => move.Type).Distinct().ToList();
        for (var type = 0; type < types.Count; type++)
        {
            rom.AddText(TextsFile, TypeNamesBank, type, types[type]);
        }

        foreach (var (move, name, _) in moves)
        {
            rom.AddText(TextsFile, MoveNamesBank, move, name);
        }

        foreach (var text in battleTexts)
        {
            rom.AddText(TextsFile, BattleTextsBank, text.Key, text.Value);
        }

        return types;
    }

    private static List<byte[]> MoveData(IReadOnlyList<(int Move, string Name, string Type)> moves, List<string> types)
    {
        var data = Enumerable.Range(0, moves.Max(move => move.Move) + 1).Select(_ => Enumerable.Repeat(FakeMemory.Filler, MoveDataLength).ToArray()).ToList();
        foreach (var (move, _, type) in moves)
        {
            data[move][TypeOffset] = (byte)types.IndexOf(type);
        }

        return data;
    }
}
