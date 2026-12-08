namespace AccessiblePlatinum.Core;

/// <summary>What a map of the game is, as far as its places go.</summary>
public enum MapKind
{
    /// <summary>A map no door leads to, or a number the game has no map for.</summary>
    None,

    /// <summary>A town, a city or a route.</summary>
    Outdoors,

    /// <summary>A forest, lake, meadow or spring entered through a door.</summary>
    NaturalArea,

    PokemonCenter,
    PokeMart,

    /// <summary>Any other building, or a room of one.</summary>
    Building,

    Cave,
    Lift,
}
