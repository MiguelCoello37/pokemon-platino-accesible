using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

public sealed class RomVersionsTests
{
    [Test]
    public void SpanishPlatinumRevisionZeroIsSupportedAndHasAnAddressTable()
    {
        var version = RomVersions.Find("CPUS", 0);

        Assert.That(version, Is.Not.Null);
        Assert.That(version!.Addresses, Is.Not.Null);
    }

    [TestCase("CPUS", (byte)1)]
    [TestCase("CPUE", (byte)0)]
    [TestCase("", (byte)0)]
    public void AnythingElseIsNotSupported(string gameCode, byte revision) =>
        Assert.That(RomVersions.Find(gameCode, revision), Is.Null);
}
