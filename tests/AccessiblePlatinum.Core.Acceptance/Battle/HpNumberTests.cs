using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: the HP the game draws in numbers in the player's box (plan core/st-23, section 1).</summary>
public sealed class HpNumberTests
{
    [Test]
    public void AtRestTheNumberIsTheHp() =>
        Assert.That(HpNumber.Shown(hp: 17, maximum: 23, damage: 0, hpDrawn: 0), Is.EqualTo(17));

    // 4353 256ths are 17 and a bit: going down, the game shows 18.
    [Test]
    public void AHitUnderTheBarsLengthIsRoundedUp() =>
        Assert.That(HpNumber.Shown(hp: 20, maximum: 20, damage: 5, hpDrawn: 4353), Is.EqualTo(18));

    [Test]
    public void HealingUnderTheBarsLengthIsRoundedDown() =>
        Assert.That(HpNumber.Shown(hp: 10, maximum: 20, damage: -5, hpDrawn: 3000), Is.EqualTo(11));

    [Test]
    public void FromTheBarsLengthTheHpDrawnAreWhole() =>
        Assert.That(HpNumber.Shown(hp: 80, maximum: 100, damage: 30, hpDrawn: 65), Is.EqualTo(65));

    // When the bar stops, and for one frame before a Potion's first draw.
    [TestCase(0)]
    [TestCase(int.MinValue)]
    public void WithNoHpDrawnTheNumberIsTheHp(int hpDrawn) =>
        Assert.That(HpNumber.Shown(hp: 9, maximum: 23, damage: 8, hpDrawn: hpDrawn), Is.EqualTo(9));

    // The experience bar sets the box's state while a past hit stays in `damage`.
    [Test]
    public void AStaleHitIsntAMovingBar() =>
        Assert.That(HpNumber.Shown(hp: 23, maximum: 23, damage: 3, hpDrawn: 0), Is.EqualTo(23));

    [Test]
    public void TheNumberIsNeverOverTheMaximum() =>
        Assert.That(HpNumber.Shown(hp: 30, maximum: 23, damage: 0, hpDrawn: 0), Is.EqualTo(23));

    [TestCase(0)]
    [TestCase(-5)]
    public void WithNoMaximumTheNumberIs0(int maximum) =>
        Assert.That(HpNumber.Shown(hp: 10, maximum: maximum, damage: 0, hpDrawn: 0), Is.EqualTo(0));
}
