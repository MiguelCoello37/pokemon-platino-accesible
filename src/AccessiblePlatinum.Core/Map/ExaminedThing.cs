using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A thing to interact with (glossary), such as a PC, a statue or a book: its name, its number when the map has more of
/// its name, and its tiles with the sides the player examines each from. A way to it ends in front of it, facing it.
/// </summary>
internal sealed class ExaminedThing : IPointOfInterest
{
    private readonly MessageId _name;
    private readonly int? _number;
    private readonly IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> _sides;

    public ExaminedThing(PointKey key, MessageId name, int? number, IReadOnlyDictionary<Tile, IReadOnlyCollection<Heading>> sides)
    {
        Key = key;
        _name = name;
        _number = number;
        _sides = sides;
        Tiles = sides.Keys.OrderBy(tile => tile.X).ThenBy(tile => tile.Z).ToList();
    }

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles { get; }

    public bool ReachedAcrossCounter => false;

    // Some stand on a tile that isn't blocked, where turning while still in motion would step onto it.
    public WalkEnd WalkEnd => WalkEnd.FacingFromRest;

    /// <summary>The tile of the thing the player reaches first from where they stand; the first of equals.</summary>
    public Tile NearestTile(Tile player) => Tiles.OrderBy(tile => tile.StepsFrom(player)).First();

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => _sides[tile];

    public string? Name(SavedGame savedGame, string language)
    {
        var name = Messages.Text(_name, language);
        return _number is { } number ? Messages.Text(MessageId.PlaceNumbered, language, name, number) : name;
    }

    public string? Say(OverworldView view, string language) =>
        Name(view.SavedGame, language) is { } name
            ? Messages.Text(MessageId.Joined, language, name, Steps.To(NearestTile(view.Player), view.Player, language))
            : null;
}
