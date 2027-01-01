using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The Poké Balls on the ground of the view's map, from the map objects: those in use and shown, on this map, whose
/// looks is the Poké Ball (plan core/st-36). A hidden item is a background event, not a map object, so it isn't here.
/// Reading them also makes the numbers remember them, so a number outlives the Poké Balls picked up around it.
/// </summary>
internal static class MapItemsOfMap
{
    /// <summary>Null when the map objects can't be read.</summary>
    public static IReadOnlyList<NumberedThing>? Read(OverworldView view, VisitNumbers numbers)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var shown = objects
            .Where(each => each.InUse && !each.Hidden && each.Map == view.Map && ObjectLooks.IsPokeBall(each.Looks))
            .ToList();
        numbers.Remember(shown.Select(Thing));
        return shown.Select(each => new NumberedThing(new PointKey(PointKind.MapItem, each.LocalId), MessageId.PokeBall, numbers.Of(Thing(each)), each.Tile)).ToList();
    }

    private static VisitThing Thing(MapObjectRecord each) => new(MessageId.PokeBall, each.LocalId, each.Initial);
}
