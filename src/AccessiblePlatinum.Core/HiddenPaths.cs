using System;
using System.Collections.Generic;
using static AccessiblePlatinum.Core.OutdoorMaps;

namespace AccessiblePlatinum.Core;

/// <summary>A path the game hides until late: the map it leads to, and the cell whose land tells it open.</summary>
internal sealed record HiddenPath(uint Destination, int CellX, int CellZ, int OpenLand);

/// <summary>
/// The paths the game hides, by the map they open from (ST-25, criterion 10). When it loads the
/// overworld the game covers Spring Path's cells with land 176 until it opens, and gives Route
/// 224's cell new land once Seabreak Path opens: the land is the ground the player walks on
/// (plan core/st-25, section 1 and D3).
/// </summary>
internal static class HiddenPaths
{
    private static readonly Dictionary<uint, HiddenPath[]> Maps = new()
    {
        [Route214] = new[] { new HiddenPath(SpringPath, 23, 22, 161) },
        [Route224] = new[] { new HiddenPath(SeabreakPath, 28, 15, 119) },
    };

    public static IReadOnlyList<HiddenPath> On(uint map) => Maps.TryGetValue(map, out var paths) ? paths : Array.Empty<HiddenPath>();
}
