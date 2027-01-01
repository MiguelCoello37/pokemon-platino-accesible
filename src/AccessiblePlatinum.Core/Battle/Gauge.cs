using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's one rule for the gauges of a battle's box, HP and experience (pret/pokeplatinum,
/// commit 79f40c4: src/battle/healthbox.c, `UpdateGauge` and `FillCells`): while a gauge
/// moves it draws the value it is passing through, kept in 256ths when the maximum is under
/// the gauge's length; at rest, the box's value.
/// </summary>
internal static class Gauge
{
    // A value passed through, below the gauge's length, is in 256ths.
    private const int FractionBits = 8;

    /// <summary>
    /// The filled part of a gauge of that length: rounded down, but never empty while the
    /// value it is going to isn't 0. `change` is what the value is losing while it moves,
    /// negative when it gains; `drawn`, the value it is passing through.
    /// </summary>
    public static int Filled(int length, int value, int maximum, bool moving, int change, int drawn)
    {
        if (maximum <= 0)
        {
            return 0;
        }

        var goingTo = moving ? Math.Max(0, Math.Min(maximum, (long)value - change)) : value;
        long filled;
        if (!moving)
        {
            filled = (long)value * length / maximum;
        }
        else if (maximum < length)
        {
            filled = ((long)drawn * length / maximum) >> FractionBits;
        }
        else
        {
            filled = (long)drawn * length / maximum;
        }

        if (filled == 0 && goingTo > 0)
        {
            filled = 1;
        }

        return (int)Math.Max(0, Math.Min(length, filled));
    }

    /// <summary>The filled part as a percentage of the length, rounded to the nearest whole number, half up.</summary>
    public static int Percent(int filled, int length) => ((filled * 100) + (length / 2)) / length;
}
