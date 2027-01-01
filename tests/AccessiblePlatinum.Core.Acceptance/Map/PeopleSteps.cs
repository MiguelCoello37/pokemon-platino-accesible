using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PeopleSteps
{
    // The texts file and the bank of the species' names, as plain numbers (plan core/st-35, section 1).
    private const int TextsFile = 379;
    private const int SpeciesBank = 412;

    // The looks of each kind of person a scenario names: graphicsID of generated/object_events_gfx.txt.
    private const int Girl = 6;
    private const int Hiker = 20;
    private const int Scientist = 29;
    private const int Rowan = 99;
    private const int Mom = 140;
    private const int Rival = 148;
    private const int AssistantWhenBoy = 97;
    private const int AssistantWhenGirl = 0;
    private const int Psyduck = 74;
    private const int Roark = 126;
    private const int Cynthia = 138;
    private const int Cyrus = 120;
    private const int CommanderSaturn = 122;
    private const int PsyduckSpecies = 54;

    // The tile the player stands on a real map when a scenario puts people around: away from every door.
    private const int Route205X = 207;
    private const int Route205Z = 620;

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly MapItemSteps _mapItems;
    private readonly ObstacleSteps _obstacles;
    private readonly FurnishingSteps _furnishings;
    private readonly SaveData _save;
    private readonly ToolSession _tool;
    private readonly Dictionary<string, List<int>> _byName = new();

    public PeopleSteps(PlacesGame places, PlacesSteps placesSteps, MapItemSteps mapItems, ObstacleSteps obstacles, FurnishingSteps furnishings, SaveData save, ToolSession tool)
    {
        _mapItems = mapItems;
        _obstacles = obstacles;
        _furnishings = furnishings;
        _places = places;
        _placesSteps = placesSteps;
        _save = save;
        _tool = tool;
    }

    // A list of buildings and people, or of people alone: "a girl 2 steps up and a scientist 6 steps up", "no other person".
    [Given(@"^the map has (?=.*(?:girl|scientist|hiker|Psyduck|rival|mother|Rowan|assistant|Roark|Cynthia|Cyrus|Saturn|person|Poké Ball|obstacle|tree to cut|rock to break|rock to push|PC|TV|bookshelf|display cabinet|trash can|fridge|sink|poster|map on a wall|exit|furnishing|to interact with|statue|air vent))(.+)$")]
    public void GivenTheMapHas(string list)
    {
        var buildings = Regex.Matches(list, @"(a (?:Pokémon Center|Poké Mart|house)) (" + PlacesSteps.Where + ")")
            .Select(item => (item.Groups[1].Value, PlacesSteps.Offset(item.Groups[2].Value).Dx, PlacesSteps.Offset(item.Groups[2].Value).Dz))
            .ToList();
        if (FurnishingSteps.Names(list))
        {
            _furnishings.Show(list);
        }
        else if (buildings.Count > 0 || !_places.InOverworld)
        {
            _placesSteps.ShowMadeUp("people", buildings);
        }

        AddPeople(list);
        _mapItems.AddPokeBalls(list);
        _obstacles.AddObstacles(list);
    }

    [Given(@"^the player is on Route 205, with (.+)$")]
    public void GivenThePlayerIsOnRoute205(string list)
    {
        _placesSteps.ShowReal("ROUTE_205_SOUTH", Route205X, Route205Z);
        AddPeople(list);
    }

    [When(@"^the (girl|scientist|hiker) walks (\d+) steps up and turns to look (up|down|left|right)$")]
    public void WhenAPersonWalksAndTurns(string who, int steps, string way)
    {
        var id = _byName[who].First();
        _places.WalkObject(id, 0, -steps);
        _places.TurnObject(id, Facing(way));
    }

    [When(@"^the (girl|scientist|hiker) leaves the map$")]
    public void WhenAPersonLeavesTheMap(string who) => _places.RemoveObject(_byName[who].First());

    [When(@"^the (girl|scientist|hiker) comes back$")]
    public void WhenAPersonComesBack(string who) => _places.ReturnObject(_byName[who].First());

    // The category is reached with Shift+L from everything; with no overworld yet, an empty map stands in for the first press.
    [Given(@"^the player has chosen the category ""(.+)""$")]
    public void GivenThePlayerHasChosenTheCategory(string category)
    {
        if (!_places.InOverworld)
        {
            _placesSteps.ShowMadeUp("people", Array.Empty<(string, int, int)>());
        }

        _placesSteps.Press("Shift+K", held: false);
        for (var presses = 0; presses < 10 && !_tool.Speech.Said.Last().Text.StartsWith(category + ", ", StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("Shift+L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(category + ", "), "the category the player chose");
    }

    [Given("a battle has started")]
    public void GivenABattleHasStarted() => _places.GoToAnotherScreen();

    [Then(@"^the player has heard, in this order, (""[^""]*""(?:, ""[^""]*"")*(?: and ""[^""]*"")?)$")]
    public void ThenThePlayerHasHeardInOrder(string list)
    {
        var expected = Regex.Matches(list, "\"([^\"]*)\"").Select(item => item.Groups[1].Value).ToList();
        var heard = _tool.Speech.Said.Select(said => said.Text).TakeLast(expected.Count).ToList();
        Assert.That(heard, Is.EqualTo(expected));
    }

    // People are put relative to where the player stands, in the order the scenario names them.
    private void AddPeople(string list)
    {
        var all = Regex.Match(list, @", (?:all|both) looking (up|down|left|right)").Groups[1].Value;
        foreach (Match each in Regex.Matches(list, "(?:(?:a|another|the) )?(girl|scientist|hiker|Psyduck|rival|player's mother|Professor Rowan|assistant|Roark|Cynthia|Cyrus|Commander Saturn) (" + PlacesSteps.Where + @")(?:,? looking (up|down|left|right))?( the game doesn't show)?"))
        {
            var name = each.Groups[1].Value;
            var (dx, dz) = PlacesSteps.Offset(each.Groups[2].Value);
            var way = each.Groups[3].Success ? each.Groups[3].Value : all.Length > 0 ? all : "down";
            var id = _places.AddObject(Looks(name), _places.X + dx, _places.Z + dz, Facing(way), shown: !each.Groups[4].Success);
            if (!_byName.TryGetValue(name, out var ids))
            {
                _byName[name] = ids = new List<int>();
            }

            ids.Add(id);
            if (name == "Psyduck")
            {
                _tool.Rom.AddText(TextsFile, SpeciesBank, PsyduckSpecies, "Psyduck");
            }
        }
    }

    private int Looks(string name) => name switch
    {
        "girl" => Girl,
        "scientist" => Scientist,
        "hiker" => Hiker,
        "Psyduck" => Psyduck,
        "rival" => Rival,
        "player's mother" => Mom,
        "Professor Rowan" => Rowan,
        "Roark" => Roark,
        "Cynthia" => Cynthia,
        "Cyrus" => Cyrus,
        "Commander Saturn" => CommanderSaturn,
        _ => _save.PlayerIsGirl ? AssistantWhenGirl : AssistantWhenBoy,
    };

    // 0 up, 1 down, 2 left, 3 right: the way the game numbers them (north, south, west, east).
    private static int Facing(string way) => way switch
    {
        "up" => 0,
        "down" => 1,
        "left" => 2,
        _ => 3,
    };
}
