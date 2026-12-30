using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Every point of interest of the view's map, in every category: the one module that knows which kinds there
/// are, so a new kind adds a line here, and one that only a map has is that map's to say. Null when a part of the map's
/// memory can't be read: a part missing would make the list wrong without saying so (plan core/st-35, D6).
/// </summary>
internal sealed class PointsOfMap
{
    private readonly PersonSentence _people;
    private readonly VisitNumbers _numbers;
    private readonly ExaminedOfMap _examined;
    private readonly MapsWithRules _maps;

    public PointsOfMap(PersonSentence people, VisitNumbers numbers, ExaminedOfMap examined, MapsWithRules maps)
    {
        _people = people;
        _numbers = numbers;
        _examined = examined;
        _maps = maps;
    }

    public IReadOnlyList<IPointOfInterest>? Read(OverworldView view)
    {
        if (PlacesOfMap.Read(view, _maps) is not { } places
            || PeopleOfMap.Read(view, _people) is not { } persons
            || MapItemsOfMap.Read(view, _numbers) is not { } items
            || ObstaclesOfMap.Read(view, _numbers) is not { } obstacles
            || OwnOf(view) is not { } own
            || _examined.Read(view) is not { } examined
            || ExaminedObjects.Read(view, _numbers) is not { } examinedObjects)
        {
            return null;
        }

        return places.Cast<IPointOfInterest>().Concat(persons).Concat(items).Concat(obstacles).Concat(own).Concat(examined).Concat(examinedObjects).ToList();
    }

    /// <summary>Shows the numbers every numbered thing of the map as it is now, between presses.</summary>
    public void Remember(OverworldView view)
    {
        MapItemsOfMap.Read(view, _numbers);
        ObstaclesOfMap.Read(view, _numbers);
        ExaminedObjects.Read(view, _numbers);
        OwnOf(view);
    }

    /// <summary>Another map: what was kept of the last one, its numbers among it, is of no use.</summary>
    public void Forget()
    {
        _numbers.Reset();
        _examined.Forget();
    }

    private IReadOnlyList<IPointOfInterest>? OwnOf(OverworldView view) =>
        _maps.Of<IMapWithPoints>(view.Map) is { } map ? map.PointsOf(view) : Array.Empty<IPointOfInterest>();
}
