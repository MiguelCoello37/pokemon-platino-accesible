using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The number of each thing of a map told apart only by its looks (Poké Balls, obstacles), among those with the same
/// looks, fixed while the player is on the map: every one seen since they entered counts, also one already gone, so the
/// others keep their number (plan core/st-36, D1; core/st-37, D1). From 1, from left to right and, in the same column,
/// from top to bottom, by where the game put them; none while fewer than two were seen.
/// </summary>
internal sealed class VisitNumbers
{
    private readonly Dictionary<(int Looks, int LocalId), Tile> _seen = new();

    public void Remember(IEnumerable<MapObjectRecord> things)
    {
        foreach (var each in things)
        {
            if (!_seen.ContainsKey((each.Looks, each.LocalId)))
            {
                _seen[(each.Looks, each.LocalId)] = each.Initial;
            }
        }
    }

    public int? Of(MapObjectRecord thing)
    {
        var alike = _seen
            .Where(each => each.Key.Looks == thing.Looks)
            .OrderBy(each => each.Value.X)
            .ThenBy(each => each.Value.Z)
            .ThenBy(each => each.Key.LocalId)
            .ToList();
        var position = alike.FindIndex(each => each.Key.LocalId == thing.LocalId);
        return alike.Count < 2 || position < 0 ? null : position + 1;
    }

    public void Reset() => _seen.Clear();
}
