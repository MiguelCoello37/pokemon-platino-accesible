using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The part of the map's list that J, K and L go through, chosen with Shift+J and Shift+L (ST-26).
/// A later category is one more row (plan core/st-26, D2).
/// </summary>
internal sealed class Category
{
    public static readonly Category All = new(MessageId.AllCategory, MessageId.NoPlaces, PlaceKind.Door, PlaceKind.Connection);
    public static readonly Category Connections = new(MessageId.ConnectionsCategory, MessageId.NoConnections, PlaceKind.Connection);
    public static readonly Category Places = new(MessageId.PlacesCategory, MessageId.NoPlaces, PlaceKind.Door);

    private static readonly Category[] InOrder = { All, Connections, Places };

    private readonly PlaceKind[] _kinds;

    private Category(MessageId name, MessageId empty, params PlaceKind[] kinds)
    {
        Name = name;
        Empty = empty;
        _kinds = kinds;
    }

    public MessageId Name { get; }

    /// <summary>What J, K and L say when the map has nothing in the category.</summary>
    public MessageId Empty { get; }

    public Category Next => InOrder[(Position + 1) % InOrder.Length];

    public Category Previous => InOrder[(Position + InOrder.Length - 1) % InOrder.Length];

    private int Position => System.Array.IndexOf(InOrder, this);

    public bool Holds(Place place) => _kinds.Contains(place.Key.Kind);
}
