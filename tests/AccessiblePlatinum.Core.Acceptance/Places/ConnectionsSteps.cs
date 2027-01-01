using System;
using System.Collections.Generic;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// Where the player stands among the connections of the outdoors (ST-25). The tiles are
/// written by hand from the plan's table, not taken from the core's, so a wrong table can't
/// pass (plan core/st-25, section 5).
/// </summary>
[Binding]
public sealed class ConnectionsSteps
{
    // The maps the scenarios name, by their name in pret/pokeplatinum and their number; those
    // without doors aren't in GameDoors.
    private static readonly Dictionary<string, (string Map, int Number)> Maps = new()
    {
        ["Twinleaf Town"] = ("TWINLEAF_TOWN", 411),
        ["Sandgem Town"] = ("SANDGEM_TOWN", 418),
        ["Celestic Town"] = ("CELESTIC_TOWN", 442),
        ["Jubilife City"] = ("JUBILIFE_CITY", 3),
        ["Eterna City"] = ("ETERNA_CITY", 65),
        ["Route 201"] = ("ROUTE_201", 342),
        ["Route 202"] = ("ROUTE_202", 343),
        ["the south of Route 204"] = ("ROUTE_204_SOUTH", 345),
        ["the south of Route 205"] = ("ROUTE_205_SOUTH", 347),
        ["the north of Route 205"] = ("ROUTE_205_NORTH", 349),
        ["the south of Route 210"] = ("ROUTE_210_SOUTH", 362),
        ["the north of Route 210"] = ("ROUTE_210_NORTH", 363),
        ["the west of Route 211"] = ("ROUTE_211_WEST", 365),
        ["the east of Route 211"] = ("ROUTE_211_EAST", 366),
        ["the north of Route 212"] = ("ROUTE_212_NORTH", 367),
        ["the south of Route 212"] = ("ROUTE_212_SOUTH", 371),
        ["Route 214"] = ("ROUTE_214", 380),
        ["Route 216"] = ("ROUTE_216", 383),
        ["Route 217"] = ("ROUTE_217", 385),
        ["Route 219"] = ("ROUTE_219", 391),
        ["Route 224"] = ("ROUTE_224", 399),
        ["Verity Lakefront"] = ("VERITY_LAKEFRONT", 334),
        ["the outside of Eterna Forest"] = ("ETERNA_FOREST_OUTSIDE", 202),
    };

    // One tile before an access, on the map's side: a step that way crosses it. Keyed by the map, the other
    // map and the access's number among those to it.
    private static readonly Dictionary<string, (int X, int Z, int Dx, int Dz)> Edges = new()
    {
        ["Twinleaf Town/Route 201/1"] = (111, 864, 0, -1),
        ["Route 202/Jubilife City/1"] = (173, 800, 0, -1),
        ["Jubilife City/the south of Route 204/1"] = (173, 736, 0, -1),
        ["Jubilife City/the south of Route 204/2"] = (182, 736, 0, -1),
        ["Route 201/Verity Lakefront/1"] = (96, 846, -1, 0),
        ["Route 201/Verity Lakefront/2"] = (96, 850, -1, 0),
        ["Route 201/Verity Lakefront/3"] = (96, 853, -1, 0),
        ["the north of Route 212/the south of Route 212/1"] = (458, 831, 0, 1),
        ["the south of Route 212/the north of Route 212/1"] = (458, 832, 0, -1),
        ["the south of Route 210/the north of Route 210/1"] = (564, 544, 0, -1),
        ["Eterna City/the north of Route 205/1"] = (288, 530, -1, 0),
        ["Eterna City/the west of Route 211/1"] = (351, 533, 1, 0),
        ["Celestic Town/the east of Route 211/1"] = (448, 528, -1, 0),
        ["Route 219/Sandgem Town/1"] = (182, 864, 0, -1),
        ["Route 216/Route 217/1"] = (304, 384, 0, -1),
        ["the south of Route 205/the outside of Eterna Forest/1"] = (214, 576, 0, -1),
    };

    // Near each hidden path, on the map it opens from.
    private static readonly Dictionary<string, (int X, int Z)> NearHiddenPaths = new()
    {
        ["Route 214"] = (737, 706),
        ["Route 224"] = (911, 481),
    };

    // The cell that tells each hidden path open, and its land then (plan core/st-25, section 1).
    private static readonly Dictionary<string, (int CellX, int CellZ, int Land)> HiddenPaths = new()
    {
        ["Spring Path"] = (23, 22, 161),
        ["Seabreak Path"] = (28, 15, 119),
    };

    private static readonly Dictionary<string, int> Ordinals = new() { ["first"] = 1, ["second"] = 2, ["third"] = 3 };

    private readonly PlacesGame _places;
    private string _area = string.Empty;
    private string _other = string.Empty;

    public ConnectionsSteps(PlacesGame places)
    {
        _places = places;
    }

    [Given(@"^the player is (?:in|on) (.+), at the edge with ([^,]+)$")]
    public void GivenThePlayerIsAtTheEdge(string area, string other) => GivenThePlayerIsAtTheAccess(area, other, string.Empty);

    [Given(@"^the player is (?:in|on) (.+), at the edge with (.+), in the (first|second|third) access$")]
    public void GivenThePlayerIsAtTheAccess(string area, string other, string access)
    {
        _area = area;
        _other = other;
        var (x, z, _, _) = Edge(area, other, access);
        Show(area, x, z);
    }

    [Given(@"^the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house$")]
    public void GivenThePlayerIsAwayFromTheNortheastHouse()
    {
        _area = "Twinleaf Town";
        Show(_area, 116 - 4, 875 - 5);
    }

    [Given(@"^the player is on (Route 214|Route 224), and the game hasn't opened (?:Spring Path|Seabreak Path)$")]
    public void GivenThePlayerIsNearAHiddenPath(string area)
    {
        _area = area;
        Show(area, NearHiddenPaths[area].X, NearHiddenPaths[area].Z);
    }

    [When(@"^the game opens (Spring Path|Seabreak Path)$")]
    public void WhenTheGameOpens(string path)
    {
        var (cellX, cellZ, land) = HiddenPaths[path];
        _places.SetLand(cellX, cellZ, land);
    }

    [When(@"^the player crosses to (.+)$")]
    public void WhenThePlayerCrosses(string other)
    {
        var (_, _, dx, dz) = Edge(_area, other, string.Empty);
        _area = other;
        var (number, doors) = Map(other);
        _places.Cross(number, doors, dx, dz);
    }

    [When(@"^the player walks to the (first|second|third) access$")]
    public void WhenThePlayerWalksToTheAccess(string access)
    {
        var (x, z, _, _) = Edge(_area, _other, access);
        _places.StandAt(x, z);
    }

    // Straight between the player and the access they stand before: 3 steps up.
    [Given("a person stands between the player and Route 201")]
    public void GivenAPersonStandsBetween() => _places.PlacePerson(_places.X, _places.Z - 3);

    private static (int X, int Z, int Dx, int Dz) Edge(string area, string other, string access) =>
        Edges[$"{area}/{other}/{(string.IsNullOrEmpty(access) ? 1 : Ordinals[access])}"];

    private static (int Number, IReadOnlyList<GameDoor> Doors) Map(string area)
    {
        var (name, number) = Maps[area];
        return GameDoors.Maps.TryGetValue(name, out var map)
            ? (map.Number, map.Doors)
            : (number, Array.Empty<GameDoor>());
    }

    private void Show(string area, int x, int z)
    {
        var (number, doors) = Map(area);
        _places.Show(number, doors, x, z);
    }
}
