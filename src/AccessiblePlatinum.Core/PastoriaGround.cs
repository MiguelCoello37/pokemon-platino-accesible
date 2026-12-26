using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground of the Pastoria Gym with its water at a level: the terrain's walls and, over them, the game's rule of the
/// heights (pret/pokeplatinum, commit 79f40c4: src/terrain_collision_manager.c, src/overlay008/gym_features.c;
/// docs/implementation/pastoria-gym.md).
/// </summary>
internal sealed class PastoriaGround : IGround
{
    // The water's heights are 0, 32 and 64 (PASTORIA_WATER_HEIGHT_LOW, _MIDDLE and _HIGH, in the game's units).
    private const int HeightPerLevel = 32;

    // The tiles the water's plate covers, traced in memory: from (1, 2), 25 by 38.
    private static readonly Tile PlateFrom = new(1, 2);
    private static readonly Tile PlateTo = new(25, 39);

    // TerrainCollisionManager_WillPlayerCollide turns back a change of height this big (GetVerticalDirection).
    private const int TooHigh = 20;

    // TILE_BEHAVIOR_DYNAMIC_HEIGHT_COLLISION is under water where its height is the water's, not its own: a walkway
    // level with the water is dry (TerrainCollisionManager_WillPlayerCollide). 0x56, 0x57 and 0x58, where walkways cross, are walked
    // only from the height of the low, middle and high water (PastoriaGym_DynamicMapFeaturesCheckCollision).
    private const int Covered = 0x59;
    private const int FirstCrossing = 0x56;
    private const int LastCrossing = 0x58;

    private readonly Terrain _terrain;
    private readonly int _water;

    public PastoriaGround(Terrain terrain, WaterLevel level)
    {
        _terrain = terrain;
        _water = (int)level * HeightPerLevel;
    }

    public bool Unreadable => _terrain.Unreadable;

    public Spot Start(Tile tile, bool onBridge, int height) => new(tile, onBridge, HeightOf(tile, height)?.Height ?? height);

    public Spot? Step(Spot from, Heading heading) =>
        _terrain.Step(from, heading) is { } next && Reached(from, next.Tile) is { } height ? next with { Height = height } : null;

    public Spot? Jump(Spot from, Heading heading) => null;

    public bool CanEnd(Spot from, Heading heading) =>
        _terrain.CanEnd(from, heading) && Reached(from, from.Tile.Step(heading)) is not null;

    private int? Reached(Spot from, Tile next)
    {
        if (HeightOf(next, from.Height) is not { } found || Math.Abs(found.Height - from.Height) >= TooHigh)
        {
            return null;
        }

        var behaviour = _terrain.BehaviourAt(next);
        if (behaviour == Covered && found.OfTheWater)
        {
            return null;
        }

        if (behaviour >= FirstCrossing && behaviour <= LastCrossing && from.Height != (behaviour - FirstCrossing) * HeightPerLevel)
        {
            return null;
        }

        return found.Height;
    }

    // Of the tile's own heights, the nearest to the walker's; the water's where it is over it and nearer, or the tile
    // has none.
    private (int Height, bool OfTheWater)? HeightOf(Tile tile, int walker)
    {
        var own = _terrain.HeightsAt(tile).OrderBy(each => Math.Abs(each - walker)).Cast<int?>().FirstOrDefault();
        var inPlate = tile.X >= PlateFrom.X && tile.X <= PlateTo.X && tile.Z >= PlateFrom.Z && tile.Z <= PlateTo.Z;
        if (inPlate && (own is not { } ground || (_water > ground && Math.Abs(_water - walker) < Math.Abs(ground - walker))))
        {
            return (_water, true);
        }

        return own is { } height ? (height, false) : null;
    }
}
