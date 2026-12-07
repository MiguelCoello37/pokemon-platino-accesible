using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

public sealed class GamePageTests
{
    private const ushort A = 0x0145;
    private const ushort B = 0x0146;
    private const ushort C = 0x0147;
    private const ushort WaitClear = 0x25BC;
    private const ushort WaitScroll = 0x25BD;

    [Test]
    public void AWaitStopEndsAPage()
    {
        var text = new[] { A, B, WaitClear, C };

        Assert.That(GamePage.Holding(text, 1), Is.EqualTo(new PageSpan(0, 2)));
        Assert.That(GamePage.Holding(text, 3), Is.EqualTo(new PageSpan(3, 4)));
    }

    [Test]
    public void AScrollStopEndsAPage()
    {
        var text = new[] { A, WaitScroll, B };

        Assert.That(GamePage.Holding(text, 0), Is.EqualTo(new PageSpan(0, 1)));
        Assert.That(GamePage.Holding(text, 2), Is.EqualTo(new PageSpan(2, 3)));
    }

    [TestCase((ushort)0xFE01)]
    [TestCase((ushort)0xFE00)]
    public void AMoveFormatCodeEndsAPageToo(ushort parameter)
    {
        var text = new ushort[] { A, 0xFFFE, 0xFE06, 1, parameter, B };

        Assert.That(GamePage.Holding(text, 0), Is.EqualTo(new PageSpan(0, 1)));
        Assert.That(GamePage.Holding(text, 5), Is.EqualTo(new PageSpan(5, 6)));
    }

    [Test]
    public void ATimedPauseIsNotAStop()
    {
        var text = new ushort[] { A, 0xFFFE, 0x0201, 1, 30, B, WaitClear };

        Assert.That(GamePage.Holding(text, 1), Is.EqualTo(new PageSpan(0, 6)));
        Assert.That(GamePage.Holding(text, 6), Is.EqualTo(new PageSpan(0, 6)));
    }

    [Test]
    public void AFormatCodeWhoseParametersLookLikeAStopIsStepOverWhole()
    {
        var text = new ushort[] { A, 0xFFFE, 0x0201, 2, WaitClear, WaitScroll, B };

        Assert.That(GamePage.Holding(text, 0), Is.EqualTo(new PageSpan(0, 7)));
    }

    [Test]
    public void ThePageAfterTheLastStopIsEmpty()
    {
        var text = new[] { A, WaitClear };

        Assert.That(GamePage.Holding(text, 2), Is.EqualTo(new PageSpan(2, 2)));
    }

    [Test]
    public void ThePointerAtAStopHoldsThePageThatEndsThere()
    {
        var text = new[] { A, B, WaitClear };

        Assert.That(GamePage.Holding(text, 2), Is.EqualTo(new PageSpan(0, 2)));
    }
}

