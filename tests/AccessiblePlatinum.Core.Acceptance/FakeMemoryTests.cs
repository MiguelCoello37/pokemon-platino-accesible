using System;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The fake's one source of addresses: nobody else holds what it hands out.</summary>
public sealed class FakeMemoryTests
{
    [Test]
    public void TwoAllocationsNeverOverlap()
    {
        var memory = new FakeMemory();

        var first = memory.Allocate(0x180);
        var second = memory.Allocate(0x10);

        Assert.That(second, Is.GreaterThanOrEqualTo(first + 0x180));
    }

    [Test]
    public void AnAllocatedBlockReadsAsTheFiller()
    {
        var memory = new FakeMemory();
        var block = memory.Allocate(0x20);
        var bytes = new byte[0x20];

        Assert.That(memory.TryReadBytes(block, bytes), Is.True);
        Assert.That(bytes, Is.All.EqualTo(FakeMemory.Filler));
    }

    [Test]
    public void FillOverwritesWhatWasWritten()
    {
        var memory = new FakeMemory();
        var block = memory.Allocate(0x10);
        memory.WriteUInt32(block, 0x12345678);

        memory.Fill(block, 0x10);

        Assert.That(memory.TryReadByte(block, out var value), Is.True);
        Assert.That(value, Is.EqualTo(FakeMemory.Filler));
    }

    [Test]
    public void RunningOutOfTheRegionThrows()
    {
        var memory = new FakeMemory();

        Action allocate = () => memory.Allocate(0x00200000);

        Assert.Throws<InvalidOperationException>(allocate);
    }
}
