using System;
using System.Collections.Generic;
using System.Linq;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class WaySteps
{
    // Lake Verity has no connections and its people have reviewed names; the player stands away from its edges.
    private const int PlayerX = 170;
    private const int PlayerZ = 860;

    // The last tile of Twinleaf Town's access to Route 201, so that no other tile of it ends the way sooner
    // (plan core/st-43, section 5).
    private const int AccessX = 113;
    private const int AccessZ = 863;

    private static readonly Dictionary<string, string> Names = new()
    {
        ["the Pokémon Center"] = "Centro Pokémon",
        ["the girl"] = "Chica",
        ["the nurse"] = "Enfermera",
        ["the connection to Route 201"] = "Ruta 201",
    };

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly ToolSession _tool;
    private readonly DrawnMap _map;

    public WaySteps(PlacesGame places, PlacesSteps placesSteps, ToolSession tool, DrawnMap map)
    {
        _places = places;
        _placesSteps = placesSteps;
        _tool = tool;
        _map = map;
    }

    [Given("the map is:")]
    public void GivenTheMapIs(string drawing)
    {
        var rows = drawing.Replace("\r", string.Empty).Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('C'));
        if (row >= 0)
        {
            _map.Show(drawing, GameDoors.Maps["TWINLEAF_TOWN"].Number, (rows[row].IndexOf('C'), row), (AccessX, AccessZ));
            return;
        }

        row = rows.FindIndex(each => each.Contains('@') || each.Contains('A'));
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (rows[row].IndexOfAny(new[] { '@', 'A' }), row), (PlayerX, PlayerZ));
    }

    [Given("the player stands on the tile of the connection to Route 201")]
    public void GivenThePlayerStandsOnTheConnection() => _places.StandAt(_map.Connection.X, _map.Connection.Z);

    // L goes through every place and person of the map until the one named is the selected.
    [Given(@"^the player has selected (the Pokémon Center|the girl|the nurse|the connection to Route 201)$")]
    public void GivenThePlayerHasSelected(string what)
    {
        var name = Names[what];
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < 10 && !_tool.Speech.Said.Last().Text.StartsWith(name + ", ", StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        NUnit.Framework.Assert.That(_tool.Speech.Said.Last().Text, NUnit.Framework.Does.StartWith(name + ", "), "the point the player selected");
    }
}
