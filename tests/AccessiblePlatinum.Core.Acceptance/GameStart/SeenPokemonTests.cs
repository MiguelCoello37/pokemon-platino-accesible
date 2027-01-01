using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

public sealed class SeenPokemonTests
{
    [Test]
    public void OnlyTheSpeciesWithANumberInSinnohCount() =>
        Assert.That(SeenPokemon.Count(Seen(1, 2, 3), national: false, species => species == 2 ? 0 : species), Is.EqualTo(2));

    [Test]
    public void WithTheNationalPokedexEverySeenSpeciesCounts() =>
        Assert.That(SeenPokemon.Count(Seen(1, 2, 493), national: true, _ => 0), Is.EqualTo(3));

    [Test]
    public void TheBitsPastTheLastSpeciesAreNone() =>
        Assert.That(SeenPokemon.Count(Seen(493, 494, 500, 512), national: true, _ => 1), Is.EqualTo(1));

    [Test]
    public void ANumberThatCantBeReadLeavesNoCount() =>
        Assert.That(SeenPokemon.Count(Seen(1), national: false, _ => null), Is.Null);

    private static byte[] Seen(params int[] species)
    {
        var bits = new byte[SeenPokemon.Length];
        foreach (var one in species)
        {
            bits[(one - 1) / 8] |= (byte)(1 << ((one - 1) % 8));
        }

        return bits;
    }
}
