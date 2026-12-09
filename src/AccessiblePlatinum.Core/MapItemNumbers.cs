using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The number of each Poké Ball of a map, fixed while the player is on it: every one seen since they entered counts,
/// also one already picked up, so the others keep their number (plan core/st-36, D1). From 1, from left to right and,
/// in the same column, from top to bottom, by where the game put them; none while fewer than two were seen.
/// </summary>
internal sealed class MapItemNumbers
{
    private readonly Dictionary<int, Tile> _seen = new();

    public void Remember(IEnumerable<MapObjectRecord> pokeBalls)
    {
        foreach (var each in pokeBalls)
        {
            if (!_seen.ContainsKey(each.LocalId))
            {
                _seen[each.LocalId] = each.Initial;
            }
        }
    }

    public int? Of(int localId)
    {
        if (_seen.Count < 2 || !_seen.ContainsKey(localId))
        {
            return null;
        }

        var ordered = _seen.OrderBy(each => each.Value.X).ThenBy(each => each.Value.Z).ThenBy(each => each.Key).ToList();
        return ordered.FindIndex(each => each.Key == localId) + 1;
    }

    public void Reset() => _seen.Clear();
}
