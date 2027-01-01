using System.Collections.Generic;
using static AccessiblePlatinum.Core.OutdoorMaps;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The name of each map a connection leads to, as the game names it (plan core/st-25, D2): the
/// name of the next map isn't on screen, so the ROM can't give it.
/// </summary>
public static class ConnectionNames
{
    private static readonly Dictionary<uint, PlaceNameId> Names = new()
    {
        [JubilifeCity] = PlaceNameId.JubilifeCity,
        [OreburghCity] = PlaceNameId.OreburghCity,
        [EternaCity] = PlaceNameId.EternaCity,
        [PastoriaCity] = PlaceNameId.PastoriaCity,
        [SunyshoreCity] = PlaceNameId.SunyshoreCity,
        [SnowpointCity] = PlaceNameId.SnowpointCity,
        [PokemonLeague] = PlaceNameId.PokemonLeague,
        [FightArea] = PlaceNameId.FightArea,
        [ValleyWindworksOutside] = PlaceNameId.ValleyWindworks,
        [EternaForestOutside] = PlaceNameId.OutsideEternaForest,
        [FuegoIronworksOutside] = PlaceNameId.FuegoIronworks,
        [StarkMountainOutside] = PlaceNameId.StarkMountain,
        [FlowerParadise] = PlaceNameId.FlowerParadise,
        [VerityLakefront] = PlaceNameId.VerityLakefront,
        [ValorLakefront] = PlaceNameId.ValorLakefront,
        [AcuityLakefront] = PlaceNameId.AcuityLakefront,
        [SpringPath] = PlaceNameId.SpringPath,
        [Route201] = PlaceNameId.Route201,
        [Route202] = PlaceNameId.Route202,
        [Route203] = PlaceNameId.Route203,
        [Route204South] = PlaceNameId.Route204South,
        [Route204North] = PlaceNameId.Route204North,
        [Route205South] = PlaceNameId.Route205South,
        [Route205North] = PlaceNameId.Route205North,
        [Route206] = PlaceNameId.Route206,
        [Route207] = PlaceNameId.Route207,
        [Route209] = PlaceNameId.Route209,
        [Route210South] = PlaceNameId.Route210South,
        [Route210North] = PlaceNameId.Route210North,
        [Route211West] = PlaceNameId.Route211West,
        [Route211East] = PlaceNameId.Route211East,
        [Route212North] = PlaceNameId.Route212North,
        [Route212South] = PlaceNameId.Route212South,
        [Route213] = PlaceNameId.Route213,
        [Route214] = PlaceNameId.Route214,
        [Route215] = PlaceNameId.Route215,
        [Route216] = PlaceNameId.Route216,
        [Route217] = PlaceNameId.Route217,
        [Route219] = PlaceNameId.Route219,
        [Route220] = PlaceNameId.Route220,
        [Route221] = PlaceNameId.Route221,
        [Route222] = PlaceNameId.Route222,
        [Route223] = PlaceNameId.Route223,
        [Route224] = PlaceNameId.Route224,
        [Route225] = PlaceNameId.Route225,
        [Route226] = PlaceNameId.Route226,
        [Route227] = PlaceNameId.Route227,
        [Route228] = PlaceNameId.Route228,
        [Route229] = PlaceNameId.Route229,
        [Route230] = PlaceNameId.Route230,
        [TwinleafTown] = PlaceNameId.TwinleafTown,
        [SandgemTown] = PlaceNameId.SandgemTown,
        [FloaromaTown] = PlaceNameId.FloaromaTown,
        [SolaceonTown] = PlaceNameId.SolaceonTown,
        [CelesticTown] = PlaceNameId.CelesticTown,
        [SurvivalArea] = PlaceNameId.SurvivalArea,
        [ResortArea] = PlaceNameId.ResortArea,
        [SeabreakPath] = PlaceNameId.SeabreakPath,
    };

    /// <summary>The name of the map; null for a map no connection leads to.</summary>
    public static PlaceNameId? Of(uint map) => Names.TryGetValue(map, out var name) ? name : null;
}
