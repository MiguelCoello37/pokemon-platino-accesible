using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What the cartridge says of a species, read each time it is asked for: the TMs and HMs it learns and the stones it
/// evolves with (pret/pokeplatinum, commit 79f40c4: `poketool/personal`; docs/implementation/party-screen.md).
/// </summary>
internal sealed class SpeciesData
{
    // TM01 to TM92 and HM01 to HM08 (include/constants/items.h), a bit each after the 28 bytes of the species' data.
    private const int FirstMachine = 328;
    private const int LastMachine = 427;
    private const uint MachinesOffset = 28;
    private const int MachinesLength = 16;
    private const int BitsPerByte = 8;

    // A species' evolutions: seven entries of method, parameter and species, 2 bytes each.
    private const int Evolutions = 7;
    private const int EvolutionLength = 6;
    private const int ParameterOffset = 2;
    private const int ByStone = 7;
    private const int ByStoneMale = 16;
    private const int ByStoneFemale = 17;

    // The species whose other forms have a member of their own, and what is added to the form to get it (src/pokemon.c).
    private static readonly Dictionary<int, int> FormMembers = new()
    {
        [386] = 495, // Deoxys
        [413] = 498, // Wormadam
        [487] = 500, // Giratina
        [492] = 501, // Shaymin
        [479] = 502, // Rotom
    };

    private readonly IRom _rom;
    private readonly int _speciesDataFile;
    private readonly int _evolutionsFile;

    public SpeciesData(IRom rom, int speciesDataFile, int evolutionsFile)
    {
        _rom = rom;
        _speciesDataFile = speciesDataFile;
        _evolutionsFile = evolutionsFile;
    }

    /// <summary>Whether a species in a form learns what a TM or an HM teaches, by its item number; null when it isn't one or can't be read.</summary>
    public bool? LearnsMachine(int species, int form, int item)
    {
        if (item is < FirstMachine or > LastMachine)
        {
            return null;
        }

        var member = form != 0 && FormMembers.TryGetValue(species, out var forms) ? forms + form : species;
        var machine = item - FirstMachine;
        return Read(_speciesDataFile, member, MachinesOffset, MachinesLength) is { } machines
            ? (machines[machine / BitsPerByte] & (1 << (machine % BitsPerByte))) != 0
            : null;
    }

    /// <summary>Whether a species of that gender evolves by using a stone, by its item number; null when it can't be read.</summary>
    public bool? EvolvesWith(int species, int stone, PokemonGender gender) =>
        Read(_evolutionsFile, species, 0, Evolutions * EvolutionLength) is { } evolutions
            ? Enumerable.Range(0, Evolutions).Select(entry => entry * EvolutionLength).Any(entry =>
                IsByStone(LittleEndian.UInt16(evolutions, entry), gender)
                && LittleEndian.UInt16(evolutions, entry + ParameterOffset) == stone)
            : null;

    private static bool IsByStone(int method, PokemonGender gender) => method switch
    {
        ByStone => true,
        ByStoneMale => gender == PokemonGender.Male,
        ByStoneFemale => gender == PokemonGender.Female,
        _ => false,
    };

    private byte[]? Read(int file, int member, uint offset, int length)
    {
        var bytes = new byte[length];
        return RomArchive.TryFindMember(_rom, file, member, out var start, out var available)
            && available >= offset + length && _rom.TryReadBytes(start + offset, bytes)
            ? bytes
            : null;
    }
}
