using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The HP bar of a battle's box as the game draws it, 48 pixels long (pret/pokeplatinum,
/// commit 79f40c4: src/battle/healthbox.c, `UpdateGauge` and `FillCells`): while the bar
/// moves it draws the HP it is passing through, kept in 256ths when the maximum is under
/// the bar's length; at rest, the box's HP (plan core/st-24, section 1).
/// </summary>
public static class HpBar
{
    public const int Pixels = 48;

    // The box's state while the bar moves.
    private const int MovingState = 1;

    // The HP passed through, below the bar's length, are 256ths.
    private const int FractionBits = 8;

    /// <summary>
    /// The bar's filled pixels, from 0 to 48: rounded down, but never empty while the
    /// HP it is going to aren't 0. `damage` is the hit the bar is drawing, negative when
    /// healing; `hpDrawn`, the HP it is passing through.
    /// </summary>
    public static int FilledPixels(int state, int hp, int maximum, int damage, int hpDrawn)
    {
        if (maximum <= 0)
        {
            return 0;
        }

        // The game sets the state to moving also in the last frame of sliding in, with no hit to draw.
        var moving = state == MovingState && damage != 0;
        var goingTo = moving ? Math.Max(0, Math.Min(maximum, (long)hp - damage)) : hp;
        long pixels;
        if (!moving)
        {
            pixels = (long)hp * Pixels / maximum;
        }
        else if (maximum < Pixels)
        {
            pixels = ((long)hpDrawn * Pixels / maximum) >> FractionBits;
        }
        else
        {
            pixels = (long)hpDrawn * Pixels / maximum;
        }

        if (pixels == 0 && goingTo > 0)
        {
            pixels = 1;
        }

        return (int)Math.Max(0, Math.Min(Pixels, pixels));
    }
}
