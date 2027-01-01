using System;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: a text found in the cartridge, and every way it can't be.</summary>
public sealed class RomTextTests
{
    private const int File = 3;

    private static FakeRom Rom()
    {
        var rom = new FakeRom();
        rom.SetFile(1, new byte[] { 1, 2, 3 });
        rom.SetFile(File, FakeRom.Archive(new[]
        {
            FakeRom.Bank(new[] { "Otro" }),
            FakeRom.Bank(new[] { "Uno", "Pisotón", "Último" }),
        }));
        return rom;
    }

    [Test]
    public void TextsAddedByTwoWritersAreBothRead()
    {
        var rom = new FakeRom();
        rom.AddText(File, bank: 2, entry: 0, "Primero");
        rom.AddText(File, bank: 5, entry: 1, "Segundo");

        var first = RomText.Read(rom, File, bank: 2, entry: 0);
        var second = RomText.Read(rom, File, bank: 5, entry: 1);

        Assert.That(GameText.Speech(first!, 0, first!.Length), Is.EqualTo("Primero"));
        Assert.That(GameText.Speech(second!, 0, second!.Length), Is.EqualTo("Segundo"));
    }

    [Test]
    public void ATextAddedToAFileSetWholeThrows()
    {
        var rom = Rom();
        Action add = () => rom.AddText(File, bank: 0, entry: 0, "Otro");

        Assert.Throws<InvalidOperationException>(add);
    }

    [Test]
    public void AFileSetWholeAfterTextsWereAddedThrows()
    {
        var rom = new FakeRom();
        rom.AddText(File, bank: 0, entry: 0, "Uno");
        Action set = () => rom.SetFile(File, new byte[] { 1 });

        Assert.Throws<InvalidOperationException>(set);
    }

    [Test]
    public void ATextWithAccentsReadsAsWritten()
    {
        var characters = RomText.Read(Rom(), File, bank: 1, entry: 1);

        Assert.That(characters, Is.Not.Null);
        Assert.That(GameText.Speech(characters!, 0, characters!.Length), Is.EqualTo("Pisotón"));
    }

    [Test]
    public void TheLastEntryReadsToo()
    {
        var characters = RomText.Read(Rom(), File, bank: 1, entry: 2);

        Assert.That(GameText.Speech(characters!, 0, characters!.Length), Is.EqualTo("Último"));
    }

    [TestCase(File, 1, 3, TestName = "AnEntryOutOfRange")]
    [TestCase(File, 2, 0, TestName = "ABankOutOfRange")]
    [TestCase(4, 0, 0, TestName = "AFileOutOfRange")]
    [TestCase(1, 0, 0, TestName = "AFileThatIsntAnArchive")]
    [TestCase(File, 1, -1, TestName = "ANegativeEntry")]
    public void NoTextIsNull(int file, int bank, int entry) =>
        Assert.That(RomText.Read(Rom(), file, bank, entry), Is.Null);

    [Test]
    public void AnEntryThatGoesPastItsBankIsNull()
    {
        // The next bank follows, so without the check its bytes would be read as the rest of the text.
        var bank = FakeRom.Bank(new[] { "Uno", "Pisotón" });
        var rom = new FakeRom();
        rom.SetFile(File, FakeRom.Archive(new[] { bank[..^4], FakeRom.Bank(new[] { "Otro texto largo" }) }));

        Assert.That(RomText.Read(rom, File, bank: 0, entry: 1), Is.Null);
        Assert.That(RomText.Read(rom, File, bank: 0, entry: 0), Is.Not.Null);
    }

    [Test]
    public void ACartridgeCutShortIsNull()
    {
        var rom = Rom();
        rom.CutAt = 0x220;

        Assert.That(RomText.Read(rom, File, bank: 1, entry: 1), Is.Null);
    }

    [Test]
    public void ACartridgeThatCantBeReadIsNull()
    {
        var rom = Rom();
        rom.Readable = false;

        Assert.That(RomText.Read(rom, File, bank: 1, entry: 1), Is.Null);
    }
}
