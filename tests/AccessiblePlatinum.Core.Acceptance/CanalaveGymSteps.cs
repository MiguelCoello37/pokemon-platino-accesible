using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of the Canalave Gym's lifts (tests/features/canalave-gym.feature).</summary>
[Binding]
public sealed class CanalaveGymSteps
{
    internal const int Byron = 132;
    internal const string ByronsName = "Acerón";

    private const int FirstLift = 1;
    private const int LeaderX = 16;
    private const int LeaderZ = 3;
    private const int LeaderFloor = 4;
    private const int MostPresses = 30;
    private const int MostFrames = 400;
    private const int SettlingFrames = 20;

    private static readonly string[] Rides =
    {
        "Ascensor sube", "Ascensor baja", "Plataforma a la izquierda", "Plataforma a la derecha", "Plataforma arriba", "Plataforma abajo",
    };

    // Each one of looks of their own, so that a name tells who is selected.
    private static readonly Dictionary<(int X, int Z, int Floor), (int Looks, string Name)> Trainers = new()
    {
        [(22, 16, 1)] = (40, "Obrero"),
        [(9, 17, 1)] = (51, "Cinturón negro"),
        [(27, 25, 1)] = (56, "Marinero"),
        [(14, 3, 2)] = (20, "Montañero"),
        [(27, 5, 2)] = (54, "Pescador"),
        [(24, 3, 3)] = (31, "Macarra"),
        [(8, 3, 3)] = (11, "Entrenador"),
    };

    private readonly CanalaveGymGame _gym;
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;

    public CanalaveGymSteps(CanalaveGymGame gym, PlacesGame places, PlacesSteps placesSteps, WalkingGame walking, ToolSession tool)
    {
        _gym = gym;
        _places = places;
        _placesSteps = placesSteps;
        _walking = walking;
        _tool = tool;
    }

    [Given(@"^the player is in the Canalave Gym, at (\d+),(\d+) on floor (\d)$")]
    public void GivenThePlayerIsInTheGym(int x, int z, int floor) => Show(x, z, floor);

    [Given(@"^the player has ridden the lift at 11,13 of the Canalave Gym, and is at (\d+),(\d+) on floor (\d)$")]
    public void GivenThePlayerHasRiddenTheFirstLift(int x, int z, int floor) => Show(x, z, floor, FirstLift);

    [Given(@"^the player has selected the trainer at (\d+),(\d+) on floor (\d)$")]
    public void GivenThePlayerHasSelectedTheTrainer(int x, int z, int floor) => Select(Trainers[(x, z, floor)].Name);

    [Given("the player has selected the exit")]
    public void GivenThePlayerHasSelectedTheExit() => Select("Puerta");

    [Given(@"^the player has walked with Shift\+G to the trainer at (\d+),(\d+) on floor (\d)$")]
    public void GivenThePlayerHasWalkedToTheTrainer(int x, int z, int floor)
    {
        GivenThePlayerHasSelectedTheTrainer(x, z, floor);
        _placesSteps.Press("Shift+G", held: false);
        _walking.WalkToTheEnd();
        ThenTheCharacterStandsNextTo(x, z, floor);
    }

    [Given("a trainer has stopped the character once off the lift, and the battle is over")]
    public void GivenATrainerHasStoppedTheCharacter()
    {
        WaitUntil(() => _gym.Moving, "no lift moves");
        WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.WalkSteps(_walking.Steps.Count + 1);
        _walking.Frames(SettlingFrames - 1);
        _places.Busy = true;
        _walking.Frames(SettlingFrames);
        _places.GoToAnotherScreen();
        _places.ComeBack();
        _places.Busy = false;
        _walking.Frames(SettlingFrames);
        Assert.That(_tool.Speech.Said.Select(said => said.Text), Does.Not.Contain("Has llegado"), "the walk was still under way");
    }

    [When("the player presses a direction while the lift goes up")]
    public void WhenThePlayerPressesADirectionDuringTheRide()
    {
        WaitUntil(() => _gym.Moving, "no lift moves");
        _walking.Frames(SettlingFrames);
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);
        _tool.Pad.PlayerDirection = null;
    }

    [When("the lift stops")]
    public void WhenTheLiftStops()
    {
        WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(SettlingFrames);
    }

    [Then(@"^the character is at (\d+),(\d+) on floor (\d)$")]
    public void ThenTheCharacterIsAt(int x, int z, int floor)
    {
        Assert.That(_places.PlayerObject, Is.EqualTo((x, z)));
        Assert.That(_gym.Floor, Is.EqualTo(floor), "the floor");
    }

    [Then(@"^the character stands next to (\d+),(\d+) on floor (\d), facing it$")]
    public void ThenTheCharacterStandsNextTo(int x, int z, int floor)
    {
        var from = _places.PlayerObject;
        Assert.That(_gym.Floor, Is.EqualTo(floor), () => $"the floor, at {from}, having heard: {string.Join(" | ", _tool.Speech.Said.Select(said => said.Text))}");
        var towards = Enum.GetValues<Heading>().Where(heading => WalkingGame.Next(from.X, from.Z, heading) == (x, z)).ToList();
        Assert.That(towards, Is.Not.Empty, $"the character at {from} is next to {(x, z)}");
        Assert.That(_places.PlayerFacing, Is.EqualTo(towards[0].ToFacing()), "the way the character looks");
    }

    [Then("the character has left the gym")]
    public void ThenTheCharacterHasLeftTheGym() => Assert.That(_places.Map, Is.Not.EqualTo(CanalaveGymGame.Map));

    [Then("the player has heard these rides, in this order:")]
    public void ThenThePlayerHasHeardTheseRides(DataTable rides) =>
        Assert.That(_tool.Speech.Said.Select(said => said.Text).Where(Rides.Contains), Is.EqualTo(rides.Rows.Select(row => row["ride"])));

    private void Show(int x, int z, int floor, params int[] ridden)
    {
        _gym.Show(x, z, floor, ridden);
        foreach (var ((trainerX, trainerZ, trainerFloor), (looks, _)) in Trainers)
        {
            _gym.AddPerson(looks, trainerX, trainerZ, trainerFloor);
        }

        _gym.AddPerson(Byron, LeaderX, LeaderZ, LeaderFloor);
    }

    private void WaitUntil(Func<bool> done, string otherwise)
    {
        for (var frame = 0; !done(); frame++)
        {
            Assert.That(frame, Is.LessThan(MostFrames), otherwise);
            _walking.Frame();
        }
    }

    // L goes through the category until the point named is the selected.
    private void Select(string name)
    {
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < MostPresses && !_tool.Speech.Said.Last().Text.StartsWith(name + ", ", StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(name + ", "), "the point the player selected");
    }
}
