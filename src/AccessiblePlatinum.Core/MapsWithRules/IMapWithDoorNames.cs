namespace AccessiblePlatinum.Core;

/// <summary>A map whose doors have names of their own, asked only on it.</summary>
internal interface IMapWithDoorNames : IMapWithRules
{
    /// <summary>The name of the door on a tile; null for one with none of its own.</summary>
    DoorName? DoorAt(uint map, Tile tile);
}
