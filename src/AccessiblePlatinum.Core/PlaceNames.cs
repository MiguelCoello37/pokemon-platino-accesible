using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The reviewed names of the places, and the text of every place's name, one table per
/// language (plan core/st-19, D2). A map is named by its number, as in
/// pret/pokeplatinum's generated/map_headers.txt (commit 79f40c4); the names on signs
/// and of areas are worded as the Spanish and the English games do.
/// </summary>
public static class PlaceNames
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

    private static readonly Dictionary<string, Dictionary<PlaceNameId, string>> Tables = new()
    {
        ["en"] = new()
        {
            [PlaceNameId.PokemonCenter] = "Pokémon Center",
            [PlaceNameId.PokeMart] = "Poké Mart",
            [PlaceNameId.Building] = "Building",
            [PlaceNameId.Cave] = "Cave",
            [PlaceNameId.Exit] = "Exit",
            [PlaceNameId.StairsUp] = "Stairs up",
            [PlaceNameId.StairsDown] = "Stairs down",
            [PlaceNameId.Lift] = "Lift",
            [PlaceNameId.Door] = "Door",
            [PlaceNameId.Passage] = "Passage",
            [PlaceNameId.House] = "House",
            [PlaceNameId.YourHouse] = "Your house",
            [PlaceNameId.RivalsHouse] = "{0}'s house",
            [PlaceNameId.AssistantsHouse] = "The assistant's house",
            [PlaceNameId.DawnsHouse] = "Dawn's house",
            [PlaceNameId.LucasHouse] = "Lucas's house",
            [PlaceNameId.PokemonResearchLab] = "Pokémon Research Lab",
            [PlaceNameId.JubilifeCondominiums] = "Jubilife Condominiums",
            [PlaceNameId.PoketchCompany] = "Pokétch Co.",
            [PlaceNameId.TrainersSchool] = "Trainers' School",
            [PlaceNameId.JubilifeTv] = "Jubilife TV",
            [PlaceNameId.GlobalTerminal] = "Global Terminal",
            [PlaceNameId.LakeVerity] = "Lake Verity",
            [PlaceNameId.VerityCavern] = "Verity Cavern",
            [PlaceNameId.RavagedPath] = "Ravaged Path",
            [PlaceNameId.OreburghGate] = "Oreburgh Gate",
            [PlaceNameId.EternaForest] = "Eterna Forest",
            [PlaceNameId.FloaromaMeadow] = "Floaroma Meadow",
            [PlaceNameId.LakeValor] = "Lake Valor",
            [PlaceNameId.LakeAcuity] = "Lake Acuity",
            [PlaceNameId.FullmoonIsland] = "Fullmoon Island",
            [PlaceNameId.NewmoonIsland] = "Newmoon Island",
            [PlaceNameId.SendoffSpring] = "Sendoff Spring",
            [PlaceNameId.Gallery] = "Gallery",
            [PlaceNameId.GroupRankingRoom] = "Group Ranking Room",
            [PlaceNameId.GlobalRankingRoom] = "Global Ranking Room",
            [PlaceNameId.UnionRoom] = "Union Room",
            [PlaceNameId.ExitToJubilifeTv] = "Exit to Jubilife TV",
            [PlaceNameId.ExitToThePokemonCenter] = "Exit to the Pokémon Center",
            [PlaceNameId.GateToRoute218] = "Gate to Route 218",
            [PlaceNameId.GateToJubilifeCity] = "Gate to Jubilife City",
            [PlaceNameId.ExitToRoute218] = "Exit to Route 218",
            [PlaceNameId.ExitToJubilifeCity] = "Exit to Jubilife City",
            [PlaceNameId.ExitToRoute203] = "Exit to Route 203",
            [PlaceNameId.ExitToOreburghCity] = "Exit to Oreburgh City",
            [PlaceNameId.ExitToRoute204North] = "Exit to Route 204 north",
            [PlaceNameId.ExitToRoute204South] = "Exit to Route 204 south",
        },
        ["es"] = new()
        {
            [PlaceNameId.PokemonCenter] = "Centro Pokémon",
            [PlaceNameId.PokeMart] = "Tienda Pokémon",
            [PlaceNameId.Building] = "Edificio",
            [PlaceNameId.Cave] = "Cueva",
            [PlaceNameId.Exit] = "Salida",
            [PlaceNameId.StairsUp] = "Escaleras de subida",
            [PlaceNameId.StairsDown] = "Escaleras de bajada",
            [PlaceNameId.Lift] = "Ascensor",
            [PlaceNameId.Door] = "Puerta",
            [PlaceNameId.Passage] = "Paso",
            [PlaceNameId.House] = "Casa",
            [PlaceNameId.YourHouse] = "Tu casa",
            [PlaceNameId.RivalsHouse] = "Casa de {0}",
            [PlaceNameId.AssistantsHouse] = "Casa de la ayudante",
            [PlaceNameId.DawnsHouse] = "Casa de Maya",
            [PlaceNameId.LucasHouse] = "Casa de León",
            [PlaceNameId.PokemonResearchLab] = "Laboratorio Pokémon",
            [PlaceNameId.JubilifeCondominiums] = "Edificio Jubileo",
            [PlaceNameId.PoketchCompany] = "Poké-reloj S.A.",
            [PlaceNameId.TrainersSchool] = "Dojo Pokémon",
            [PlaceNameId.JubilifeTv] = "Jubileo TV",
            [PlaceNameId.GlobalTerminal] = "Terminal Global",
            [PlaceNameId.LakeVerity] = "Lago Veraz",
            [PlaceNameId.VerityCavern] = "Caverna Veraz",
            [PlaceNameId.RavagedPath] = "Senda Desolada",
            [PlaceNameId.OreburghGate] = "Puerta Pirita",
            [PlaceNameId.EternaForest] = "Bosque Vetusto",
            [PlaceNameId.FloaromaMeadow] = "Prado Aromaflor",
            [PlaceNameId.LakeValor] = "Lago Valor",
            [PlaceNameId.LakeAcuity] = "Lago Agudeza",
            [PlaceNameId.FullmoonIsland] = "Isla Plenilunio",
            [PlaceNameId.NewmoonIsland] = "Isla Lunanueva",
            [PlaceNameId.SendoffSpring] = "Fuente Despedida",
            [PlaceNameId.Gallery] = "Galería",
            [PlaceNameId.GroupRankingRoom] = "Sala de Clasificación de Grupo",
            [PlaceNameId.GlobalRankingRoom] = "Sala de Clasificación Global",
            [PlaceNameId.UnionRoom] = "Sala Unión",
            [PlaceNameId.ExitToJubilifeTv] = "Salida a Jubileo TV",
            [PlaceNameId.ExitToThePokemonCenter] = "Salida al Centro Pokémon",
            [PlaceNameId.GateToRoute218] = "Caseta a la ruta 218",
            [PlaceNameId.GateToJubilifeCity] = "Caseta a Ciudad Jubileo",
            [PlaceNameId.ExitToRoute218] = "Salida a la ruta 218",
            [PlaceNameId.ExitToJubilifeCity] = "Salida a Ciudad Jubileo",
            [PlaceNameId.ExitToRoute203] = "Salida a la ruta 203",
            [PlaceNameId.ExitToOreburghCity] = "Salida a Ciudad Pirita",
            [PlaceNameId.ExitToRoute204North] = "Salida a la ruta 204 norte",
            [PlaceNameId.ExitToRoute204South] = "Salida a la ruta 204 sur",
        },
    };

    /// <summary>The text of a place's name, with its arguments in place; a language without translation gets English.</summary>
    public static string Text(PlaceNameId name, string languageCode, params object[] arguments) =>
        Translations.Text(Tables, name, languageCode, arguments);

    /// <summary>The reviewed name of what a door leads to, seen from outside; null when it has none.</summary>
    public static PlaceNameId? Of(uint destination) => Destinations.TryGetValue(destination, out var name) ? name : null;

    /// <summary>The name of a door that says where it leads, from `from` to `to`; null when it doesn't.</summary>
    public static PlaceNameId? Between(uint from, uint to) => Pairs.TryGetValue((from, to), out var name) ? name : null;

    /// <summary>The name of a room on the same floor as the door that leads to it; null when the map isn't one.</summary>
    public static PlaceNameId? Room(uint map) => Rooms.TryGetValue(map, out var room) ? room.Name : null;

    /// <summary>The way back from a room on the same floor; null when the map isn't one.</summary>
    public static PlaceNameId? WayBackFrom(uint map) => Rooms.TryGetValue(map, out var room) ? room.WayBack : null;
}
