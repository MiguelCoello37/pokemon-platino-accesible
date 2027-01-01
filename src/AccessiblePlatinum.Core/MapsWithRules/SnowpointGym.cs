namespace AccessiblePlatinum.Core;

/// <summary>
/// The ice and the snowballs of the Snowpoint Gym (ST-97; docs/implementation/snowpoint-gym.md; pret/pokeplatinum, commit
/// 79f40c4, src/overlay005/ov5_021DFB54.c).
/// </summary>
internal sealed class SnowpointGym : IMapWithIce
{
    private const uint Map = 167;

    // The looks ov5_021E06A8 asks for.
    private const int Snowball = 118;

    public bool Has(uint map) => map == Map;

    public bool Breaks(MapObjectRecord each) => each.Looks == Snowball;
}
