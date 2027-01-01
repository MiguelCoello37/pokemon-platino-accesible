using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with edge cases the scenarios don't need to repeat: what the header reader makes of odd bytes.</summary>
public sealed class RomHeaderTests
{
    [Test]
    public void AByteThatIsntPrintableBecomesAQuestionMark()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CP\u0001\u007F", 0);

        Assert.That(RomHeader.Read(memory)?.GameCode, Is.EqualTo("CP??"));
    }

    [Test]
    public void TheRevisionIsTheByteInTheHeader()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 7);

        Assert.That(RomHeader.Read(memory)?.Revision, Is.EqualTo(7));
    }

    [Test]
    public void WithoutTheRevisionThereIsNoHeader()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        memory.Forget(RomHeader.Address + 0x1E);

        Assert.That(RomHeader.Read(memory), Is.Null);
    }

    [Test]
    public void AGameCodeOfZeroBytesIsNoHeader()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader(string.Empty, 0);

        Assert.That(RomHeader.Read(memory), Is.Null);
    }
}
