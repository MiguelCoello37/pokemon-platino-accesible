using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// When the walk lets go of the D-pad so that the bike, which rolls on, stops where the way asks (plan core/st-65,
/// section 2; the rule traced, docs/implementation/riding-the-bike.md).
/// </summary>
internal static class BikeBrake
{
    // With this many steps left, any speed can still be stopped from.
    private const int EnoughRoom = 3;

    public static bool LetsGo(IReadOnlyList<Stretch> way, WalkEnd end, BikeMotion bike) =>
        bike.Rolls && bike.Speed > 0 && StepsToStop(way, end) < Math.Min(EnoughRoom, bike.Speed + 1);

    // The steps to where the first stretch has to be stopped in; null when it hasn't: a corner is turned at any speed.
    private static int? StepsToStop(IReadOnlyList<Stretch> way, WalkEnd end)
    {
        // The water stops the bike by itself, and past it the player is off the bike. A lift or an obstacle stops it dead at
        // any speed, and past an obstacle the way is worked out again.
        if (way.Count == 0 || way.Any(stretch => stretch.Kind == MoveKind.Surf || ObstacleMove.Of(stretch.Kind) is not null || stretch.Ride is not null))
        {
            return null;
        }

        var last = way.Count - 1;
        int? steps = end switch
        {
            WalkEnd.On => way[last].Steps,
            WalkEnd.FacingFromRest => way[last].Steps - 1,
            // A person or a door stops the bike dead.
            _ => null,
        };
        for (var before = last - 1; before >= 0; before--)
        {
            // Too short to brake in, it has to be entered from rest.
            steps = steps < EnoughRoom ? way[before].Steps : null;
        }

        return steps;
    }
}
