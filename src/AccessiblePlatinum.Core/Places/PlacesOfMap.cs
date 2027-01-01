using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Every place of the view's map, in every category: the one module that knows which kinds of
/// place there are, so a new kind adds a line here (ST-30). Null when the map's memory can't
/// be read: its doors, or the land of a hidden path.
/// </summary>
internal static class PlacesOfMap
{
    public static IReadOnlyList<Place>? Read(OverworldView view, MapsWithRules maps)
    {
        if (view.ReadDoors() is not { } doors || HiddenPaths.StillHiddenFrom(view) is not { } hidden)
        {
            return null;
        }

        return DoorPlaces.Of(view.Map, doors, maps.Of<IMapWithDoorNames>(view.Map))
            .Concat(MapConnections.Of(view.Map, hidden))
            .ToList();
    }
}
