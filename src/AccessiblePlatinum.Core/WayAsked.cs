using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What a way is asked over, all of it read already: what the ground of a map with rules of its own may need.</summary>
/// <param name="Goal">The point of interest the way goes to; null when only a floor is walked.</param>
internal sealed record WayAsked(
    OverworldView View,
    Terrain Terrain,
    AvatarState Avatar,
    IReadOnlyList<MapObjectRecord> Objects,
    PointKey? Goal);
