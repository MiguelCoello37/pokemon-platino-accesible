using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The people of the view's map, from the map objects: those in use and shown, on this map, that are a person or a
/// Pokémon, not the player nor a thing (plan core/st-35, D3). Numbered when the map repeats a name (D5).
/// </summary>
internal static class PeopleOfMap
{
    private const int PlayerLocalId = 255;

    /// <summary>Null when the map objects can't be read.</summary>
    public static IReadOnlyList<Person>? Read(OverworldView view, PersonSentence sentence)
    {
        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var called = objects
            .Where(each => each.InUse && !each.Hidden && each.Map == view.Map && each.LocalId != PlayerLocalId)
            .Select(each => (Record: each, Looks: Looks.Of(each.Looks)))
            .Where(each => each.Looks.Kind != LooksKind.Thing)
            .Select(each => (each.Record, Call: Call(each.Looks, view.Map)))
            .ToList();
        return called
            .Select(each => new Person(
                each.Record.LocalId,
                each.Call,
                Number(called, each),
                each.Record.Tile,
                each.Record.Facing,
                sentence))
            .ToList();
    }

    // Beyond Jubilife City a person is a person, but the people the player knows keep their name.
    private static PersonCall Call(Looks looks, uint map) => new(
        looks.Kind,
        looks.Species,
        looks.KnownAnywhere || ReviewedPeople.Contains(map) ? looks.Name : PersonNameId.Person);

    // From 1, from left to right and, in the same column, from top to bottom, by where the game put them.
    private static int? Number(List<(MapObjectRecord Record, PersonCall Call)> all, (MapObjectRecord Record, PersonCall Call) each)
    {
        var same = all.Where(other => other.Call == each.Call).OrderBy(other => other.Record.Initial.X).ThenBy(other => other.Record.Initial.Z).ToList();
        return same.Count > 1 ? same.FindIndex(other => other.Record.LocalId == each.Record.LocalId) + 1 : null;
    }
}
