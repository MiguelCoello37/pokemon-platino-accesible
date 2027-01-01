using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The characters with a name of their own who share their looks with ordinary people (plan core/st-47, D3). A map
/// is named by its number (pret/pokeplatinum's generated/map_headers.txt) and a person by their localID, the position
/// in the map's res/field/maps/*/events.json (commit 79f40c4).
/// </summary>
internal static class NamedPeople
{
    private static readonly Dictionary<(uint Map, int LocalId), PersonNameId> Names = new()
    {
        [(115, 0)] = PersonNameId.Bebe,
        [(86, 32)] = PersonNameId.Keira,
        [(117, 6)] = PersonNameId.Keira,
        [(86, 6)] = PersonNameId.MrGoods,
        [(370, 1)] = PersonNameId.MrBacklot,
        [(205, 4)] = PersonNameId.MrFuego,
        [(33, 16)] = PersonNameId.Eldritch,
        [(44, 2)] = PersonNameId.Eldritch,
        [(375, 0)] = PersonNameId.DrFootstep,
        [(170, 1)] = PersonNameId.Mindy,
        [(158, 0)] = PersonNameId.Julia,
        [(364, 0)] = PersonNameId.Wilma,
        [(499, 0)] = PersonNameId.Meister,
        [(11, 0)] = PersonNameId.Felicity,
        [(118, 0)] = PersonNameId.Dexter,
        [(422, 2)] = PersonNameId.Roseanne,
        [(54, 1)] = PersonNameId.Hilary,
        [(76, 0)] = PersonNameId.Norton,
    };

    /// <summary>Null when the person is only known by their looks.</summary>
    public static PersonNameId? Of(uint map, int localId) =>
        Names.TryGetValue((map, localId), out var name) ? name : null;
}
