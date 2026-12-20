namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A bg event of the map as the game keeps it: its tile, its type (0 facing, 1 wall sign, 2 hidden item) and the way
/// the player must face to trigger it (0 north, 1 east, 2 west, 3 south, 4 all, 5 west and east, 6 north and south).
/// </summary>
public sealed record GameBgEvent(int X, int Z, int Type, int Dir);
