using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The tiles that stop the bike and not who walks, and the bike bridges, the other way round (src/player_move.c,
/// PlayerAvatar_CheckBikeCollision and PlayerAvatar_WillBeOnBikeBridge; commit 79f40c4).
/// </summary>
internal static class BikeTiles
{
    // Behaviours (include/constants/field/map_tile_behaviors.h).
    private const int FirstBridgeUpAndDown = 0x76;
    private const int LastBridgeUpAndDown = 0x79;
    private const int FirstBridgeSideways = 0x7A;
    private const int LastBridgeSideways = 0x7D;

    // Very tall grass, the four snows, the two muds with and without grass, and the snow under a bridge over it.
    private static readonly HashSet<int> Walls = new() { 0x03, 0xA1, 0xA2, 0xA3, 0xA8, 0xA4, 0xA5, 0xA6, 0xA7, 0x75 };

    public static bool IsBikeBridge(int behaviour) => behaviour is >= FirstBridgeUpAndDown and <= LastBridgeSideways;

    /// <summary>Whether a step in a heading onto a tile, up on a bridge or not, is one the bike can't take.</summary>
    public static bool Blocks(int behaviour, bool onBridge, Heading heading)
    {
        if (!onBridge)
        {
            return Walls.Contains(behaviour);
        }

        var sideways = heading is Heading.Left or Heading.Right;
        return sideways
            ? behaviour is >= FirstBridgeUpAndDown and <= LastBridgeUpAndDown
            : behaviour is >= FirstBridgeSideways and <= LastBridgeSideways;
    }
}
