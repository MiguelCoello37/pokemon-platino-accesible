using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PlacesSteps
{
    // Where the player stands on the maps a scenario makes up; the doors are placed around it.
    private const int MadeUpX = 170;
    private const int MadeUpZ = 860;

    // A building of a made-up map, and where its door is: "a Poké Mart 5 steps up", "a house 5 steps right and 5 steps up".
    private const string Building = @"a (?:Pokémon Center|Poké Mart|house) " + Where;
    internal const string Where = @"\d+ steps? (?:up|down|left|right)(?: and \d+ steps? (?:up|down))?";

    // The steps a place is said with, in the player's Spanish game.
    private const string StepsPattern = @"(?:, \d+ a la (?:izquierda|derecha))?(?:, \d+ (?:arriba|abajo))?|, aquí";

    // Where the player stands on a real map when a scenario doesn't say: away from every door.
    private static readonly Dictionary<string, (int X, int Z)> AnywhereOn = new()
    {
        ["VICTORY_ROAD_1F"] = (20, 40),
        ["JUBILIFE_CITY"] = (150, 760),
    };

    // The places a scenario names on a real map: the map, and the door the player is told about.
    private static readonly Dictionary<string, (string Map, int X, int Z)> Ways = new()
    {
        ["Twinleaf Town/the player's house"] = ("TWINLEAF_TOWN", 116, 885),
        ["Twinleaf Town/the rival's house"] = ("TWINLEAF_TOWN", 105, 875),
        ["Twinleaf Town/the northeast house"] = ("TWINLEAF_TOWN", 116, 875),
        ["Twinleaf Town/the southwest house"] = ("TWINLEAF_TOWN", 106, 885),
        ["Oreburgh City/the Pokémon Center"] = ("OREBURGH_CITY", 303, 756),
        ["Oreburgh City/the Poké Mart"] = ("OREBURGH_CITY", 285, 746),
        ["Oreburgh City/the museum"] = ("OREBURGH_CITY", 305, 747),
        ["Oreburgh City/Oreburgh Mine"] = ("OREBURGH_CITY", 302, 795),
        ["Oreburgh City/the gym"] = ("OREBURGH_CITY", 282, 756),
        ["Oreburgh City/an anonymous house"] = ("OREBURGH_CITY", 271, 746),
        ["Hearthome City/the gate to Route 208"] = ("HEARTHOME_CITY", 454, 727),
        ["Route 208/the gate to Hearthome City"] = ("ROUTE_208", 447, 727),
        ["the gate to Route 208/the way to the route"] = ("ROUTE_208_GATE_TO_HEARTHOME_CITY", 1, 7),
        ["the gate to Route 208/the way to the city"] = ("ROUTE_208_GATE_TO_HEARTHOME_CITY", 10, 7),
        ["the south room of Mt. Coronet/the way to Route 207"] = ("MT_CORONET_1F_SOUTH", 4, 8),
        ["the south room of Mt. Coronet/the way to Route 208"] = ("MT_CORONET_1F_SOUTH", 27, 20),
        ["Sandgem Town/the assistant's house"] = ("SANDGEM_TOWN", 176, 854),
        ["the south of Route 205/Eterna Forest"] = ("ROUTE_205_SOUTH", 207, 581),
        ["the ground floor of the Pokétch Company/the west exit"] = ("POKETCH_CO_1F", 3, 12),
        ["the ground floor of the Pokétch Company/the east exit"] = ("POKETCH_CO_1F", 16, 12),
        ["the south gate of Cycling Road/the exit on the north side"] = ("ROUTE_206_CYCLING_ROAD_SOUTH_GATE", 7, 2),
        ["Wayward Cave/the west exit"] = ("WAYWARD_CAVE_1F", 30, 55),
        ["Route 206/the west entrance of Wayward Cave"] = ("ROUTE_206", 299, 611),
        ["Floaroma Town/the north entrance of the meadow"] = ("FLOAROMA_TOWN", 180, 612),
        ["the ground floor of the player's house/the door to the street"] = ("TWINLEAF_TOWN_PLAYER_HOUSE_1F", 6, 10),
        ["the ground floor of the player's house/the stairs"] = ("TWINLEAF_TOWN_PLAYER_HOUSE_1F", 10, 3),
        ["the top floor of the player's house/the stairs"] = ("TWINLEAF_TOWN_PLAYER_HOUSE_2F", 8, 4),
        ["the ground floor of the TV station/the lift"] = ("JUBILIFE_TV_1F", 18, 3),
        ["the ground floor of a two-floor house in Oreburgh City/the stairs"] = ("OREBURGH_CITY_NORTHWEST_HOUSE_1F", 15, 3),
        ["the second floor of the TV station/the door to the gallery"] = ("JUBILIFE_TV_2F", 3, 2),
        ["the gallery of the TV station/the way back"] = ("JUBILIFE_TV_2F_GALLERY", 3, 13),
        ["the top floor of Sandgem's Pokémon Center/the door to the Union Room"] = ("SANDGEM_TOWN_POKECENTER_2F", 8, 2),
        ["the top floor of Oreburgh's Pokémon Center/the door to the Union Room"] = ("OREBURGH_CITY_POKECENTER_2F", 8, 2),
        ["the Union Room/the way back"] = ("UNION_ROOM", 8, 14),
        ["the lift of the TV station/the way out"] = ("JUBILIFE_TV_ELEVATOR", 3, 6),
        ["the hall of the Old Chateau/the door to the dining area"] = ("OLD_CHATEAU", 9, 5),
        ["the dining area of the Old Chateau/the way back"] = ("OLD_CHATEAU_DINING_AREA", 19, 11),
        ["Lake Verity/the way to the lakefront"] = ("LAKE_VERITY", 46, 54),
        ["Eterna Forest/the way to the south"] = ("ETERNA_FOREST", 28, 86),
        ["the ground floor of Oreburgh Gate/the stairs"] = ("OREBURGH_GATE_1F", 20, 5),
        ["the basement of Oreburgh Gate/the stairs"] = ("OREBURGH_GATE_B1F", 48, 4),
        ["the tunnel room of Mt. Coronet/the way to the north room"] = ("MT_CORONET_1F_TUNNEL_ROOM", 16, 13),
        ["the ground floor of Oreburgh Gate/the way to Route 203"] = ("OREBURGH_GATE_1F", 4, 22),
        ["the ground floor of Oreburgh Gate/the way to Oreburgh City"] = ("OREBURGH_GATE_1F", 27, 22),
        ["Ravaged Path/the way to Route 204's north"] = ("RAVAGED_PATH", 28, 44),
        ["Ravaged Path/the way to Route 204's south"] = ("RAVAGED_PATH", 19, 50),
        ["Jubilife City/the gate to Route 218"] = ("JUBILIFE_CITY", 128, 759),
        ["Route 218/the gate to Jubilife City"] = ("ROUTE_218", 121, 759),
        ["the gate to Route 218/the way to the route"] = ("ROUTE_218_GATE_TO_JUBILIFE_CITY", 1, 7),
        ["the gate to Route 218/the way to the city"] = ("ROUTE_218_GATE_TO_JUBILIFE_CITY", 10, 7),
    };

    private static readonly Dictionary<string, string> MapsByName = new()
    {
        ["the ground floor of Victory Road"] = "VICTORY_ROAD_1F",
        ["Jubilife City"] = "JUBILIFE_CITY",
    };

    // The maps the made-up scenarios use: towns with no connections, so only the made-up doors are heard;
    // their doors lead to buildings whose names the scenarios hear, such as "Casa".
    private static readonly Dictionary<string, (string Map, Dictionary<string, string> Buildings)> MadeUpTowns = new()
    {
        // Lake Verity has no connections and is within the maps whose people have reviewed names (plan core/st-35, D4).
        ["people"] = ("LAKE_VERITY", new() { ["a Pokémon Center"] = "JUBILIFE_CITY_POKECENTER_1F", ["a Poké Mart"] = "JUBILIFE_CITY_MART", ["a house"] = "JUBILIFE_CITY_SOUTH_HOUSE_1F" }),
        ["first"] = ("CANALAVE_CITY", new() { ["a Pokémon Center"] = "JUBILIFE_CITY_POKECENTER_1F", ["a Poké Mart"] = "JUBILIFE_CITY_MART", ["a house"] = "JUBILIFE_CITY_SOUTH_HOUSE_1F" }),
        ["second"] = ("VEILSTONE_CITY", new() { ["a Pokémon Center"] = "SANDGEM_TOWN_POKECENTER_1F", ["a Poké Mart"] = "SANDGEM_TOWN_MART", ["a house"] = "SANDGEM_TOWN_HOUSE" }),
    };

    // The buildings whose doors the game keeps locked for a while: their map, their own door and where the
    // scripts keep it meanwhile (pret/pokeplatinum, commit 79f40c4, the maps' scripts.s and events.json).
    private static readonly Dictionary<string, (string Map, (int X, int Z) Door, (int X, int Z) Locked)> LockedBuildings = new()
    {
        ["the Valley Windworks"] = ("VALLEY_WINDWORKS_OUTSIDE", (243, 654), (243, 650)),
        ["the inn of Canalave City"] = ("CANALAVE_CITY", (58, 713), (59, 712)),
        ["the battleground of the Survival Area"] = ("SURVIVAL_AREA", (652, 338), (652, 336)),
    };

    private readonly DrawnMap _drawn;
    private (int Index, GameDoor Door) _locked;
    private readonly PlacesGame _places;
    private readonly SaveData _save;
    private readonly FakeSpeech _speech;
    private readonly ToolSession _tool;
    private string _map = string.Empty;
    private ((string Name, int Number) Map, IReadOnlyList<GameDoor> Doors) _firstMap;
    private List<string> _wentThrough = new();

    public PlacesSteps(PlacesGame places, SaveData save, FakeSpeech speech, ToolSession tool, DrawnMap drawn)
    {
        _drawn = drawn;
        _places = places;
        _save = save;
        _speech = speech;
        _tool = tool;
    }

    [Given(@"^the only place of the map is (a Pokémon Center|a house) whose door is (.+)$")]
    public void GivenTheOnlyPlace(string building, string where)
    {
        var (dx, dz) = Offset(where);
        ShowMadeUp("first", new[] { (building, dx, dz) });
    }

    [Given("the map has no places")]
    public void GivenNoPlaces() => ShowMadeUp("first", Array.Empty<(string, int, int)>());

    [Given(@"^the map has (" + Building + "(?:, " + Building + ")* and " + Building + ")$")]
    public void GivenTheMapHas(string list) => ShowMadeUp("first", Buildings(list));

    [Given(@"^the map has a Pokémon Center 2 steps up and a house with (doors 6 steps up and 9 steps up|two doors on the spot 6 steps up)$")]
    public void GivenAHouseWithTwoDoors(string doors)
    {
        var second = doors.StartsWith("doors", StringComparison.Ordinal) ? -9 : -6;
        ShowMadeUp("first", new[] { ("a Pokémon Center", 0, -2), ("a house", 0, -6), ("a house", 0, second) });
    }

    [When(@"^the player goes to a map with (" + Building + " and " + Building + ")$")]
    public void WhenThePlayerGoesToAMapWith(string list)
    {
        var (map, doors) = MadeUp("second", Buildings(list));
        _map = map.Name;
        _places.GoTo(map.Number, doors, MadeUpX, MadeUpZ);
    }

    [When("the player goes back to the first map")]
    public void WhenThePlayerGoesBackToTheFirstMap()
    {
        _map = _firstMap.Map.Name;
        _places.GoTo(_firstMap.Map.Number, _firstMap.Doors, MadeUpX, MadeUpZ);
    }

    // Canalave City keeps a door out of use, where a script can put another door.
    [When("the game moves the door of the Poké Mart onto a door that is out of use")]
    public void WhenTheGameMovesTheMartsDoor()
    {
        Assert.That(_map, Is.EqualTo("CANALAVE_CITY"), "the map whose doors out of use are known");
        var mart = GameDoors.Maps["JUBILIFE_CITY_MART"].Number;
        _places.MoveDoor(_firstMap.Doors.ToList().FindIndex(door => door.Destination == mart), 59, 712);
    }

    // The ground between the player and the door is open, so that G finds a way.
    [Given(@"^the player is (\d+) steps? below the locked door of (the Valley Windworks|the inn of Canalave City|the battleground of the Survival Area)$")]
    public void GivenThePlayerIsBelowALockedDoor(int steps, string building)
    {
        var (map, door, locked) = LockedBuildings[building];
        var doors = GameDoors.Maps[map].Doors;
        var index = doors.ToList().FindIndex(each => (each.X, each.Z) == door);
        _locked = (index, doors[index]);
        _map = map;

        var drawing = "D" + string.Concat(Enumerable.Repeat("\n.", steps - 1)) + "\n@";
        _drawn.Show(drawing, GameDoors.Maps[map].Number, (0, steps), (door.X, door.Z + steps));
        _places.Show(
            GameDoors.Maps[map].Number,
            doors.Select((each, i) => i == index ? each with { X = locked.X, Z = locked.Z } : each).ToList(),
            door.X,
            door.Z + steps);
    }

    [When("the door is opened")]
    public void WhenTheDoorIsOpened() => _places.MoveDoor(_locked.Index, _locked.Door.X, _locked.Door.Z);

    // J, K, L and G are requests of the player, with no frame in between, as T and C.
    [Given(@"^the player presses ((?:Shift\+)?[JKLG])$")]
    [When(@"^the player presses ((?:Shift\+)?[JKLG])$")]
    public void WhenThePlayerPresses(string key) => Press(key, held: false);

    // Windows repeats a held key: the tool passes each repeat on as held.
    [When(@"^the player presses ((?:Shift\+)?[JKLG]) and keeps holding it$")]
    public void WhenThePlayerHolds(string key)
    {
        Press(key, held: false);
        Press(key, held: true);
        Press(key, held: true);
    }

    [Given(@"^the player presses the keys ((?:Shift\+)?[JKLGV](?:, (?:Shift\+)?[JKLGV])*) one after another$")]
    [When(@"^the player presses the keys ((?:Shift\+)?[JKLGV](?:, (?:Shift\+)?[JKLGV])*) one after another$")]
    public void WhenThePlayerPressesTheKeys(string keys)
    {
        foreach (var key in keys.Split(", "))
        {
            // Every key says something: without this, one that is deaf passes for leaving the selection alone (ST-74).
            var said = _tool.Speech.Said.Count;
            Press(key, held: false);
            Assert.That(_tool.Speech.Said.Count, Is.GreaterThan(said), $"{key} said nothing");
        }
    }

    [When(@"^the player walks (\d+) steps? left$")]
    public void WhenThePlayerWalksLeft(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _places.Step(-1, 0);
        }
    }

    [When(@"^the player walks (\d+) steps? right$")]
    public void WhenThePlayerWalksRight(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _places.Step(1, 0);
        }
    }

    [When(@"^the player walks (\d+) steps? up(?:, one by one)?$")]
    public void WhenThePlayerWalksUp(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _places.Step(0, -1);
        }
    }

    [When(@"^the game goes to (?:a battle|the Bag)$")]
    public void WhenTheGameGoesToAnotherScreen() => _places.GoToAnotherScreen();

    [When("the game goes back to the same map")]
    public void WhenTheGameComesBack() => _places.ComeBack();

    [Given("the player named their rival {string}")]
    public void GivenTheRivalsName(string name) => _save.SetRivalName(name);

    [Given(@"^the player is a (boy|girl)$")]
    public void GivenThePlayersGender(string gender) => _save.SetPlayerGender(gender == "girl");

    [Given(@"^the player is (?:in|on) (.+), 1 step below the (?:door|entrance) of (.+)$")]
    public void GivenThePlayerIsBelow(string area, string building)
    {
        var (map, x, z) = Ways[$"{area}/{building}"];
        ShowReal(map, x, z + 1);
    }

    [When(@"^the player walks to 1 step below the door of (.+)$")]
    public void WhenThePlayerWalksBelow(string building)
    {
        var (map, x, z) = Ways[$"Twinleaf Town/{building}"];
        Assert.That(map, Is.EqualTo(_map), "the map the player walks on");
        _places.StandAt(x, z + 1);
    }

    [Given(@"^the player is (?:in|on) (.+), where (.+) is 2 steps up and is the nearest$")]
    public void GivenThePlayerIsBelowTheNearest(string area, string way)
    {
        var (map, x, z) = Ways[$"{area}/{way}"];
        var doors = GameDoors.Maps[map].Doors;
        var nearer = doors.Where(door => (door.X, door.Z) != (x, z) && Math.Abs(door.X - x) + Math.Abs(door.Z - (z + 2)) < 2);
        Assert.That(nearer, Is.Empty, $"a door nearer than {way}");
        ShowReal(map, x, z + 2);
    }

    [Given(@"^the player is (?:in|on) (the ground floor of Victory Road|Jubilife City)$")]
    public void GivenThePlayerIsOn(string area)
    {
        var map = MapsByName[area];
        ShowReal(map, AnywhereOn[map].X, AnywhereOn[map].Z);
    }

    // Until the first place is heard again: every place once.
    [When("the player goes through all the places with L")]
    public void WhenThePlayerGoesThroughAllThePlaces()
    {
        _wentThrough = new List<string>();
        for (var press = 0; press < 30; press++)
        {
            Press("L", held: false);
            var heard = _speech.Said.Last().Text;
            if (_wentThrough.Contains(heard))
            {
                return;
            }

            _wentThrough.Add(heard);
        }

        Assert.Fail("L never came back to the first place");
    }

    [Then(@"^the player hears a place named ""(.+?)((?: and its number)?)"" (\d+) steps? up$")]
    public void ThenThePlayerHearsAPlaceNamed(string name, string numbered, int steps)
    {
        var number = string.IsNullOrEmpty(numbered) ? string.Empty : @" \d+";
        Assert.That(_speech.Said.Last().Text, Does.Match($"^{Regex.Escape(name)}{number}, {steps} arriba$"));
    }

    [Then(@"^the only stairs up the player has heard are ""(.+)"", ""(.+)"" and ""(.+)""$")]
    public void ThenTheStairsUpHeardAre(string first, string second, string third)
    {
        var stairs = _wentThrough.Select(NameOf).Where(name => name.StartsWith("Escaleras de subida", StringComparison.Ordinal));
        Assert.That(stairs, Is.EquivalentTo(new[] { first, second, third }));
    }

    [Then("the player has heard a place whose name starts with {string}")]
    public void ThenThePlayerHasHeardAPlaceStartingWith(string start) =>
        Assert.That(_wentThrough.Any(heard => heard.StartsWith(start, StringComparison.Ordinal)), Is.True, string.Join(" | ", _wentThrough));

    [Then("the player hasn't heard a place whose name starts with {string}")]
    public void ThenThePlayerHasntHeardAPlaceStartingWith(string start) =>
        Assert.That(_wentThrough.Any(heard => heard.StartsWith(start, StringComparison.Ordinal)), Is.False, string.Join(" | ", _wentThrough));

    [Then("the player hears a place whose name is {string}")]
    public void ThenThePlayerHearsAPlaceWhoseNameIs(string name) => Assert.That(NameOf(_speech.Said.Last().Text), Is.EqualTo(name));

    // The two houses Jubilife City keeps out of use, side by side at the north: their steps from the player.
    [Then("the player hasn't heard a place at the doors of the two unused houses")]
    public void ThenThePlayerHasntHeardTheUnusedHouses()
    {
        var (x, z) = AnywhereOn["JUBILIFE_CITY"];
        foreach (var (doorX, doorZ) in new[] { (128, 736), (129, 736) })
        {
            var steps = $", {x - doorX} a la izquierda, {z - doorZ} arriba";
            Assert.That(_wentThrough.Any(heard => heard.EndsWith(steps, StringComparison.Ordinal)), Is.False, $"a place at ({doorX}, {doorZ})");
        }
    }

    private static string NameOf(string heard) => Regex.Replace(heard, $"(?:{StepsPattern})$", string.Empty);

    // "5 steps left and 3 steps up": from the player to the door.
    internal static (int Dx, int Dz) Offset(string where)
    {
        if (where == "where the player stands")
        {
            return (0, 0);
        }

        int dx = 0, dz = 0;
        foreach (Match part in Regex.Matches(where, @"(\d+) steps? (left|right|up|down)"))
        {
            var steps = int.Parse(part.Groups[1].Value);
            switch (part.Groups[2].Value)
            {
                case "left": dx = -steps; break;
                case "right": dx = steps; break;
                case "up": dz = -steps; break;
                default: dz = steps; break;
            }
        }

        return (dx, dz);
    }

    // "a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up"
    private static IReadOnlyList<(string Building, int Dx, int Dz)> Buildings(string list) =>
        Regex.Matches(list, @"(a (?:Pokémon Center|Poké Mart|house)) (" + Where + ")")
            .Select(item => (item.Groups[1].Value, Offset(item.Groups[2].Value).Dx, Offset(item.Groups[2].Value).Dz))
            .ToList();

    private static ((string Name, int Number) Map, IReadOnlyList<GameDoor> Doors) MadeUp(string town, IEnumerable<(string Building, int Dx, int Dz)> buildings)
    {
        var (name, inside) = MadeUpTowns[town];
        var doors = buildings
            .Select(b => new GameDoor(MadeUpX + b.Dx, MadeUpZ + b.Dz, GameDoors.Maps[inside[b.Building]].Number))
            .ToList();
        return ((name, GameDoors.Maps[name].Number), doors);
    }

    internal void ShowMadeUp(string town, IEnumerable<(string Building, int Dx, int Dz)> buildings)
    {
        var (map, doors) = MadeUp(town, buildings);
        _map = map.Name;
        _firstMap = (map, doors);
        _places.Show(map.Number, doors, MadeUpX, MadeUpZ);
    }

    internal void ShowReal(string map, int x, int z)
    {
        _map = map;
        _places.Show(GameDoors.Maps[map].Number, GameDoors.Maps[map].Doors, x, z);
    }

    internal void Press(string key, bool held)
    {
        var shortcut = key switch
        {
            "J" => Shortcut.PreviousPlace,
            "K" => Shortcut.SelectedPlace,
            "L" => Shortcut.NextPlace,
            "G" => Shortcut.Way,
            "Shift+G" => Shortcut.Walk,
            "V" => Shortcut.Hint,
            "Shift+J" => Shortcut.PreviousCategory,
            "Shift+K" => Shortcut.CurrentCategory,
            "Shift+L" => Shortcut.NextCategory,
            _ => throw new ArgumentException($"The test has no key \"{key}\""),
        };
        _tool.Press(shortcut, held);
    }
}
