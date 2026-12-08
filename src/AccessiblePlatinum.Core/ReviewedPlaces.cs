using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The places whose names were reviewed one by one (plan core/st-19, D2): what a door leads to
/// seen from outside, the rooms on the same floor, and the doors that say where they lead. A
/// map is named by its number, as in pret/pokeplatinum's generated/map_headers.txt (commit 79f40c4).
/// </summary>
public static class ReviewedPlaces
{
    private const uint JubilifeCity = 3;
    private const uint PoketchCompany1F = 8;
    private const uint JubilifeTv1F = 11;
    private const uint JubilifeTvGallery = 15;
    private const uint JubilifeTvGlobalRankingRoom = 16;
    private const uint JubilifeTvGroupRankingRoom = 17;
    private const uint JubilifeCitySouthHouse1F = 19;
    private const uint JubilifeCityCondominiums1F = 24;
    private const uint GlobalTerminal1F = 28;
    private const uint TrainersSchool = 29;
    private const uint JubilifeCitySouthwestHouse1F = 30;
    private const uint OreburghCity = 45;
    private const uint EternaForest = 203;
    private const uint RavagedPath = 254;
    private const uint FloaromaMeadow = 256;
    private const uint OreburghGate1F = 258;
    private const uint FullmoonIslandForest = 261;
    private const uint SendoffSpring = 267;
    private const uint LakeVerityLowWater = 311;
    private const uint LakeVerity = 312;
    private const uint VerityCavern = 313;
    private const uint LakeValorDrained = 314;
    private const uint LakeValor = 315;
    private const uint LakeAcuityLowWater = 317;
    private const uint LakeAcuity = 318;
    private const uint NewmoonIslandForest = 321;
    private const uint Route203 = 344;
    private const uint Route204South = 345;
    private const uint Route204North = 346;
    private const uint Route218 = 388;
    private const uint Route218GateToJubilifeCity = 389;
    private const uint TwinleafTownRivalHouse1F = 412;
    private const uint TwinleafTownPlayerHouse1F = 414;
    private const uint TwinleafTownNortheastHouse = 416;
    private const uint TwinleafTownSouthwestHouse = 417;
    private const uint SandgemTownPokemonResearchLab = 422;
    private const uint SandgemTownCounterpartHouse1F = 423;
    private const uint SandgemTownHouse = 425;
    private const uint UnionRoom = 466;

    // Seen from outside: the map the door leads to.
    private static readonly Dictionary<uint, PlaceNameId> Destinations = new()
    {
        [TwinleafTownPlayerHouse1F] = PlaceNameId.YourHouse,
        [TwinleafTownRivalHouse1F] = PlaceNameId.RivalsHouse,
        [TwinleafTownNortheastHouse] = PlaceNameId.House,
        [TwinleafTownSouthwestHouse] = PlaceNameId.House,
        [SandgemTownPokemonResearchLab] = PlaceNameId.PokemonResearchLab,
        [SandgemTownCounterpartHouse1F] = PlaceNameId.AssistantsHouse,
        [SandgemTownHouse] = PlaceNameId.House,
        [JubilifeCityCondominiums1F] = PlaceNameId.JubilifeCondominiums,
        [GlobalTerminal1F] = PlaceNameId.GlobalTerminal,
        [JubilifeTv1F] = PlaceNameId.JubilifeTv,
        [JubilifeCitySouthHouse1F] = PlaceNameId.House,
        [JubilifeCitySouthwestHouse1F] = PlaceNameId.House,
        [PoketchCompany1F] = PlaceNameId.PoketchCompany,
        [TrainersSchool] = PlaceNameId.TrainersSchool,
        [LakeVerity] = PlaceNameId.LakeVerity,
        [LakeVerityLowWater] = PlaceNameId.LakeVerity,
        [VerityCavern] = PlaceNameId.VerityCavern,
        [RavagedPath] = PlaceNameId.RavagedPath,
        [OreburghGate1F] = PlaceNameId.OreburghGate,
        [EternaForest] = PlaceNameId.EternaForest,
        [FloaromaMeadow] = PlaceNameId.FloaromaMeadow,
        [LakeValor] = PlaceNameId.LakeValor,
        [LakeValorDrained] = PlaceNameId.LakeValor,
        [LakeAcuity] = PlaceNameId.LakeAcuity,
        [LakeAcuityLowWater] = PlaceNameId.LakeAcuity,
        [FullmoonIslandForest] = PlaceNameId.FullmoonIsland,
        [NewmoonIslandForest] = PlaceNameId.NewmoonIsland,
        [SendoffSpring] = PlaceNameId.SendoffSpring,
    };

    // A room on the same floor: its name, and the way back from it.
    private static readonly Dictionary<uint, (PlaceNameId Name, PlaceNameId WayBack)> Rooms = new()
    {
        [JubilifeTvGallery] = (PlaceNameId.Gallery, PlaceNameId.ExitToJubilifeTv),
        [JubilifeTvGroupRankingRoom] = (PlaceNameId.GroupRankingRoom, PlaceNameId.ExitToJubilifeTv),
        [JubilifeTvGlobalRankingRoom] = (PlaceNameId.GlobalRankingRoom, PlaceNameId.ExitToJubilifeTv),
        [UnionRoom] = (PlaceNameId.UnionRoom, PlaceNameId.ExitToThePokemonCenter),
    };

    // The doors that say where they lead: from one map to the other.
    private static readonly Dictionary<(uint From, uint To), PlaceNameId> Pairs = new()
    {
        [(JubilifeCity, Route218GateToJubilifeCity)] = PlaceNameId.GateToRoute218,
        [(Route218, Route218GateToJubilifeCity)] = PlaceNameId.GateToJubilifeCity,
        [(Route218GateToJubilifeCity, Route218)] = PlaceNameId.ExitToRoute218,
        [(Route218GateToJubilifeCity, JubilifeCity)] = PlaceNameId.ExitToJubilifeCity,
        [(OreburghGate1F, Route203)] = PlaceNameId.ExitToRoute203,
        [(OreburghGate1F, OreburghCity)] = PlaceNameId.ExitToOreburghCity,
        [(RavagedPath, Route204North)] = PlaceNameId.ExitToRoute204North,
        [(RavagedPath, Route204South)] = PlaceNameId.ExitToRoute204South,
    };

    /// <summary>The reviewed name of what a door leads to, seen from outside; null when it has none.</summary>
    public static PlaceNameId? Of(uint destination) => Destinations.TryGetValue(destination, out var name) ? name : null;

    /// <summary>The name of a door that says where it leads, from `from` to `to`; null when it doesn't.</summary>
    public static PlaceNameId? Between(uint from, uint to) => Pairs.TryGetValue((from, to), out var name) ? name : null;

    /// <summary>The name of a room on the same floor as the door that leads to it; null when the map isn't one.</summary>
    public static PlaceNameId? Room(uint map) => Rooms.TryGetValue(map, out var room) ? room.Name : null;

    /// <summary>The way back from a room on the same floor; null when the map isn't one.</summary>
    public static PlaceNameId? WayBackFrom(uint map) => Rooms.TryGetValue(map, out var room) ? room.WayBack : null;
}
