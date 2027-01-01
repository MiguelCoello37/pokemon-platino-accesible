using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A map with points of interest that are on no other, asked only on it.</summary>
internal interface IMapWithPoints : IMapWithRules
{
    /// <summary>
    /// The map's own points of interest, on top of any map's; null when they can't be read. It is asked every frame too, so
    /// that whatever has a number gets it on being seen, and not at the first press.
    /// </summary>
    IReadOnlyList<IPointOfInterest>? PointsOf(OverworldView view);
}
