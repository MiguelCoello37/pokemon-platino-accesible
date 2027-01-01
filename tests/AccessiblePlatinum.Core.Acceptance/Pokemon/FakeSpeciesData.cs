using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The cartridge's two tables by species: the TMs and HMs each one learns, and how it evolves. Plain numbers, as in
/// every fake (docs/implementation/party-screen.md).
/// </summary>
public static class FakeSpeciesData
{
    public const ushort ByStone = 7;

    private const int SpeciesDataFile = 396;
    private const int EvolutionsFile = 392;
    private const int MemberCount = 508;
    private const int MemberLength = 44;
    private const int MachinesOffset = 28;
    private const int MachineBits = 128;
    private const int FirstMachine = 328;
    private const ushort OtherStone = 83;
    private const ushort ByLevel = 4;

    /// <summary>
    /// Writes both for a team and the item in use. A species that doesn't learn the TM learns every other, and one the
    /// stone doesn't work on evolves with another stone and at the level with the stone's number: reading the wrong
    /// place gives the wrong word.
    /// </summary>
    public static void Write(FakeRom rom, IEnumerable<TeamGame.Member> team, ushort item)
    {
        var species = Empty();
        var evolutions = Empty();
        foreach (var member in team)
        {
            var data = species[member.SpeciesDataMember ?? member.Species];
            foreach (var machine in Enumerable.Range(0, MachineBits).Where(bit => (bit == item - FirstMachine) == member.LearnsTheMachine))
            {
                data[MachinesOffset + (machine / 8)] |= (byte)(1 << (machine % 8));
            }

            WriteEvolution(evolutions[member.Species], 0, ByLevel, item);
            WriteEvolution(evolutions[member.Species], 1, ByStone, OtherStone);
            WriteEvolution(evolutions[member.Species], 6, member.StoneMethod, member.EvolvesWithTheStone ? item : OtherStone);
        }

        rom.SetFile(SpeciesDataFile, FakeRom.Archive(species));
        rom.SetFile(EvolutionsFile, FakeRom.Archive(evolutions));
    }

    private static byte[][] Empty() => Enumerable.Range(0, MemberCount).Select(_ => new byte[MemberLength]).ToArray();

    private static void WriteEvolution(byte[] data, int entry, ushort method, ushort parameter)
    {
        BitConverter.GetBytes(method).CopyTo(data, entry * 6);
        BitConverter.GetBytes(parameter).CopyTo(data, (entry * 6) + 2);
        BitConverter.GetBytes((ushort)1).CopyTo(data, (entry * 6) + 4);
    }
}
