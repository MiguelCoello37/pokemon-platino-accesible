using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: the pixels the game fills of a box's HP bar (plan core/st-24, section 1).</summary>
public sealed class HpBarTests
{
    private const int AtRest = 2;
    private const int Moving = 1;

    [TestCase(24, 48, 24)]
    [TestCase(199, 200, 47)]
    [TestCase(17, 23, 35)]
    [TestCase(0, 23, 0)]
    public void AtRestTheBarIsTheHp(int hp, int maximum, int pixels) =>
        Assert.That(HpBar.FilledPixels(AtRest, hp, maximum, damage: 5, hpDrawn: 3), Is.EqualTo(pixels));

    // The trace's numbers: a maximum of 17, and 3542 256ths of HP drawn.
    [Test]
    public void UnderTheBarsLengthTheHpDrawnAre256ths() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: 17, maximum: 17, damage: 4, hpDrawn: 3542), Is.EqualTo(39));

    [Test]
    public void FromTheBarsLengthTheHpDrawnAreWhole() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: 80, maximum: 100, damage: 30, hpDrawn: 50), Is.EqualTo(24));

    [Test]
    public void TheBarIsNeverEmptyWhileItsHpArent() =>
        Assert.That(HpBar.FilledPixels(AtRest, hp: 2, maximum: 200, damage: 0, hpDrawn: 0), Is.EqualTo(1));

    [Test]
    public void TheLastHitsFrameIsEmpty() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: 4, maximum: 100, damage: 4, hpDrawn: 0), Is.EqualTo(0));

    [Test]
    public void HealingIsDrawnAsItGoesUp() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: 10, maximum: 60, damage: -10, hpDrawn: 15), Is.EqualTo(12));

    // The last frame of sliding in: the state says moving, with no hit to draw.
    [Test]
    public void WithNoHitTheBarIsTheHp() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: 30, maximum: 60, damage: 0, hpDrawn: 0), Is.EqualTo(24));

    [TestCase(0)]
    [TestCase(-5)]
    public void WithNoMaximumTheBarIsEmpty(int maximum) =>
        Assert.That(HpBar.FilledPixels(AtRest, hp: 10, maximum: maximum, damage: 0, hpDrawn: 0), Is.EqualTo(0));

    [Test]
    public void TheBarIsNeverLongerThanItsLength() =>
        Assert.That(HpBar.FilledPixels(Moving, hp: int.MaxValue, maximum: 100, damage: 1, hpDrawn: int.MaxValue), Is.EqualTo(48));
}
