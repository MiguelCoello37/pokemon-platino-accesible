namespace AccessiblePlatinum.Core;

/// <summary>A thing numbered during a visit to a map: the name it shares with those alike, what tells it apart and where the game put it.</summary>
internal readonly record struct VisitThing(MessageId Name, int Id, Tile Initial);
