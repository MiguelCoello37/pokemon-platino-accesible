namespace AccessiblePlatinum.Core;

/// <summary>
/// A map with rules of its own (glossary): a module that says what is there that isn't on any map. It implements an
/// interface for each kind of rule it has, and only those (plan core/st-95, D1).
/// </summary>
internal interface IMapWithRules
{
    /// <summary>Whether a map is this one, or one of its rooms.</summary>
    bool Has(uint map);
}
