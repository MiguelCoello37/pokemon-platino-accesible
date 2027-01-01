using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The furnishings a tile's behaviour makes: what each is and the sides the game lets the player examine it from
/// (`Field_TileBehaviorToScript`, pret/pokeplatinum commit 79f40c4, src/overlay005/field_control.c:652;
/// docs/implementation/furnishings.md). A side is the heading the player faces, north `Up`.
/// </summary>
internal static class FurnishingKinds
{
    private static readonly IReadOnlyCollection<Heading> FacingNorth = new[] { Heading.Up };

    private static readonly Dictionary<int, (MessageId Name, IReadOnlyCollection<Heading> Sides)> ByBehaviour = new()
    {
        [0x83] = (MessageId.FurnishingPc, FacingNorth),
        [0x86] = (MessageId.FurnishingTv, FacingNorth),
        [0x85] = (MessageId.FurnishingWallMap, Headings.All),
        [0xE0] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xE1] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xE2] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xEA] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xE5] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xEB] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xEC] = (MessageId.FurnishingBookshelf, Headings.All),
        [0xE4] = (MessageId.FurnishingTrashCan, Headings.All),
    };

    /// <summary>Every behaviour that makes a furnishing.</summary>
    public static IReadOnlyCollection<int> Behaviours { get; } = ByBehaviour.Keys.ToList();

    /// <summary>What a tile with this behaviour is and where it is examined from; null when it is no furnishing.</summary>
    public static (MessageId Name, IReadOnlyCollection<Heading> Sides)? Of(int behaviour) =>
        ByBehaviour.TryGetValue(behaviour, out var kind) ? kind : null;
}
