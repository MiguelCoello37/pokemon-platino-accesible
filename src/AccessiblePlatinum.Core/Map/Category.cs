using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The part of the map's list that J, K and L go through, chosen with Shift+J and Shift+L (ST-26).
/// A later category is one more row (plan core/st-26, D2).
/// </summary>
internal sealed class Category
{
    public static readonly Category All = new(MessageId.AllCategory, MessageId.NoPlaces, PointKind.Door, PointKind.Connection, PointKind.Person, PointKind.MapItem, PointKind.Obstacle, PointKind.Examined, PointKind.ExaminedObject, PointKind.BlueTile, PointKind.GymButton);
    public static readonly Category Connections = new(MessageId.ConnectionsCategory, MessageId.NoConnections, PointKind.Connection);
    public static readonly Category Places = new(MessageId.PlacesCategory, MessageId.NoPlaces, PointKind.Door, PointKind.BlueTile, PointKind.GymButton);
    public static readonly Category People = new(MessageId.PeopleCategory, MessageId.NoPeople, PointKind.Person);
    public static readonly Category MapItems = new(MessageId.MapItemsCategory, MessageId.NoMapItems, PointKind.MapItem);
    public static readonly Category Obstacles = new(MessageId.ObstaclesCategory, MessageId.NoObstacles, PointKind.Obstacle);
    public static readonly Category ToInteract = new(MessageId.ToInteractCategory, MessageId.NothingToInteract, PointKind.Examined, PointKind.ExaminedObject);

    private static readonly Category[] InOrder = { All, Connections, Places, People, MapItems, Obstacles, ToInteract };

    private readonly PointKind[] _kinds;

    private Category(MessageId name, MessageId empty, params PointKind[] kinds)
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

    public bool Holds(IPointOfInterest point) => _kinds.Contains(point.Key.Kind);
}
