using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A tree to cut or a rock to break or push: what it is, where it stands and its number when the map has more than one alike.</summary>
internal sealed class Obstacle : IPointOfInterest
{
    private readonly MessageId _name;
    private readonly int? _number;
    private readonly Tile _tile;

    public Obstacle(int localId, MessageId name, int? number, Tile tile)
    {
        Key = new PointKey(PointKind.Obstacle, localId);
        _name = name;
        _number = number;
        _tile = tile;
    }

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles => new[] { _tile };

    public bool ReachedAcrossCounter => false;

    public Tile NearestTile(Tile player) => _tile;

    public string? Say(OverworldView view, string language)
    {
        var name = Messages.Text(_name, language);
        if (_number is { } number)
        {
            name = Messages.Text(MessageId.PlaceNumbered, language, name, number);
        }

        return Messages.Text(MessageId.Joined, language, name, Steps.To(_tile, view.Player, language));
    }
}
