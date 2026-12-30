using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The places of a map, from its doors: the doors that can never be walked through are
/// left out, the doors of one place joined (ST-19, criterion 9), and the repeated names
/// numbered (criterion 8).
/// </summary>
internal static class DoorPlaces
{
    public static IReadOnlyList<Place> Of(uint map, IReadOnlyList<Door> doors, IMapWithDoorNames? named)
    {
        var open = Enumerable.Range(0, doors.Count).Where(i => !ClosedDoors.Contains(map, doors[i].Tile.X, doors[i].Tile.Z)).ToList();
        var group = open.ToDictionary(i => i, i => i);

        int Root(int door) => group[door] == door ? door : group[door] = Root(group[door]);

        foreach (var first in open)
        {
            foreach (var second in open.Where(second => second > first && AreOnePlace(map, doors[first], doors[second])))
            {
                var (a, b) = (Root(first), Root(second));
                group[Math.Max(a, b)] = Math.Min(a, b);
            }
        }

        var joined = open.GroupBy(Root).Select(g => g.OrderBy(i => i).ToList()).OrderBy(g => g[0]).ToList();
        var names = joined.Select(g => named?.DoorAt(map, doors[g[0]].Tile) ?? DoorNames.Of(map, doors[g[0]].Destination)).ToList();
        var places = new List<Place>();
        for (var i = 0; i < joined.Count; i++)
        {
            var name = names[i];
            var number = names.Count(n => n == name) > 1 ? names.Take(i + 1).Count(n => n == name) : (int?)null;
            var tiles = joined[i].Select(door => doors[door].Tile).ToList();
            places.Add(new Place(name, number, tiles, new PointKey(PointKind.Door, joined[i][0]), MessageId.PlaceNumbered));
        }

        return places;
    }

    // Plan core/st-19, D7: in every building with exits apart to the same map, the same z inside is the same wall outside.
    private static bool AreOnePlace(uint map, Door first, Door second)
    {
        if (first.Tile == second.Tile)
        {
            return true;
        }

        if (first.Destination != second.Destination)
        {
            return false;
        }

        var here = MapKinds.Of(map);
        var there = MapKinds.Of(first.Destination);
        var sideBySide = first.Tile.StepsFrom(second.Tile) == 1;
        var intoOneBuilding = here.IsOutside && there.IsIndoors;
        var outOnOneSide = here.IsIndoors && there.IsOutside && first.Tile.Z == second.Tile.Z;
        return sideBySide || intoOneBuilding || outOnOneSide;
    }
}
