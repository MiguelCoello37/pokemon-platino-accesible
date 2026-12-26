using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Every point of interest of the view's map, in every category: the one module that knows which kinds there
/// are, so a new kind adds a line here. Null when a part of the map's memory can't be read: a part missing would
/// make the list wrong without saying so (plan core/st-35, D6).
/// </summary>
internal static class PointsOfMap
{
    public static IReadOnlyList<IPointOfInterest>? Read(OverworldView view, PersonSentence people, VisitNumbers numbers, ExaminedOfMap examinedOfMap)
    {
        if (PlacesOfMap.Read(view) is not { } places
            || PeopleOfMap.Read(view, people) is not { } persons
            || MapItemsOfMap.Read(view, numbers) is not { } items
            || ObstaclesOfMap.Read(view, numbers) is not { } obstacles
            || VeilstoneGym.ObstaclesOf(view, numbers) is not { } gym
            || examinedOfMap.Read(view) is not { } examined
            || ExaminedObjects.Read(view, numbers) is not { } examinedObjects
            || HearthomeGym.BlueTileOf(view) is not { } blueTile)
        {
            return null;
        }

        return places.Cast<IPointOfInterest>().Concat(persons).Concat(items).Concat(obstacles).Concat(gym).Concat(examined).Concat(examinedObjects).Concat(blueTile).Concat(PastoriaGym.ButtonsOf(view)).ToList();
    }

    /// <summary>Shows the numbers every numbered thing of the map as it is now, between presses.</summary>
    public static void Remember(OverworldView view, VisitNumbers numbers)
    {
        MapItemsOfMap.Read(view, numbers);
        ObstaclesOfMap.Read(view, numbers);
        ExaminedObjects.Read(view, numbers);
        VeilstoneGym.ObstaclesOf(view, numbers);
    }
}
