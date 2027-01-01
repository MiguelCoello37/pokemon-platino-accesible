using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The experience bar's steps, at rest and while it moves (plan core/st-51, section 1).</summary>
public sealed class ExperienceBarTests
{
    [TestCase(0, 44, 0, 0, ExpectedResult = 0)]
    [TestCase(44, 44, -44, 0, ExpectedResult = 96)]
    [TestCase(25, 57, -44, 0, ExpectedResult = 42)]
    [TestCase(1, 5000, 0, 0, ExpectedResult = 1)]
    [TestCase(48, 96, -7, int.MinValue, ExpectedResult = 48)]
    [TestCase(100, 200, -50, 120, ExpectedResult = 57)]
    [TestCase(0, 44, -44, 22 * 256, ExpectedResult = 48)]
    [TestCase(0, 200, -50, 1, ExpectedResult = 1)]
    [TestCase(10, 0, 0, 0, ExpectedResult = 0)]
    public int TheStepsAreTheOnesTheGameDraws(int curExp, int maxExp, int reward, int expTemp) =>
        ExperienceBar.FilledSteps(curExp, maxExp, reward, expTemp);
}
