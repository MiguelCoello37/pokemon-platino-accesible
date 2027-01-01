using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The view's map as everyone stands now, for a search of its own.</summary>
/// <param name="Shut">The tiles nobody steps on: who stands, doors and accesses, and what a move would remove.</param>
/// <param name="PlayerHeight">The height of the player's map object.</param>
/// <param name="PlayerOnBridge">Whether the player is on the upper level of a bridge.</param>
internal sealed record StandingMap(Terrain Terrain, IReadOnlyCollection<Tile> Shut, int PlayerHeight, bool PlayerOnBridge);
