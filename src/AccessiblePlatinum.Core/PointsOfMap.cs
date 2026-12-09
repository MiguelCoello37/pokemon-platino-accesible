using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Every point of interest of the view's map, in every category: the one module that knows which
/// kinds there are, so a new kind adds a line here. Null when a part of the map's memory can't be read.
/// </summary>
internal static class PointsOfMap
{
    public static IReadOnlyList<IPointOfInterest>? Read(OverworldView view)
    {
        if (PlacesOfMap.Read(view) is not { } places)
        {
            return null;
        }

        return places.Cast<IPointOfInterest>().ToList();
    }
}
