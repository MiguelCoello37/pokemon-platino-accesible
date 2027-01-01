namespace AccessiblePlatinum.Core;

/// <summary>A map whose ice sends the character sliding, asked only on it.</summary>
internal interface IMapWithIce : IMapWithRules
{
    /// <summary>Whether a slide with speed breaks this map object and goes on.</summary>
    bool Breaks(MapObjectRecord each);
}
