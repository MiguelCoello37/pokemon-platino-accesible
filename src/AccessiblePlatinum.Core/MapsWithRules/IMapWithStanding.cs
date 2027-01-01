using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A map where what stands in the way isn't what does on any map, asked only on it.</summary>
internal interface IMapWithStanding : IMapWithRules
{
    /// <summary>The map objects that shut the tile they are on, instead of `MapObjects.Standing`.</summary>
    IEnumerable<MapObjectRecord> InTheWay(IReadOnlyList<MapObjectRecord> objects);
}
