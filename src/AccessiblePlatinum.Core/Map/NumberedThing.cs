using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A Poké Ball on the ground or an obstacle: what it is, where it stands and its number when the map has more than
/// one alike. What is inside a Poké Ball isn't said.
/// </summary>
internal sealed class NumberedThing : IPointOfInterest
{
    private readonly MessageId _name;
    private readonly int? _number;
    private readonly Tile _tile;

    public NumberedThing(PointKey key, MessageId name, int? number, Tile tile)
    {
        Key = key;
        _name = name;
        _number = number;
        _tile = tile;
    }

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles => new[] { _tile };

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => Headings.All;

    public bool ReachedAcrossCounter => false;

    public WalkEnd WalkEnd => WalkEnd.Facing;

    public Tile NearestTile(Tile player) => _tile;

    public string? Name(SavedGame savedGame, string language) => Named(_name, _number, language);

    public static string Named(MessageId name, int? number, string language)
    {
        var alone = Messages.Text(name, language);
        return number is { } n ? Messages.Text(MessageId.PlaceNumbered, language, alone, n) : alone;
    }

    public string? Say(OverworldView view, string language) =>
        Name(view.SavedGame, language) is { } name ? Messages.Text(MessageId.Joined, language, name, Steps.To(_tile, view.Player, language)) : null;
}
