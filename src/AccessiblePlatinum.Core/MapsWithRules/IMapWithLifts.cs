namespace AccessiblePlatinum.Core;

/// <summary>A map whose floor has lifts, asked only on it.</summary>
internal interface IMapWithLifts : IMapWithRules
{
    /// <summary>Where each lift is, a bit each, cheap enough for every frame. False when it can't be read.</summary>
    bool TryReadBits(OverworldView view, out uint bits);

    /// <summary>The lifts as they are now. False when they can't be read.</summary>
    bool TryRead(OverworldView view, out LiftSet lifts);
}
