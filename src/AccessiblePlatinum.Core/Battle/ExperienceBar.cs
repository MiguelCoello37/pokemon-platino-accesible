namespace AccessiblePlatinum.Core;

/// <summary>
/// The experience bar of the player's box as the game draws it, 12 cells of 8 pixels, by the
/// rule of every gauge (plan core/st-51, section 1).
/// </summary>
public static class ExperienceBar
{
    public const int Steps = 96;

    /// <summary>
    /// The bar's filled steps, from 0 to 96. `reward` is the gain the bar is drawing, negative
    /// and left there after it; `expTemp`, the experience it is passing through, 0 once it has
    /// stopped and `int.MinValue` before its first draw.
    /// </summary>
    public static int FilledSteps(int curExp, int maxExp, int reward, int expTemp) =>
        Gauge.Filled(Steps, curExp, maxExp, reward != 0 && expTemp != 0 && expTemp != int.MinValue, reward, expTemp);
}
