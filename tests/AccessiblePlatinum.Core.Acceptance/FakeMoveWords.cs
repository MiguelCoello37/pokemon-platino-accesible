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
    private const byte Filler = 0xA5;

    /// <summary>Puts in the cartridge these moves, by number, with their names and types, and these of the battle's texts, by entry.</summary>
    public static void Write(FakeRom rom, IReadOnlyList<(int Move, string Name, string Type)> moves, IReadOnlyDictionary<int, string> battleTexts)
    {
        var types = moves.Select(move => move.Type).Distinct().ToList();
        var names = new string?[moves.Select(move => move.Move).DefaultIfEmpty(0).Max() + 1];
        var data = Enumerable.Range(0, names.Length).Select(_ => Enumerable.Repeat(Filler, MoveDataLength).ToArray()).ToList();
        foreach (var (move, name, type) in moves)
        {
            names[move] = name;
            data[move][TypeOffset] = (byte)types.IndexOf(type);
        }

        var battleBank = new string?[battleTexts.Keys.DefaultIfEmpty(0).Max() + 1];
        foreach (var text in battleTexts)
        {
            battleBank[text.Key] = text.Value;
        }

        var banks = new byte[MoveNamesBank + 1][];
        for (var bank = 0; bank < banks.Length; bank++)
        {
            banks[bank] = bank switch
            {
                BattleTextsBank => FakeRom.Bank(battleBank),
                TypeNamesBank => FakeRom.Bank(types),
                MoveNamesBank => FakeRom.Bank(names),
                _ => FakeRom.Bank(new string?[] { "Otro texto" }),
            };
        }

        rom.SetFile(TextsFile, FakeRom.Archive(banks));
        rom.SetFile(MoveDataFile, FakeRom.Archive(data));
    }
}
