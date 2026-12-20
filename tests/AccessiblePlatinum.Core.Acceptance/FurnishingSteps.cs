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
/// or a sign (plan core/st-40, section 5).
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

    private const string Kinds = "PC|TV|bookshelf|display cabinet|trash can|fridge|sink|poster|map on a wall|sign|exit";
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
    };

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _map;
    private readonly ToolSession _tool;

    public FurnishingSteps(PlacesGame places, PlacesSteps placesSteps, DrawnMap map, ToolSession tool)
    {
        _places = places;
        _placesSteps = placesSteps;
        _map = map;
        _tool = tool;
    }

    /// <summary>Whether a list of what the map has names a furnishing or an exit.</summary>
    internal static bool Names(string list) =>
        Regex.IsMatch(list, @"\b(?:PC|TV|bookshelf|display cabinet|trash can|fridge|sink|poster|map on a wall|exit|furnishing)\b");

    /// <summary>
    /// Shows a map with what a list names, relative to where the player stands: "an exit 2 steps down, a PC 4 steps up
    /// and a TV 6 steps up". "another" is one more of the kind named before it; "2 tiles wide whose nearest tile is" a
    /// bookshelf of that many tiles; "with a hidden item in it" a hidden item on the trash can.
    /// </summary>
    internal void Show(string list)
    {
        var items = new List<(int Dx, int Dz, string Kind)>();
        if (Regex.Match(list, @"a bookshelf (\d+) tiles wide whose nearest tile is (" + Steps + ")") is { Success: true } wide)
        {
            var (dx, dz) = PlacesSteps.Offset(wide.Groups[2].Value);
            items.AddRange(Enumerable.Range(0, int.Parse(wide.Groups[1].Value)).Select(i => (dx + i, dz, "bookshelf")));
        }
        else
        {
            var kind = string.Empty;
            foreach (Match each in Regex.Matches(list, "(?:an? (" + Kinds + ")|another) (" + Steps + ")"))
            {
                kind = each.Groups[1].Success ? each.Groups[1].Value : kind;
                var (dx, dz) = PlacesSteps.Offset(each.Groups[2].Value);
                items.Add((dx, dz, kind));
            }
        }

        var drawn = new Dictionary<(int Dx, int Dz), char> { [(0, 0)] = '@' };
        var extra = new Dictionary<char, ushort>();
        var events = new SortedDictionary<int, GameBgEvent>();
        var mapName = items.Any(item => item.Kind == "exit") ? "JUBILIFE_TV_ELEVATOR" : "LAKE_VERITY";
        foreach (var (dx, dz, kind) in items)
        {
            if (ByBehaviour.TryGetValue(kind, out var behaviour))
            {
                drawn[(dx, dz)] = behaviour.Drawn;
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
                var (map, index, type, dir) = ByBgEvent[kind];
                mapName = map;
                drawn[(dx, dz)] = '#';
                events[index] = new GameBgEvent(PlayerX + dx, PlayerZ + dz, type, dir);
            }
        }

        var drawing = Draw(drawn, out var player);
        _map.Show(drawing, GameDoors.Maps[mapName].Number, player, (PlayerX, PlayerZ), extra);
        if (events.Count > 0)
        {
            // The indices before a named one are filled with hidden items on a tile of nowhere, which no map names as a furnishing.
            var all = Enumerable.Range(0, events.Keys.Max() + 1)
                .Select(i => events.TryGetValue(i, out var bg) ? bg : new GameBgEvent(0, 0, HiddenItemEvent, North))
                .ToList();
            _places.SetBgEvents(all);
        }
    }

    // L goes through everything in the category until the one named is the selected.
    [Given(@"^the player has selected (the PC|the bookshelf|the trash can)$")]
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

    [Then("the character stands below the PC, facing it")]
    public void ThenTheCharacterStandsBelowThePc()
    {
        var pc = _map.TileOf('P');
        Assert.That(_places.PlayerObject, Is.EqualTo((pc.X, pc.Z + 1)), "the tile of the character");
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
