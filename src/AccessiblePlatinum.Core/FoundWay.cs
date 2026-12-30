using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What the search of a way found.</summary>
/// <param name="Stretches">Empty where the player already is at the way's end; null with no way.</param>
/// <param name="Facing">The way the player looks where the way starts, as their map object keeps it.</param>
/// <param name="Missing">With no way, the moves and badges that would open one, in the order it meets them (ST-45).</param>
internal sealed record FoundWay(IReadOnlyList<Stretch>? Stretches, int Facing, IReadOnlyList<MessageId> Missing);
