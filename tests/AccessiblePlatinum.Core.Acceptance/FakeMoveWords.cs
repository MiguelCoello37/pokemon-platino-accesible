using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The battle menus' words in the cartridge, as the Spanish Platinum keeps them: the
/// moves' names, the types' names and the battle's texts, banks of the texts file; and
/// the moves' data, with each move's type. Plain numbers, as in every fake (plan core/st-20, section 1).
/// </summary>
public static class FakeMoveWords
{
    /// <summary>The moves menu's button to go back, in the battle's texts.</summary>
    public const int MovesGoBackText = 929;

    private const int TextsFile = 379;
    private const int MoveDataFile = 420;
    private const int BattleTextsBank = 368;
    private const int TypeNamesBank = 624;
    private const int MoveNamesBank = 647;
    private const int MoveDataLength = 16;
    private const int TypeOffset = 4;

    /// <summary>Puts in the cartridge these moves, by number, with their names and types, and these of the battle's texts, by entry.</summary>
    public static void Write(FakeRom rom, IReadOnlyList<(int Move, string Name, string Type)> moves, IReadOnlyDictionary<int, string> battleTexts)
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

        if (moves.Count > 0)
        {
            rom.SetFile(MoveDataFile, MoveData(moves, types));
        }
    }

    private static int IndexOf(IReadOnlyList<string> types, string type)
    {
        for (var i = 0; i < types.Count; i++)
        {
            if (types[i] == type)
            {
                return i;
            }
        }

        return -1;
    }

    private static byte[] MoveData(IReadOnlyList<(int Move, string Name, string Type)> moves, IReadOnlyList<string> types)
    {
        var data = Enumerable.Range(0, moves.Max(move => move.Move) + 1).Select(_ => Enumerable.Repeat(FakeMemory.Filler, MoveDataLength).ToArray()).ToList();
        foreach (var (move, _, type) in moves)
        {
            data[move][TypeOffset] = (byte)IndexOf(types, type);
        }

        return FakeRom.Archive(data);
    }
}
