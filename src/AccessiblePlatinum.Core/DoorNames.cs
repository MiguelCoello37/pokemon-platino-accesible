namespace AccessiblePlatinum.Core;

/// <summary>
/// The name of a door, from the map it is on and the one it leads to: the first rule
/// that applies (plan core/st-19, section 2).
/// </summary>
public static class DoorNames
{
    public static PlaceNameId Of(uint from, uint to)
    {
        var here = MapKinds.Of(from);
        var there = MapKinds.Of(to);

        if (PlaceNames.Between(from, to) is { } pair)
        {
            return pair;
        }

        if (PlaceNames.Room(to) is { } room)
        {
            return room;
        }

        if (PlaceNames.WayBackFrom(from) is { } wayBack)
        {
            return wayBack;
        }

        if (here.Kind == MapKind.Lift)
        {
            return PlaceNameId.Exit;
        }

        if (here.IsOutside && there.Kind != MapKind.Outdoors && there.Kind != MapKind.None)
        {
            return PlaceNames.Of(to) ?? SeenFromOutside(there.Kind);
        }

        if (there.IsOutside)
        {
            return PlaceNameId.Exit;
        }

        if (there.Kind == MapKind.Lift)
        {
            return PlaceNameId.Lift;
        }

        if (here.Floor is { } floor && there.Floor is { } other && floor != other)
        {
            return other > floor ? PlaceNameId.StairsUp : PlaceNameId.StairsDown;
        }

        return here.Kind is MapKind.Cave or MapKind.NaturalArea ? PlaceNameId.Passage : PlaceNameId.Door;
    }

    // Criterion 14: beyond Jubilife City, what has no reviewed name is told by what it is.
    private static PlaceNameId SeenFromOutside(MapKind kind) => kind switch
    {
        MapKind.PokemonCenter => PlaceNameId.PokemonCenter,
        MapKind.PokeMart => PlaceNameId.PokeMart,
        MapKind.Cave or MapKind.NaturalArea => PlaceNameId.Cave,
        _ => PlaceNameId.Building,
    };
}
