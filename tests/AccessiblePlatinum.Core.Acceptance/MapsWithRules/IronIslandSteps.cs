using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of Iron Island's lifts (tests/features/iron-island.feature).</summary>
[Binding]
public sealed class IronIslandSteps
{
    private const int MostPresses = 4;
    private const int SettlingFrames = 20;

    private readonly IronIslandGame _game;
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _map;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;

    public IronIslandSteps(IronIslandGame game, PlacesGame places, PlacesSteps placesSteps, DrawnMap map,
        WalkingGame walking, ToolSession tool)
    {
        _game = game;
        _places = places;
        _placesSteps = placesSteps;
        _map = map;
        _walking = walking;
        _tool = tool;
    }

    [Given(@"^the player is in the (low|high) part of Iron Island's (.+), at (\d+),(\d+)$")]
    public void GivenThePlayerIsInIronIsland(string part, string room, int x, int z) => _game.Show(room, part == "high", x, z);

    [Given(@"^the player has ridden the lift of Iron Island's (.+) up, and is still on it, at (\d+),(\d+)$")]
    public void GivenThePlayerHasRiddenTheLiftUp(string room, int x, int z) => _game.Show(room, high: true, x, z);

    // The maps of the rooms name their doors by their own tables, so the door is told by where it is from the player.
    [Given(@"^the player has selected the door at (\d+),(\d+)$")]
    public void GivenThePlayerHasSelectedTheDoor(int x, int z)
    {
        var (fromX, fromZ) = _places.PlayerObject;
        var where = string.Join(", ", new[]
        {
            (Steps: x - fromX, Before: "a la izquierda", After: "a la derecha"),
            (Steps: z - fromZ, Before: "arriba", After: "abajo"),
        }.Where(each => each.Steps != 0).Select(each => $"{Math.Abs(each.Steps)} {(each.Steps < 0 ? each.Before : each.After)}"));
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < MostPresses && !_tool.Speech.Said.Last().Text.EndsWith(", " + where, StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.EndWith(", " + where), "the point the player selected");
    }

    [When("the player presses a direction while the cave's lift goes up")]
    public void WhenThePlayerPressesADirectionDuringTheRide()
    {
        _walking.WaitUntil(() => _game.Moving, "no lift moves");
        _walking.Frames(SettlingFrames);
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);
        _tool.Pad.PlayerDirection = null;
    }

    [When("the cave's lift stops")]
    public void WhenTheLiftStops()
    {
        _walking.WaitUntil(() => !_game.Riding, "the lift doesn't stop");
        _walking.Frames(SettlingFrames);
    }

    [Then(@"^the character has gone through the door at (\d+),(\d+)$")]
    public void ThenTheCharacterHasGoneThroughTheDoor(int x, int z) =>
        Assert.That(_places.Map, Is.EqualTo((int)_map.DoorAt(x, z)),
            () => $"the map, at {_places.PlayerObject}, having heard: {string.Join(" | ", _tool.Speech.Said.Select(said => said.Text))}");

    [Then(@"^the character is at (\d+),(\d+) in the (low|high) part$")]
    public void ThenTheCharacterIsIn(int x, int z, string part)
    {
        Assert.That(_places.PlayerObject, Is.EqualTo((x, z)));
        Assert.That(_places.PlayerHeight, Is.EqualTo(part == "high" ? IronIslandGame.HighHeight : IronIslandGame.LowHeight), "the height");
    }
}
