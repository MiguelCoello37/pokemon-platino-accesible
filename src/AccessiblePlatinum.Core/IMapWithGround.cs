namespace AccessiblePlatinum.Core;

/// <summary>A map whose ways go over a ground of its own, asked only on it.</summary>
internal interface IMapWithGround : IMapWithRules
{
    /// <summary>
    /// False when what the ground needs can't be read; a null ground when this way goes over what any map's would.
    /// </summary>
    bool TryReadGround(WayAsked asked, out IGround? ground);
}
