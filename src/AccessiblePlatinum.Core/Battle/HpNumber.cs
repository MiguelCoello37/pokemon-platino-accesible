using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The HP a battle's box draws in numbers on the player's side (pret/pokeplatinum, commit
/// 79f40c4: src/battle/healthbox.c, `Healthbox_DrawHPBar` and `UpdateGauge`): while the bar
/// moves, the HP it is passing through, kept in 256ths when the maximum is under the bar's
/// length; at rest, the box's HP (plan core/st-23, section 1).
/// </summary>
public static class HpNumber
{
    // Below the bar's length a whole HP spans more than a pixel, so the game counts the HP passed through in 256ths to fill it pixel by pixel.
    private const int Fraction = 256;

    /// <summary>
    /// The number drawn, from 0 to the maximum. `damage` is the hit the bar is drawing, negative when healing;
    /// `hpDrawn`, the HP it is passing through.
    /// </summary>
    public static int Shown(int hp, int maximum, int damage, int hpDrawn)
    {
        if (maximum <= 0)
        {
            return 0;
        }

        // Not by the box's state: a Potion moves the bar with the state at 0, and the experience bar sets it with a
        // stale hit. The game clears the HP drawn when the bar stops, and the Bag's path marks it with int.MinValue
        // before its first frame (plan core/st-23, D2).
        var moving = damage != 0 && hpDrawn != 0 && hpDrawn != int.MinValue;
        long number;
        if (!moving)
        {
            number = hp;
        }
        else if (maximum >= HpBar.Pixels)
        {
            number = hpDrawn;
        }
        else
        {
            // The game rounds towards the HP the bar comes from: up while going down, down while going up.
            number = hpDrawn / Fraction;
            if (hpDrawn % Fraction != 0 && damage > 0)
            {
                number++;
            }
        }

        return (int)Math.Max(0, Math.Min(maximum, number));
    }
}
