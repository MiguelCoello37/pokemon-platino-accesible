using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A Poké Ball on the ground of the map: where it lies and its number when the map has more than one. What is inside isn't said.</summary>
internal sealed class MapItem : IPointOfInterest
{
    private readonly int? _number;
    private readonly Tile _tile;

    public MapItem(int localId, int? number, Tile tile)
    {
        Key = new PointKey(PointKind.MapItem, localId);
        _number = number;
        _tile = tile;
    }

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles => new[] { _tile };

    public bool ReachedAcrossCounter => false;

    public Tile NearestTile(Tile player) => _tile;

    public string? Say(OverworldView view, string language)
    {
        var name = Messages.Text(MessageId.PokeBall, language);
        if (_number is { } number)
        {
            name = Messages.Text(MessageId.PlaceNumbered, language, name, number);
        }

        return Messages.Text(MessageId.Joined, language, name, Steps.To(_tile, view.Player, language));
    }
}
