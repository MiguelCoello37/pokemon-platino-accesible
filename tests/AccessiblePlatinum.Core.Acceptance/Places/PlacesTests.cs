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
            if ((there.Name == PlaceNameId.StairsUp && back.Name != PlaceNameId.StairsDown)
                || (there.Name == PlaceNameId.StairsDown && back.Name != PlaceNameId.StairsUp))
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

    [Test]
    public void EachLockedDoorIsMovedOntoADoorOfItsBuilding()
    {
        var missing = LockedDoors.All
            .Where(locked => !EveryDoor().Any(d => d.Data.Number == locked.Map && d.Door.Destination == locked.Destination
                && d.Door.X == locked.Door.X && d.Door.Z == locked.Door.Z))
            .ToList();

        Assert.That(missing, Is.Empty);
    }

    // ST-46, criterion 6: no place seen from outside is left with the generic name.
    [Test]
    public void EveryPlaceSeenFromOutsideHasItsReviewedName()
    {
        var gates = ReviewedGates.All.Select(gate => gate.Gate).ToHashSet();
        var missing = EveryDoor()
            .Where(d => d.Door.Destination != GameDoors.Dynamic)
            .Select(d => (From: MapKinds.Of((uint)d.Data.Number), To: (uint)d.Door.Destination))
            .Where(d => d.From.Kind == MapKind.Outdoors && MapKinds.Of(d.To).Kind is not (MapKind.Outdoors or MapKind.None or MapKind.PokemonCenter or MapKind.PokeMart)
                || d.From.Kind == MapKind.NaturalArea && (MapKinds.Of(d.To).IsIndoors || MapKinds.Of(d.To).Kind == MapKind.Cave))
            .Where(d => ReviewedPlaces.Of(d.To) is null && !gates.Contains(d.To))
            .Select(d => d.To)
            .Distinct()
            .ToList();

        Assert.That(missing, Is.Empty);
    }

    [Test]
    public void EachGateHasADoorToEachOfItsSides()
    {
        var wrong = ReviewedGates.All
            .SelectMany(gate => new[] { (gate.Gate, Side: gate.One), (gate.Gate, Side: gate.Other) })
            .Where(pair => !EveryDoor().Any(d => d.Data.Number == pair.Gate && d.Door.Destination == pair.Side)
                || !EveryDoor().Any(d => d.Data.Number == pair.Side && d.Door.Destination == pair.Gate))
            .ToList();

        Assert.That(wrong, Is.Empty);
    }

    [Test]
    public void EveryDoorThatSaysWhereHasADestination()
    {
        var silent = EveryDoor()
            .Where(d => d.Door.Destination != GameDoors.Dynamic && ReviewedGates.SaysWhere((uint)d.Data.Number, (uint)d.Door.Destination))
            .Where(d => DoorNames.Of((uint)d.Data.Number, (uint)d.Door.Destination).To is null)
            .Select(d => $"{d.Map} ({d.Door.X}, {d.Door.Z})")
            .ToList();

        Assert.That(silent, Is.Empty);
    }

    // Gates and ways out of the whole game: each one's destination has its phrase.
    [TestCase("es")]
    [TestCase("en")]
    public void EveryDestinationADoorSaysHasItsPhrase(string language)
    {
        foreach (var (_, data, door) in EveryDoor().Where(d => d.Door.Destination != GameDoors.Dynamic))
        {
            if (DoorNames.Of((uint)data.Number, (uint)door.Destination).To is { } destination)
            {
                Assert.That(PlaceNames.To(destination, language), Does.Not.Contain("{"));
            }
        }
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
