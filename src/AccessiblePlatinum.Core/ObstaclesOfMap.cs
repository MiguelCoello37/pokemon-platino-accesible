using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The trees to cut and the rocks to break or push of the view's map, from the map objects: those in use and shown, on
/// this map, whose looks is an obstacle's (plan core/st-37). Reading them also makes the numbers remember them.
/// </summary>
internal static class ObstaclesOfMap
{
    /// <summary>Null when the map objects can't be read.</summary>
    public static IReadOnlyList<Obstacle>? Read(OverworldView view, VisitNumbers numbers)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var shown = objects
            .Where(each => each.InUse && !each.Hidden && each.Map == view.Map && Looks.ObstacleName(each.Looks) is not null)
            .ToList();
        numbers.Remember(shown);
        return shown
            .Select(each => new Obstacle(each.LocalId, Looks.ObstacleName(each.Looks)!.Value, numbers.Of(each.Looks, each.LocalId), each.Tile))
            .ToList();
    }
}
