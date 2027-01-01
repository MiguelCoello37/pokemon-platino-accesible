using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The things to interact with that are map objects, such as a book or an air vent: those in use and shown, on this
/// map, with something behind A and the looks of one (plan core/st-82, section 2). Reading them also makes the numbers
/// remember them.
/// </summary>
internal static class ExaminedObjects
{
    // An object with no script does nothing with A; the copies of a neighbour map's objects carry the other value
    // (docs/implementation/furnishings.md).
    private const int NoScript = 0;
    private const int NeighboursScript = 0xFFFF;

    /// <summary>Null when the map objects can't be read.</summary>
    public static IReadOnlyList<ExaminedThing>? Read(OverworldView view, VisitNumbers numbers)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var shown = objects
            .Where(each => each.InUse && !each.Hidden && each.Map == view.Map && each.Script != NoScript && each.Script != NeighboursScript)
            .Select(each => (Record: each, Name: ObjectLooks.ExaminedName(each.Looks)))
            .Where(each => each.Name is not null)
            .OrderBy(each => each.Record.Tile.X)
            .ThenBy(each => each.Record.Tile.Z)
            .ToList();

        // The leaves of a door that touch are one door; every other object is a thing of its own.
        var things = new List<(MessageId Name, List<MapObjectRecord> Records)>();
        foreach (var (record, name) in shown)
        {
            var door = ObjectLooks.IsInnerDoor(record.Looks)
                ? things.Find(thing => thing.Name == name && thing.Records.Any(other => other.Tile.StepsFrom(record.Tile) == 1))
                : default;
            if (door.Records is not null)
            {
                door.Records.Add(record);
            }
            else
            {
                things.Add((name!.Value, new List<MapObjectRecord> { record }));
            }
        }

        numbers.Remember(things.Select(each => Numbered(each.Name, each.Records[0])));
        return things
            .Select(each => new ExaminedThing(
                new PointKey(PointKind.ExaminedObject, each.Records[0].LocalId),
                each.Name,
                numbers.Of(Numbered(each.Name, each.Records[0])),
                each.Records.ToDictionary(record => record.Tile, _ => (IReadOnlyCollection<Heading>)Headings.All)))
            .ToList();
    }

    private static VisitThing Numbered(MessageId name, MapObjectRecord each) => new(name, each.LocalId, each.Initial);
}
