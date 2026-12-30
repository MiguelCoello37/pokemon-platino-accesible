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
    private readonly SaveData _save;

    // The badge the scenario took away, the one "the player gets the badge" gives back.
    private int _missingBadge = SaveData.FenBadge;

    public WaySteps(PlacesGame places, PlacesSteps placesSteps, ToolSession tool, DrawnMap map, SaveData save)
    {
        _save = save;
        _places = places;
        _placesSteps = placesSteps;
        _tool = tool;
        _map = map;
    }

    private const int CelesticCave = 449;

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
        var paintings = (from y in Enumerable.Range(0, rows.Count)
                         from x in Enumerable.Range(0, rows[y].Length)
                         where rows[y][x] == 'c'
                         select (X: x, Z: y)).ToList();
        var column = rows[row].IndexOfAny(new[] { '@', 'A' });

        // A cave painting is the two bg events of Celestic Town's cave, each on a tile of its own when it is two wide.
        var map = paintings.Count > 0 ? CelesticCave : GameDoors.Maps["LAKE_VERITY"].Number;
        _map.Show(drawing, map, (column, row), (PlayerX, PlayerZ));
        if (paintings.Count > 0)
        {
            _places.SetBgEvents(Enumerable.Range(0, 2)
                .Select(i => paintings[i % paintings.Count])
                .Select(each => new GameBgEvent(PlayerX - column + each.X, PlayerZ - row + each.Z, Type: 0, Dir: 0))
                .ToList());
        }
    }

    [Given("the player is surfing")]
    public void GivenThePlayerIsSurfing() => _map.PutThePlayerSurfing();

    [Given("the player can use Surf")]
    public void GivenThePlayerCanUseSurf()
    {
        _save.LetThePlayerSurf();
        _map.DrawTheWaterToSurfOn();
    }

    [Given(@"^the player can use Surf but for (the badge|a Pokémon that knows it|someone travelling with them)$")]
    public void GivenThePlayerCanUseSurfButFor(string missing)
    {
        GivenThePlayerCanUseSurf();
        switch (missing)
        {
            case "the badge":
                _save.SetFenBadge(false);
                break;
            case "a Pokémon that knows it":
                _save.ForgetSurf();
                break;
            default:
                _save.SetTravellingWithSomeone(true);
                break;
        }
    }

    [Given(@"^the player can use (Cut|Rock Smash)$")]
    public void GivenThePlayerCanUse(string move)
    {
        _save.SetBadge(BadgeFor(move), true);
        _save.Teach(MoveNamed(move));
    }

    [Given(@"^the player can use (Cut|Rock Smash) but for (the badge|a Pokémon that knows it|the badge and a Pokémon that knows it)$")]
    public void GivenThePlayerCanUseButFor(string move, string missing)
    {
        GivenThePlayerCanUse(move);
        if (missing.StartsWith("the badge", StringComparison.Ordinal))
        {
            _missingBadge = BadgeFor(move);
            _save.SetBadge(_missingBadge, false);
        }

        if (missing.EndsWith("knows it", StringComparison.Ordinal))
        {
            _save.Forget(MoveNamed(move));
        }
    }

    [Given("the player is facing up")]
    public void GivenThePlayerIsFacingUp() => _places.PlayerFacing = 0;

    [When("the player gets the badge")]
    public void WhenThePlayerGetsTheBadge() => _save.SetBadge(_missingBadge, true);

    [When(@"^a Pokémon of the team learns (Cut|Rock Smash)$")]
    public void WhenAPokemonLearns(string move) => _save.Teach(MoveNamed(move));

    private static int BadgeFor(string move) => move == "Cut" ? SaveData.ForestBadge : SaveData.CoalBadge;

    private static int MoveNamed(string move) => move == "Cut" ? SaveData.Cut : SaveData.RockSmash;

    [When("a Pokémon of the team learns Surf")]
    public void WhenAPokemonLearnsSurf() => _save.TeachSurf();

    [When("nobody travels with the player")]
    public void WhenNobodyTravelsWithThePlayer() => _save.SetTravellingWithSomeone(false);

    [Given("the tile of the connection to Route 201 is water")]
    public void GivenTheConnectionIsWater() => _map.FloodTheConnection();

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
