using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What a point of interest is: a place entered through a door (ST-19), a connection walked into (ST-25), a person (ST-35), a Poké Ball on the ground (ST-36) an obstacle (ST-37) or a thing to interact with (ST-40, ST-82), the blue tile of a gym room (ST-71) or a gym button (ST-78).</summary>
internal enum PointKind
{
    Door,
    Connection,
    Person,
    MapItem,
    Obstacle,
    Examined,

    // A thing to interact with that is a map object: its id is the object's, which could equal a block's.
    ExaminedObject,
    BlueTile,
    GymButton,
}

/// <summary>
/// What a place is remembered by while selected (plan core/st-19, D4; core/st-25): its kind and
/// its first door among the map's, or its access's position in the map's table.
/// </summary>
internal readonly record struct PointKey(PointKind Kind, int Id);

/// <summary>A place: its name, its number when the name is repeated on the map, and the tiles the player walks to.</summary>
internal sealed class Place : IPointOfInterest
{
    private readonly IReadOnlyList<Tile> _tiles;

    public Place(DoorName name, int? number, IReadOnlyList<Tile> tiles, PointKey key, MessageId numbered)
    {
        Name = name;
        Number = number;
        _tiles = tiles;
        Key = key;
        Numbered = numbered;
    }

    public DoorName Name { get; }

    /// <summary>From 1, among the places of the map with its name and kind; null when no other has it.</summary>
    public int? Number { get; }

    public PointKey Key { get; }

    /// <summary>The wording of the place name with its number, set by the module that makes the place.</summary>
    public MessageId Numbered { get; }

    public IReadOnlyList<Tile> Tiles => _tiles;

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => Headings.All;

    public bool ReachedAcrossCounter => false;

    public WalkEnd WalkEnd => Key.Kind == PointKind.Door ? WalkEnd.Through : WalkEnd.On;

    string? IPointOfInterest.Name(SavedGame savedGame, string language) => new PlaceSentence(language).Name(this, savedGame);

    /// <summary>The tile of the place the player reaches first from where they stand; the first of equals.</summary>
    public Tile NearestTile(Tile player) => _tiles.OrderBy(tile => tile.StepsFrom(player)).First();

    public string? Say(OverworldView view, string language) =>
        new PlaceSentence(language).Of(this, NearestTile(view.Player), view);
}
