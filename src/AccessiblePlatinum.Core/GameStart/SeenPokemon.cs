using System;

namespace AccessiblePlatinum.Core;

/// <summary>The count of Pokémon seen the main menu shows (docs/implementation/main-menu.md).</summary>
public static class SeenPokemon
{
    /// <summary>The last species; the game sets bits past it that are no species.</summary>
    private const int LastSpecies = 493;

    /// <summary>The bytes of bits of the species seen, species 1 first.</summary>
    public const int Length = 64;

    /// <summary>
    /// The seen species with a number in Sinnoh's Pokédex, or every seen one with the national Pokédex; null when a
    /// number can't be read.
    /// </summary>
    public static int? Count(byte[] seen, bool national, Func<int, int?> sinnohNumber)
    {
        var count = 0;
        for (var species = 1; species <= LastSpecies; species++)
        {
            if ((seen[(species - 1) / 8] & (1 << ((species - 1) % 8))) == 0)
            {
                continue;
            }

            var number = national ? species : sinnohNumber(species);
            if (number is null)
            {
                return null;
            }

            count += number > 0 ? 1 : 0;
        }

        return count;
    }
}
