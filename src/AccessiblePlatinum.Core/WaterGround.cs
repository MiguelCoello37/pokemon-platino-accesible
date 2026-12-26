using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground of a player who surfs or can: the terrain's, and over its water. The game lets a step through where the
/// height changes by less than a collision (pret/pokeplatinum, commit 79f40c4: src/terrain_collision_manager.c,
/// TerrainCollisionManager_WillPlayerCollide; docs/implementation/surfing.md), so that is where the way goes ashore.
/// From land it goes into the water only when the player can start surfing.
/// </summary>
internal sealed class WaterGround : IGround
{
    private readonly Terrain _terrain;
    private readonly uint _map;

    private readonly bool _canStart;

    public WaterGround(Terrain terrain, uint map, bool canStart)
    {
        _terrain = terrain;
        _map = map;
        _canStart = canStart;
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
            return _terrain.Step(from, heading) ?? StartSurfing(from, heading);
        }

        var tile = from.Tile.Step(heading);
        // On the water the way stays on the player's map (plan core/st-83, D3).
        if (_terrain.MapOf(tile) != _map)
        {
            return null;
        }

        var next = Nearest(tile, from.Height) ?? 0;
        if (Math.Abs(next - from.Height) >= Terrain.TooHigh)
        {
            return null;
        }

        return _terrain.Float(from, heading) is { } afloat ? afloat with { Height = next } : _terrain.Step(from, heading);
    }

    /// <summary>Whether A would start surfing from a spot on land towards a heading, whatever map the water is.</summary>
    public bool CanStartSurfing(Spot from, Heading heading) =>
        // Up on a bridge the game doesn't let the player surf (PlayerAvatar_CanUseSurf).
        _canStart && !from.OnBridge && _terrain.Float(from, heading) is not null;

    // Onto the water from land, on the player's map and at the level of the water.
    private Spot? StartSurfing(Spot from, Heading heading)
    {
        var tile = from.Tile.Step(heading);
        if (!CanStartSurfing(from, heading) || _terrain.MapOf(tile) != _map)
        {
            return null;
        }

        var walker = _terrain.HeightsAt(from.Tile).DefaultIfEmpty(0).ToList();
        var closest = _terrain.HeightsAt(tile).DefaultIfEmpty(0)
            .SelectMany(water => walker.Select(land => (Gap: Math.Abs(water - land), Water: water)))
            .OrderBy(pair => pair.Gap)
            .First();
        return closest.Gap < Terrain.TooHigh && _terrain.Float(from, heading) is { } afloat ? afloat with { Height = closest.Water } : null;
    }

    public Spot? Jump(Spot from, Heading heading) => from.OnWater ? null : _terrain.Jump(from, heading);

    public bool CanEnd(Spot from, Heading heading) =>
        _terrain.CanEnd(from, heading)
        // A tile with no height may be the wall the way ends at.
        && (!from.OnWater
            || Nearest(from.Tile.Step(heading), from.Height) is not { } height
            || Math.Abs(height - from.Height) < Terrain.TooHigh);

    private int? Nearest(Tile tile, int walker) =>
        _terrain.HeightsAt(tile).OrderBy(each => Math.Abs(each - walker)).Cast<int?>().FirstOrDefault();
}
