namespace AccessiblePlatinum.Core;

/// <summary>
/// One record of the map objects manager, as the game keeps it (docs/implementation/map-objects.md):
/// what stands or walks on the map, a person or a thing.
/// </summary>
internal readonly record struct MapObjectRecord(bool InUse, bool Hidden, bool Solid, int LocalId, uint Map, int Looks, int Facing, Tile Initial, Tile Tile, bool OnBridge, int Data, int Height, int Script);
