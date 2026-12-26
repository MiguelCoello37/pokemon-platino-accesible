using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The furnishings a scenario puts on a map drawn one tile per character: a behaviour of the tile for a PC, a TV, a
/// bookshelf, a display cabinet, a trash can or a map on a wall, and a bg event on a wall for a fridge, a sink, a poster
/// or a sign (plan core/st-40, section 5). The other things to interact with are bg events of the map that names them, or
/// map objects with their looks (plan core/st-82, section 5).
/// </summary>
[Binding]
public sealed class FurnishingSteps
{
    // Where the player stands on the maps a scenario makes up.
    private const int PlayerX = 170;
    private const int PlayerZ = 860;

    // The bg event types and dirs of the game's data (generated/bg_event_types.txt, bg_event_dirs.txt).
    private const int FacingEvent = 0;
    private const int WallSignEvent = 1;
    private const int HiddenItemEvent = 2;
    private const int North = 0;
    private const int AllSides = 4;

    // A thing that is bg events: the map that names them and the events of each one there is of it (ExaminedEvents'
    // rows). All are examined from below. A scenario mixes the bg events of one map only.
    private static readonly Dictionary<string, (int Map, int[][] Things)> Things = new()
    {
        ["cave painting"] = (449, new[] { new[] { 0, 1 } }),
        ["etching"] = (442, new[] { new[] { 0, 1, 2 } }),
        ["scroll"] = (445, new[] { new[] { 0 } }),
        ["inscription"] = (225, new[] { new[] { 0, 1, 2 } }),
        ["pillar"] = (269, new[] { new[] { 0, 1, 2 } }),
        ["stone tablet"] = (399, new[] { new[] { 7 } }),
        ["statue"] = (35, new[] { new[] { 0 }, new[] { 1 } }),
        ["carving"] = (121, new[] { new[] { 0 } }),
        ["stone tower"] = (356, new[] { new[] { 2, 3, 4, 5 } }),
        ["meteorite"] = (132, new[] { new[] { 2 } }),
        ["machine"] = (28, new[] { new[] { 0, 1 } }),
        ["button"] = (494, new[] { new[] { 3 } }),
        ["slot machine"] = (136, new[] { new[] { 0 }, new[] { 1 } }),
        ["vending machine"] = (141, new[] { new[] { 0 } }),
        ["binoculars"] = (126, new[] { new[] { 0 } }),
        ["games console"] = (413, new[] { new[] { 0 } }),
        ["appliance spot"] = (571, new[] { new[] { 0 } }),
        ["papers"] = (308, new[] { new[] { 2 } }),
        ["frame"] = (15, new[] { new[] { 0 } }),
        ["panel"] = (59, new[] { new[] { 0, 1 } }),
        ["blackboard"] = (29, new[] { new[] { 0, 1 } }),
        ["scale model"] = (559, new[] { new[] { 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 } }),
        ["bed"] = (306, new[] { new[] { 0, 9 } }),
        ["kitchen counter"] = (414, new[] { new[] { 5, 6, 7 } }),
        ["portal"] = (270, new[] { new[] { 3 } }),
        ["rift"] = (221, new[] { new[] { 0 } }),
        ["tram stop"] = (504, new[] { new[] { 0 } }),
    };

    // A thing that is a map object, by its looks: graphicsID of generated/object_events_gfx.txt.
    private static readonly Dictionary<string, int> ThingObjects = new()
    {
        ["briefcase"] = 174,
        ["air vent"] = 182,
        ["book"] = 183,
        ["mossy rock"] = 190,
        ["icy rock"] = 191,
        ["locked inner door"] = 202,
        ["painting remains"] = 250,
    };

    private static readonly string Kinds = "PC|TV|bookshelf|display cabinet|trash can|fridge|sink|poster|map on a wall|sign|exit|hidden item|"
        + string.Join("|", Things.Keys.Concat(ThingObjects.Keys));
    private const string Steps = @"\d+ steps? (?:up|down|left|right)(?: and \d+ steps? (?:up|down|left|right))?";

    // What each kind is drawn as, with the terrain of the character, when the tile's behaviour makes it a furnishing.
    private static readonly Dictionary<string, (char Drawn, ushort Terrain)> ByBehaviour = new()
    {
        ["PC"] = ('P', 0),
        ["TV"] = ('T', 0x8086),
        ["bookshelf"] = ('b', 0),
        ["display cabinet"] = ('c', 0x80E5),
        ["trash can"] = ('t', 0),
        ["map on a wall"] = ('m', 0x8085),
        ["exit"] = ('D', 0),
    };

