using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground of a surfing player: the terrain's, and over its water. The game lets a step through where the height
/// changes by less than a collision (pret/pokeplatinum, commit 79f40c4: src/terrain_collision_manager.c,
/// TerrainCollisionManager_WillPlayerCollide; docs/implementation/surfing.md), so that is where the way goes ashore.
/// Once on land it never goes back into the water.
/// </summary>
internal sealed class WaterGround : IGround
{
    // TerrainCollisionManager_WillPlayerCollide turns back a change of height this big (GetVerticalDirection).
    private const int TooHigh = 20;

    private readonly Terrain _terrain;
    private readonly uint _map;

    public WaterGround(Terrain terrain, uint map)
    {
        _terrain = terrain;
        _map = map;
    }

    public bool Unreadable => _terrain.Unreadable;

    public Spot Start(Tile tile, bool onBridge, int height) =>
        !onBridge && _terrain.IsWater(tile)
            ? new Spot(tile, false, Nearest(tile, height) ?? height, OnWater: true)
            : new Spot(tile, onBridge);

    public Spot? Step(Spot from, Heading heading)
    {
        if (!from.OnWater)
        {
            return _terrain.Step(from, heading);
        }

        var tile = from.Tile.Step(heading);
        // On the water the way stays on the player's map (plan core/st-83, D3).
        if (_terrain.MapOf(tile) != _map)
        {
            return null;
        }

        var next = Nearest(tile, from.Height) ?? 0;
        if (Math.Abs(next - from.Height) >= TooHigh)
        {
            return null;
        }

        return _terrain.Float(from, heading) is { } afloat ? afloat with { Height = next } : _terrain.Step(from, heading);
    }

    public Spot? Jump(Spot from, Heading heading) => from.OnWater ? null : _terrain.Jump(from, heading);

    public bool CanEnd(Spot from, Heading heading) =>
        _terrain.CanEnd(from, heading)
        // A tile with no height may be the wall the way ends at.
        && (!from.OnWater
            || Nearest(from.Tile.Step(heading), from.Height) is not { } height
            || Math.Abs(height - from.Height) < TooHigh);

    // Of the tile's own heights, the nearest to the walker's; null when it has none.
    private int? Nearest(Tile tile, int walker) =>
        _terrain.HeightsAt(tile).OrderBy(each => Math.Abs(each - walker)).Cast<int?>().FirstOrDefault();
}
