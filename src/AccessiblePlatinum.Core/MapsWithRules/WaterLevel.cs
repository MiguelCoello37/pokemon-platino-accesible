namespace AccessiblePlatinum.Core;

/// <summary>
/// How high the water of the Pastoria Gym is (glossary: water level). Each value is the byte the saved game keeps, the
/// button pressed (src/persisted_map_features_init.c, pret/pokeplatinum at 79f40c4; traced).
/// </summary>
internal enum WaterLevel
{
    Low,
    Middle,
    High,
}