    // A wall with a bg event: the map that names it, its index among the map's bg events and the way it is examined
    // from (twinleaf_town_player_house_1f and veilstone_city_gym of FurnishingEvents; the sign is at an index it
    // doesn't name, as a sign is in the game's data).
    private static readonly Dictionary<string, (string Map, int Index, int Type, int Dir)> ByBgEvent = new()
    {
        ["fridge"] = ("TWINLEAF_TOWN_PLAYER_HOUSE_1F", 2, FacingEvent, North),
        ["sink"] = ("TWINLEAF_TOWN_PLAYER_HOUSE_1F", 3, FacingEvent, AllSides),
        ["poster"] = ("VEILSTONE_CITY_GYM", 2, FacingEvent, North),
        ["sign"] = ("VEILSTONE_CITY_GYM", 5, WallSignEvent, North),
    };

    private static readonly Dictionary<string, string> Heard = new()
    {
        ["the PC"] = "PC",
        ["the bookshelf"] = "Estantería",
        ["the trash can"] = "Papelera",
        ["the cave painting"] = "Pintura rupestre",
    };

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _map;
    private readonly ToolSession _tool;

    private int _innerDoor;

    public FurnishingSteps(PlacesGame places, PlacesSteps placesSteps, DrawnMap map, ToolSession tool)
    {
        _places = places;
        _placesSteps = placesSteps;
        _map = map;
        _tool = tool;
    }

    /// <summary>Whether a list of what the map has names a furnishing, another thing to interact with or an exit.</summary>
    internal static bool Names(string list) =>
        Regex.IsMatch(list, @"\b(?:PC|TV|bookshelf|display cabinet|trash can|fridge|sink|poster|map on a wall|exit|furnishing|to interact with|statue|air vent)\b");

    /// <summary>
    /// Shows a map with what a list names, relative to where the player stands: "an exit 2 steps down, a PC 4 steps up
    /// and a TV 6 steps up". "another" is one more of the kind named before it; "2 tiles wide whose nearest tile is" a
    /// bookshelf or a cave painting of that many tiles; "with a hidden item in it" a hidden item on the trash can;
    /// "another right beside it on its right" one on the next tile. Map objects alone, with no "nothing else", are added
    /// to the map already shown.
    /// </summary>
    internal void Show(string list)
    {
        var items = new List<(int Dx, int Dz, string Kind)>();
        var wideTiles = 0;
        if (Regex.Match(list, @"a (bookshelf|cave painting) (\d+) tiles wide whose nearest tile is (" + Steps + ")") is { Success: true } wide)
        {
            var (dx, dz) = PlacesSteps.Offset(wide.Groups[3].Value);
            wideTiles = int.Parse(wide.Groups[2].Value);
            items.AddRange(Enumerable.Range(0, wideTiles).Select(i => (dx + i, dz, wide.Groups[1].Value)));
        }
        else
        {
            var kind = string.Empty;
            foreach (Match each in Regex.Matches(list, "(?:an? (" + Kinds + @")|another) (" + Steps + "|right beside it on its right)"))
            {
                kind = each.Groups[1].Success ? each.Groups[1].Value : kind;
                if (each.Groups[2].Value.StartsWith("right beside", StringComparison.Ordinal))
                {
                    items.Add((items[^1].Dx + 1, items[^1].Dz, kind));
                    continue;
                }

                var (dx, dz) = PlacesSteps.Offset(each.Groups[2].Value);
                items.Add((dx, dz, kind));
            }
        }

        if (items.All(item => ThingObjects.ContainsKey(item.Kind)) && !list.Contains("nothing", StringComparison.Ordinal))
        {
            AddObjects(items);
            return;
        }

        var drawn = new Dictionary<(int Dx, int Dz), char> { [(0, 0)] = '@' };
        var extra = new Dictionary<char, ushort>();
        var events = new SortedDictionary<int, GameBgEvent>();
        var map = GameDoors.Maps[items.Any(item => item.Kind == "exit") ? "JUBILIFE_TV_ELEVATOR" : "LAKE_VERITY"].Number;
        var seen = new Dictionary<string, int>();
        foreach (var (dx, dz, kind) in items)
        {
            if (Things.TryGetValue(kind, out var thing))
            {
                // The tiles of a wide thing share its events; each other one of a kind is the next thing of its map.
                var nth = seen[kind] = seen.TryGetValue(kind, out var before) ? before + 1 : 0;
                var indices = thing.Things[wideTiles > 0 ? 0 : nth];
                var its = wideTiles > 0 ? indices.Where((_, i) => i % wideTiles == nth) : indices;
                map = thing.Map;
                drawn[(dx, dz)] = '#';
                foreach (var index in its)
                {
                    events[index] = new GameBgEvent(PlayerX + dx, PlayerZ + dz, FacingEvent, North);
                }
            }
            else if (ThingObjects.ContainsKey(kind))
            {
                drawn[(dx, dz)] = '.';
            }
            else if (kind == "hidden item")
            {
                // An event no map names, past those that are.
                if (!list.Contains("in it", StringComparison.Ordinal))
                {
                    drawn[(dx, dz)] = '#';
                    events[2] = new GameBgEvent(PlayerX + dx, PlayerZ + dz, HiddenItemEvent, AllSides);
                }
            }
            else if (ByBehaviour.TryGetValue(kind, out var behaviour))
            {
                // On the map of a thing's bg events an exit is heard as such only when it leads outdoors.
                drawn[(dx, dz)] = kind == "exit" && items.Any(item => Things.ContainsKey(item.Kind)) ? 'O' : behaviour.Drawn;
                if (behaviour.Terrain != 0)
                {
                    extra[behaviour.Drawn] = behaviour.Terrain;
                }

                if (kind == "trash can" && list.Contains("hidden item", StringComparison.Ordinal))
                {
                    events[0] = new GameBgEvent(PlayerX + dx, PlayerZ + dz, HiddenItemEvent, AllSides);
                }
            }
            else
            {
                var (name, index, type, dir) = ByBgEvent[kind];
                map = GameDoors.Maps[name].Number;
                drawn[(dx, dz)] = '#';
                events[index] = new GameBgEvent(PlayerX + dx, PlayerZ + dz, type, dir);
            }
        }

        var drawing = Draw(drawn, out var player);
        _map.Show(drawing, map, player, (PlayerX, PlayerZ), extra);
        if (events.Count > 0)
        {
            // The indices before a named one are filled with hidden items on a tile of nowhere, which no map names as a furnishing.
            var all = Enumerable.Range(0, events.Keys.Max() + 1)
                .Select(i => events.TryGetValue(i, out var bg) ? bg : new GameBgEvent(0, 0, HiddenItemEvent, North))
                .ToList();
            _places.SetBgEvents(all);
        }

        AddObjects(items);
    }

