using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A place: its name, its number when the name is repeated on the map, and its doors.</summary>
internal sealed class Place
{
    public Place(PlaceNameId name, int? number, IReadOnlyList<int> doors)
    {
        Name = name;
        Number = number;
        Doors = doors;
    }

    public PlaceNameId Name { get; }

    /// <summary>From 1, in the order the game keeps the doors; null when no other place has the name.</summary>
    public int? Number { get; }

    /// <summary>Its doors, by their position among the map's, in the game's order.</summary>
    public IReadOnlyList<int> Doors { get; }

    /// <summary>What the place is remembered by while selected (plan core/st-19, D4).</summary>
    public int FirstDoor => Doors[0];
}
