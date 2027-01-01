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
    public static IReadOnlyList<NumberedThing>? Read(OverworldView view, VisitNumbers numbers)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var shown = new List<(MapObjectRecord Record, MessageId Name)>();
        foreach (var each in objects)
        {
            if (each.InUse && !each.Hidden && each.Map == view.Map && ObjectLooks.ObstacleName(each.Looks) is { } name)
            {
                shown.Add((each, name));
            }
        }

        numbers.Remember(shown.Select(each => Thing(each.Record, each.Name)));
        return shown
            .Select(each => new NumberedThing(new PointKey(PointKind.Obstacle, each.Record.LocalId), each.Name, numbers.Of(Thing(each.Record, each.Name)), each.Record.Tile))
            .ToList();
    }

    private static VisitThing Thing(MapObjectRecord each, MessageId name) => new(name, each.LocalId, each.Initial);
}
