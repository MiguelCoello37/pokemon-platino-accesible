namespace AccessiblePlatinum.Core;

/// <summary>A map's kind, and its floor when its name gives one: 1 the ground floor, -1 the first basement.</summary>
public sealed class KnownMap
{
    public KnownMap(MapKind kind, int? floor = null)
    {
        Kind = kind;
        Floor = floor;
    }

    public MapKind Kind { get; }

    public int? Floor { get; }

    /// <summary>Whether it is a building's: a Pokémon Center, a Poké Mart, any other building or a lift.</summary>
    public bool IsIndoors => Kind is MapKind.PokemonCenter or MapKind.PokeMart or MapKind.Building or MapKind.Lift;

    /// <summary>Whether it is outdoors or a natural area: where a building is seen from outside.</summary>
    public bool IsOutside => Kind is MapKind.Outdoors or MapKind.NaturalArea;
}
