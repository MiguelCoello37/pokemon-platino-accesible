using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of the walk to what J and L have selected (tests/features/walk.feature).</summary>
[Binding]
public sealed class WalkSteps
{
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _map;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;
    private readonly SurfShore _shore;
    private readonly FieldObstacles _obstacles;

    public WalkSteps(PlacesGame places, PlacesSteps placesSteps, DrawnMap map, WalkingGame walking, ToolSession tool, SurfShore shore,
        FieldObstacles obstacles)
    {
        _obstacles = obstacles;
        _shore = shore;
        _places = places;
        _placesSteps = placesSteps;
        _map = map;
        _walking = walking;
        _tool = tool;
    }

    [Given("the player has the running shoes")]
    public void GivenThePlayerHasTheRunningShoes() => _walking.HasRunningShoes = true;

    [Given("the player is on the bike")]
    public void GivenThePlayerIsOnTheBike()
    {
        _places.AvatarState = RiddenBike.Riding;
        // The gear that rolls on, the one that can go past where the way turns or ends.
        _places.FastGear = true;
    }

    [Given(@"^the map is (one where the player is at its end|one with a door behind walls|one with nothing on it)$")]
    public void GivenTheMapIsOne(string which)
    {
        var (drawing, at) = which switch
        {
            "one where the player is at its end" => ("D\n@", 'D'),
            "one with a door behind walls" => ("D\n#\n@", '@'),
            _ => ("@", '@'),
        };
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (0, drawing.Split('\n').ToList().FindIndex(row => row == "@")), (170, 860));
        var tile = _map.TileOf(at);
        _places.StandAt(tile.X, tile.Z);
    }


    [When("the walk ends")]
    public void WhenTheWalkEnds() => _walking.WalkToTheEnd();

    [When(@"^the player presses a direction after (\d+) steps?$")]
    public void WhenThePlayerPressesADirection(int steps)
    {
        _walking.WalkSteps(steps);
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);
        _tool.Pad.PlayerDirection = null;
        _walking.WalkToTheEnd();
    }

    [When(@"^the player presses Shift\+G after (\d+) steps?$")]
    public void WhenThePlayerPressesShiftGAfter(int steps)
    {
        _walking.WalkSteps(steps);
        _placesSteps.Press("Shift+G", held: false);
        _walking.WalkToTheEnd();
    }

    [When(@"^after (\d+) steps the game goes to (a battle|a conversation|the start menu)$")]
    public void WhenAfterStepsTheGameGoesTo(int steps, string screen)
    {
        _walking.WalkSteps(steps);
        GoTo(screen);
    }

    [When(@"^the game goes to (a conversation|the start menu)$")]
    public void WhenTheGameGoesTo(string screen) => GoTo(screen);

    [When("the game comes back to the overworld")]
    public void WhenTheGameComesBack()
    {
        _walking.Frames(3);
        if (_places.InOverworld)
        {
            _places.Busy = false;
        }
        else
        {
            _places.ComeBack();
        }

        _walking.WalkToTheEnd();
    }

    [When("a girl steps into the way")]
    public void WhenAGirlStepsIntoTheWay()
    {
        var (x, z) = _places.PlayerObject;
        _places.AddObject(6, x, z - 2, facing: 1);
    }

    [Then("the player has heard {string}")]
    public void ThenThePlayerHasHeard(string text) => Assert.That(_tool.Speech.Said.Select(said => said.Text), Does.Contain(text));

    [Then(@"^the character has gone (\d.+)$")]
    public void ThenTheCharacterHasGone(string way)
    {
        var taken = new List<(Heading Heading, int Steps)>();
        foreach (var heading in _walking.Steps)
        {
            if (taken.Count > 0 && taken[^1].Heading == heading)
            {
                taken[^1] = (heading, taken[^1].Steps + 1);
            }
            else
            {
                taken.Add((heading, 1));
            }
        }

        Assert.That(string.Join(", ", taken.Select(each => $"{each.Steps} {each.Heading.ToString().ToLowerInvariant()}")), Is.EqualTo(way));
    }

    [Then(@"^the character has (run|walked) all the way$")]
    public void ThenTheCharacterHasRunOrWalked(string how)
    {
        Assert.That(_walking.Ran, Is.Not.Empty, "the steps taken");
        Assert.That(_walking.Ran, Is.All.EqualTo(how == "run"));
    }

    [Then("the character is inside the Pokémon Center")]
    public void ThenTheCharacterIsInside() => Assert.That(_places.Map, Is.EqualTo(GameDoors.Maps["JUBILIFE_CITY_POKECENTER_1F"].Number));

    [Then("the character has not got off the bike")]
    public void ThenTheCharacterHasNotGotOffTheBike()
    {
        Assert.That(_walking.Steps, Is.Not.Empty, "the steps taken");
        Assert.That(_places.AvatarState, Is.EqualTo(RiddenBike.Riding));
    }

    [Then("the character stands next to the girl, facing her")]
    public void ThenTheCharacterFacesTheGirl()
    {
        var (x, z) = _places.PlayerObject;
        var girl = _map.TileOf('G');
        var facing = (girl.X - x, girl.Z - z) switch
        {
            (0, -1) => 0,
            (0, 1) => 1,
            (-1, 0) => 2,
            (1, 0) => 3,
            _ => -1,
        };
        Assert.That(facing, Is.Not.EqualTo(-1), $"the character at ({x}, {z}) is next to the girl at {girl}");
        Assert.That(_places.PlayerFacing, Is.EqualTo(facing), "the way the character looks");
    }

    [Then("the walk has not pressed A")]
    public void ThenTheWalkHasNotPressedA()
    {
        Assert.That(_tool.Pad.APresses, Is.Zero);
        Assert.That(_tool.TouchScreen.Touches, Is.Empty);
    }

    [Then(@"^the (tree|rock) (has|has not) been (?:cut|broken)$")]
    public void ThenTheObstacleIsGone(string obstacle, string has) =>
        Assert.That(_obstacles.Removed.Contains(obstacle == "tree" ? 'T' : 'R'), Is.EqualTo(has == "has"), $"whether the {obstacle} is gone");

    [Then("the character has started surfing once")]
    public void ThenTheCharacterHasStartedSurfingOnce() => Assert.That(_shore.Started, Is.EqualTo(1));

    [Then("the character has not started surfing")]
    public void ThenTheCharacterHasNotStartedSurfing() => Assert.That(_shore.Started, Is.Zero);

    [Then(@"^the character stays (\d+) steps from where it started$")]
    public void ThenTheCharacterStays(int steps)
    {
        var (x, z) = _places.PlayerObject;
        var start = _map.TileOf('@');
        Assert.That(Math.Abs(x - start.X) + Math.Abs(z - start.Z), Is.EqualTo(steps));
    }

    [Then("the character has not moved")]
    public void ThenTheCharacterHasNotMoved()
    {
        _walking.WalkToTheEnd();
        Assert.That(_walking.Steps, Is.Empty);
    }


    private void GoTo(string screen)
    {
        switch (screen)
        {
            case "a battle":
                _places.GoToAnotherScreen();
                break;
            default:
                _places.Busy = true;
                break;
        }
    }
}
