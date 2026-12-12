namespace AccessiblePlatinum.Core;

/// <summary>
/// The HP bar of a battle's box as the game draws it, 48 pixels long, by the rule of every
/// gauge (plan core/st-24, section 1).
/// </summary>
public static class HpBar
{
    public const int Pixels = 48;

    // The box's state while the bar moves.
    private const int MovingState = 1;

    /// <summary>
    /// The bar's filled pixels, from 0 to 48. `damage` is the hit the bar is drawing,
    /// negative when healing; `hpDrawn`, the HP it is passing through.
    /// </summary>
    /// <remarks>The game sets the state to moving also in the last frame of sliding in, with no hit to draw.</remarks>
    public static int FilledPixels(int state, int hp, int maximum, int damage, int hpDrawn) =>
        Gauge.Filled(Pixels, hp, maximum, state == MovingState && damage != 0, damage, hpDrawn);
}
