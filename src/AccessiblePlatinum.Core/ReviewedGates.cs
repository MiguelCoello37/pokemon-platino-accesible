using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The doors that say where they lead (ST-46): the two sides of every gate, and the maps whose
/// ways outside come out at different places. Maps are named by their number, as in
/// pret/pokeplatinum's generated/map_headers.txt (commit 79f40c4).
/// </summary>
public static class ReviewedGates
{
    private static readonly Dictionary<uint, (uint One, uint Other)> Gates = new()
    {
        [80] = (65, 350), // ROUTE_206_CYCLING_ROAD_NORTH_GATE: ETERNA_CITY, ROUTE_206
        [107] = (86, 253), // HEARTHOME_CITY_WEST_GATE_TO_AMITY_SQUARE: HEARTHOME_CITY, AMITY_SQUARE
        [108] = (86, 253), // HEARTHOME_CITY_EAST_GATE_TO_AMITY_SQUARE: HEARTHOME_CITY, AMITY_SQUARE
        [109] = (86, 354), // ROUTE_208_GATE_TO_HEARTHOME_CITY: HEARTHOME_CITY, ROUTE_208
        [110] = (86, 356), // ROUTE_209_GATE_TO_HEARTHOME_CITY: HEARTHOME_CITY, ROUTE_209
        [111] = (86, 367), // ROUTE_212_GATE_TO_HEARTHOME_CITY: HEARTHOME_CITY, ROUTE_212_NORTH
        [125] = (120, 509), // PASTORIA_CITY_OBSERVATORY_GATE_1F: PASTORIA_CITY, GREAT_MARSH_6
        [149] = (132, 382), // ROUTE_215_GATE_TO_VEILSTONE_CITY: VEILSTONE_CITY, ROUTE_215
        [193] = (188, 400), // ROUTE_225_GATE_TO_FIGHT_AREA: FIGHT_AREA, ROUTE_225
        [351] = (350, 350), // ROUTE_206_CYCLING_ROAD_SOUTH_GATE: ROUTE_206, ROUTE_206
        [374] = (373, 120), // ROUTE_213_GATE_TO_PASTORIA_CITY: ROUTE_213, PASTORIA_CITY
        [381] = (132, 380), // ROUTE_214_GATE_TO_VEILSTONE_CITY: VEILSTONE_CITY, ROUTE_214
        [389] = (3, 388), // ROUTE_218_GATE_TO_JUBILIFE_CITY: JUBILIFE_CITY, ROUTE_218
        [390] = (33, 388), // ROUTE_218_GATE_TO_CANALAVE_CITY: CANALAVE_CITY, ROUTE_218
        [393] = (392, 251), // PAL_PARK_LOBBY: ROUTE_221, PAL_PARK
        [398] = (395, 150), // ROUTE_222_GATE_TO_SUNYSHORE_CITY: ROUTE_222, SUNYSHORE_CITY
        [501] = (469, 406), // ROUTE_228_GATE_TO_ROUTE_226: ROUTE_226, ROUTE_228
        [560] = (559, 188), // BATTLE_FRONTIER_GATE_TO_FIGHT_AREA: BATTLE_FRONTIER, FIGHT_AREA
    };

    // Eterna Forest, Ravaged Path, Oreburgh Gate, Wayward Cave, the Pokémon Mansion, and every
    // room of Mt. Coronet and Victory Road, which are each one cave (D1).
    private static readonly HashSet<uint> WaysThatSayWhere = new()
    {
        203, 254, 258, 284, 368,
        207, 208, 209, 212, 213, 214, 215, 216, 217, 218, 219,
        244, 245, 246, 247, 248, 249, 250,
    };

    // The destinations no connection names.
    private static readonly Dictionary<uint, PlaceNameId> Destinations = new()
    {
        [33] = PlaceNameId.CanalaveCity, // CANALAVE_CITY
        [86] = PlaceNameId.HearthomeCity, // HEARTHOME_CITY
        [132] = PlaceNameId.VeilstoneCity, // VEILSTONE_CITY
        [210] = PlaceNameId.MountCoronetNorthSlope, // MT_CORONET_OUTSIDE_NORTH
        [211] = PlaceNameId.MountCoronetSouthSlope, // MT_CORONET_OUTSIDE_SOUTH
        [220] = PlaceNameId.SpearPillar, // SPEAR_PILLAR
        [221] = PlaceNameId.SpearPillar, // SPEAR_PILLAR_DISTORTED
        [251] = PlaceNameId.PalPark, // PAL_PARK
        [253] = PlaceNameId.AmitySquare, // AMITY_SQUARE
        [287] = PlaceNameId.TrophyGarden, // TROPHY_GARDEN
        [354] = PlaceNameId.Route208, // ROUTE_208
        [388] = PlaceNameId.Route218, // ROUTE_218
        [509] = PlaceNameId.GreatMarsh, // GREAT_MARSH_6
        [559] = PlaceNameId.BattleFrontier, // BATTLE_FRONTIER
    };

    /// <summary>Each gate with a map on each of its two sides.</summary>
    public static IEnumerable<(uint Gate, uint One, uint Other)> All =>
        Gates.Select(gate => (gate.Key, gate.Value.One, gate.Value.Other));
    /// <summary>Whether the door from `from` to `to` is one that has to say where it leads.</summary>
    public static bool SaysWhere(uint from, uint to) => Said(from, to) is not null;

    /// <summary>The name of a door that says where it leads, from `from` to `to`; null when it doesn't.</summary>
    public static DoorName? Between(uint from, uint to)
    {
        if (Said(from, to) is not { } said || DestinationOf(said.Map) is not { } destination)
        {
            return null;
        }

        return said.IntoGate ? DoorName.Gate(destination) : DoorName.Exit(destination);
    }

    // The map the door says, and whether it says it from outside a gate.
    private static (uint Map, bool IntoGate)? Said(uint from, uint to)
    {
        if (Gates.TryGetValue(to, out var gate) && (from == gate.One || from == gate.Other))
        {
            return (from == gate.One ? gate.Other : gate.One, true);
        }

        var leavesGate = Gates.TryGetValue(from, out var here) && (to == here.One || to == here.Other);
        var leavesCave = WaysThatSayWhere.Contains(from) && MapKinds.Of(to).Kind == MapKind.Outdoors;
        return leavesGate || leavesCave ? (to, false) : null;
    }

    private static PlaceNameId? DestinationOf(uint map) =>
        Destinations.TryGetValue(map, out var name) ? name : ConnectionNames.Of(map);
}
