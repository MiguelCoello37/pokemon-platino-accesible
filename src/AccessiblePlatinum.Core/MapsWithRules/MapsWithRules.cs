using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The maps with rules of their own, whatever they are: what the ways, the walk and the points of interest ask for the
/// player's map (plan core/st-95, section 2).
/// </summary>
internal sealed class MapsWithRules
{
    private readonly IReadOnlyList<IMapWithRules> _maps;

    public MapsWithRules(IReadOnlyList<IMapWithRules> maps)
    {
        _maps = maps;
    }

    /// <summary>A map's rules of a kind; null when it has none, which is never a failed read.</summary>
    public T? Of<T>(uint map)
        where T : class, IMapWithRules => _maps.OfType<T>().FirstOrDefault(each => each.Has(map));
}
