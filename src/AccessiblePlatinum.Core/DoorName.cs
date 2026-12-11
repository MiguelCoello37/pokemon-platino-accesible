namespace AccessiblePlatinum.Core;

/// <summary>The name of a door: its words and, when it says where it leads, the destination.</summary>
public readonly record struct DoorName(PlaceNameId Name, PlaceNameId? To = null)
{
    public static DoorName Gate(PlaceNameId destination) => new(PlaceNameId.GateTo, destination);

    public static DoorName Exit(PlaceNameId destination) => new(PlaceNameId.ExitTo, destination);

    public static implicit operator DoorName(PlaceNameId name) => new(name);
}
