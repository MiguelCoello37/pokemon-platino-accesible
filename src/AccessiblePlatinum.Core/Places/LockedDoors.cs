using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The buildings whose doors the game keeps locked for a while: meanwhile its scripts keep the door on
/// another tile (SetWarpEventPos), which is read as the building's own door (plan core/st-61, section 1:
/// pret/pokeplatinum, commit 79f40c4, the maps' scripts.s and events.json).
/// </summary>
public static class LockedDoors
{
    public static readonly IReadOnlyList<(uint Map, uint Destination, Tile Locked, Tile Door)> All = new (uint, uint, Tile, Tile)[]
    {
        (33, 43, new Tile(59, 712), new Tile(58, 713)), // CANALAVE_CITY, the harbor inn
        (200, 201, new Tile(243, 650), new Tile(243, 654)), // VALLEY_WINDWORKS_OUTSIDE, the building
        (450, 454, new Tile(652, 336), new Tile(652, 338)), // SURVIVAL_AREA, the battleground
    };

    /// <summary>The door where its building's door is, whether it is locked or not.</summary>
    internal static Door Seen(uint map, Door door)
    {
        foreach (var each in All)
        {
            if (each.Map == map && each.Destination == door.Destination && each.Locked == door.Tile)
            {
                return new Door(each.Door, door.Destination);
            }
        }

        return door;
    }
}
