using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The connections of a map as places (ST-25): one per access, numbered among those to the
/// same map (criterion 3), and none to a path the game still hides (criterion 10).
/// </summary>
internal static class MapConnections
{
    /// <param name="hidden">The maps whose paths the game still hides from this one.</param>
    public static IReadOnlyList<Place> Of(uint map, IReadOnlyCollection<uint> hidden)
    {
        var accesses = Connections.Of(map)
            .Select((access, position) => (Access: access, Position: position))
            .Where(each => !hidden.Contains(each.Access.Destination))
            .ToList();
        return accesses
            .Select(each =>
            {
                var same = accesses.Where(other => other.Access.Destination == each.Access.Destination).ToList();
                var number = same.Count > 1 ? same.FindIndex(other => other.Position == each.Position) + 1 : (int?)null;
                var name = ConnectionNames.Of(each.Access.Destination)!.Value;
                return new Place(name, number, each.Access.Tiles, new PointKey(PointKind.Connection, each.Position), MessageId.AccessNumbered);
            })
            .ToList();
    }
}