    // A thing that is a map object, where the list puts it.
    private void AddObjects(IEnumerable<(int Dx, int Dz, string Kind)> items)
    {
        foreach (var (dx, dz, kind) in items.Where(item => ThingObjects.ContainsKey(item.Kind)))
        {
            var id = _places.AddObject(ThingObjects[kind], _places.X + dx, _places.Z + dz, facing: 1);
            if (kind == "locked inner door")
            {
                _innerDoor = id;
            }
        }
    }

    [When("the player opens the locked inner door")]
    public void WhenThePlayerOpensTheLockedInnerDoor() => _places.RemoveObject(_innerDoor);

    // L goes through everything in the category until the one named is the selected.
    [Given(@"^the player has selected (the PC|the bookshelf|the trash can|the cave painting)$")]
    public void GivenThePlayerHasSelected(string what)
    {
        var name = Heard[what];
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < 10 && !_tool.Speech.Said.Last().Text.StartsWith(name + ", ", StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(name + ", "), "the point the player selected");
    }

    [Then(@"^the character stands below the (PC|cave painting), facing it$")]
    public void ThenTheCharacterStandsBelow(string what)
    {
        var tile = _map.TileOf(what == "PC" ? 'P' : 'c');
        Assert.That(_places.PlayerObject, Is.EqualTo((tile.X, tile.Z + 1)), "the tile of the character");
        Assert.That(_places.PlayerFacing, Is.EqualTo(0), "the way the character looks (0 is up)");
    }

    private static string Draw(Dictionary<(int Dx, int Dz), char> drawn, out (int Column, int Row) player)
    {
        var left = drawn.Keys.Min(tile => tile.Dx);
        var top = drawn.Keys.Min(tile => tile.Dz);
        var width = drawn.Keys.Max(tile => tile.Dx) - left + 1;
        var height = drawn.Keys.Max(tile => tile.Dz) - top + 1;
        player = (-left, -top);
        var rows = Enumerable.Range(0, height)
            .Select(row => new string(Enumerable.Range(0, width).Select(column => drawn.GetValueOrDefault((left + column, top + row), '.')).ToArray()));
        return string.Join("\n", rows);
    }
}
