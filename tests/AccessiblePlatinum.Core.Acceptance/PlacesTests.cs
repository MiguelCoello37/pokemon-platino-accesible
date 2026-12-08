using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: the tables of the maps and of the places' names, over every door of the game.</summary>
public sealed class PlacesTests
{
    private static IEnumerable<(string Map, GameMap Data, GameDoor Door)> EveryDoor() =>
        GameDoors.Maps.SelectMany(map => map.Value.Doors.Select(door => (map.Key, map.Value, door)));

    [Test]
    public void EveryMapADoorLeadsToHasAKind()
    {
        var unknown = EveryDoor()
            .Where(d => d.Door.Destination != GameDoors.Dynamic && MapKinds.Of((uint)d.Door.Destination).Kind == MapKind.None)
            .Select(d => $"{d.Map} ({d.Door.X}, {d.Door.Z})")
            .ToList();

        Assert.That(unknown, Is.Empty);
    }

    [Test]
    public void EveryMapWithDoorsHasAKind()
    {
        var unknown = GameDoors.Maps.Where(map => MapKinds.Of((uint)map.Value.Number).Kind == MapKind.None).Select(map => map.Key).ToList();

        Assert.That(unknown, Is.Empty);
    }

    [Test]
    public void EachDoorThatJoinsTwoFloorsGoesUpOneWayAndDownTheOther()
    {
        var wrong = new List<string>();
        foreach (var (map, data, door) in EveryDoor().Where(d => d.Door.Destination != GameDoors.Dynamic))
        {
            var there = DoorNames.Of((uint)data.Number, (uint)door.Destination);
            var back = DoorNames.Of((uint)door.Destination, (uint)data.Number);
            if ((there == PlaceNameId.StairsUp && back != PlaceNameId.StairsDown)
                || (there == PlaceNameId.StairsDown && back != PlaceNameId.StairsUp))
            {
                wrong.Add($"{map} ({door.X}, {door.Z}): {there}, and back {back}");
            }
        }

        Assert.That(wrong, Is.Empty);
    }

    // The 41 doors of the game that never work, each on its map's own tile: a table shifted by one map would miss them.
    [Test]
    public void EachDoorThatNeverWorksIsADoorOfItsMap()
    {
        var closed = EveryDoor().Count(d => ClosedDoors.Contains((uint)d.Data.Number, d.Door.X, d.Door.Z));

        Assert.That(closed, Is.EqualTo(41));
    }

    [TestCaseSource(nameof(EveryNameInEveryLanguage))]
    public void EveryNameHasItsText(PlaceNameId name, string language)
    {
        var text = PlaceNames.Text(name, language, "Barry");

        Assert.That(text, Is.Not.Empty);
        Assert.That(text, Does.Not.Contain("{"));
    }

    private static IEnumerable<TestCaseData> EveryNameInEveryLanguage()
    {
        foreach (PlaceNameId name in Enum.GetValues(typeof(PlaceNameId)))
        {
            foreach (var language in new[] { "es", "en", "fr" })
            {
                yield return new TestCaseData(name, language).SetName($"{name}_{language}");
            }
        }
    }
}
