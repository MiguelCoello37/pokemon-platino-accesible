using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of the Pastoria Gym's buttons and water (tests/features/pastoria-gym.feature).</summary>
[Binding]
public sealed class PastoriaGymSteps
{
    private const string Water = "(at the middle|up|down)";
    private const int CrasherWake = 128;
    private const int LeaderX = 13;
    private const int LeaderZ = 4;
    private const int MostFrames = 2000;
    private const int MostPresses = 30;
    private const int SettlingFrames = 20;

    private readonly PastoriaGymGame _gym;
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;
    private (int X, int Z) _button;

    public PastoriaGymSteps(PastoriaGymGame gym, PlacesGame places, PlacesSteps placesSteps, WalkingGame walking, ToolSession tool)
    {
        _gym = gym;
        _places = places;
        _placesSteps = placesSteps;
        _walking = walking;
        _tool = tool;
    }

    [Given(@"^the player is in the Pastoria Gym with the water " + Water + @", at (\d+),(\d+)$")]
    public void GivenThePlayerIsInTheGym(string water, int x, int z)
    {
        _gym.Show(Level(water), x, z);
        _places.AddObject(CrasherWake, LeaderX, LeaderZ, facing: 1);
    }

    [Given(@"^the player is in the Pastoria Gym with the water " + Water + @", 1 step from the button at (\d+),(\d+)$")]
    public void GivenOneStepFromTheButton(string water, int x, int z)
    {
        _gym.Show(Level(water), x, z);
        var (besideX, besideZ) = _gym.Beside(x, z);
        GivenThePlayerIsInTheGym(water, besideX, besideZ);
        _button = (x, z);
    }

    [Given(@"^the player has selected the button at (\d+),(\d+)$")]
    public void GivenThePlayerHasSelectedTheButton(int x, int z) => Select(NameOf(x, z));

    [Given("the player has selected the Leader")]
    public void GivenThePlayerHasSelectedTheLeader() => Select(_places.Map == CanalaveGymGame.Map ? CanalaveGymSteps.ByronsName : "Mananti");

    [When(@"^the player steps down onto the button at (\d+),(\d+)$")]
    public void WhenThePlayerStepsDownOnto(int x, int z)
    {
        _button = (x, z);
        TakeStep(Heading.Down);
        Assert.That(_places.PlayerObject, Is.EqualTo(_button));
    }

    [When("the player steps onto the button")]
    public void WhenThePlayerStepsOntoTheButton()
    {
        var (x, z) = _places.PlayerObject;
        TakeStep(x < _button.X ? Heading.Right : x > _button.X ? Heading.Left : z < _button.Z ? Heading.Down : Heading.Up);
        Assert.That(_places.PlayerObject, Is.EqualTo(_button));
    }

    [When("the player steps up off the button and down onto it again")]
    public void WhenThePlayerStepsOffAndOnAgain()
    {
        TakeStep(Heading.Up);
        TakeStep(Heading.Down);
        Assert.That(_places.PlayerObject, Is.EqualTo(_button));
    }

    [When("the water stops")]
    public void WhenTheWaterStops()
    {
        for (var frame = 0; _gym.Moving; frame++)
        {
            Assert.That(frame, Is.LessThan(MostFrames), "the water doesn't stop");
            _walking.Frame();
        }

        _walking.Frames(SettlingFrames);
    }

    [Then(@"^the character is at (\d+),(\d+)$")]
    public void ThenTheCharacterIsAt(int x, int z) => Assert.That(_places.PlayerObject, Is.EqualTo((x, z)));

    private void TakeStep(Heading heading)
    {
        var taken = _walking.Steps.Count;
        _tool.Pad.PlayerDirection = heading;
        for (var frame = 0; _walking.Steps.Count == taken; frame++)
        {
            Assert.That(frame, Is.LessThan(SettlingFrames), $"the character can't step {heading} from {_places.PlayerObject}");
            _walking.Frame();
        }

        _tool.Pad.PlayerDirection = null;
        _walking.Frames(SettlingFrames);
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

    // The buttons of one colour from left to right and, in a column, from top to bottom.
    private static string NameOf(int x, int z)
    {
        var colour = PastoriaGymGame.Buttons.Single(each => (each.X, each.Z) == (x, z)).Colour;
        var ofColour = PastoriaGymGame.Buttons.Where(each => each.Colour == colour).OrderBy(each => each.X).ThenBy(each => each.Z).ToList();
        var word = colour == PastoriaGymGame.Down ? "naranja" : colour == PastoriaGymGame.Middle ? "verde" : "azul";
        return $"Botón {word} {ofColour.FindIndex(each => (each.X, each.Z) == (x, z)) + 1}";
    }

    private static int Level(string water) =>
        water == "down" ? PastoriaGymGame.Down : water == "up" ? PastoriaGymGame.Up : PastoriaGymGame.Middle;
}
