using System;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of the Snowpoint Gym's ice (tests/features/snowpoint-gym.feature).</summary>
[Binding]
public sealed class SnowpointGymSteps
{
    private const int Candice = 131;
    private const string CandicesName = "Inverna";
    private const int Guide = 20;
    private const int Trainer = 6;
    private const int MostPresses = 40;
    private const int SettlingFrames = 20;

    // The longest way, of 197 tiles, takes some of them 16 frames.
    private const int MostFrames = 6000;

    private static readonly (int X, int Z)[] Trainers = { (17, 3), (21, 9), (3, 6), (18, 15), (5, 16), (2, 13) };

    private readonly SnowpointGymGame _gym;
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;

    public SnowpointGymSteps(SnowpointGymGame gym, PlacesGame places, PlacesSteps placesSteps, WalkingGame walking, ToolSession tool)
    {
        _gym = gym;
        _places = places;
        _placesSteps = placesSteps;
        _walking = walking;
        _tool = tool;
    }

    [Given(@"^the player is in the Snowpoint Gym as it is on coming in, at (\d+),(\d+)$")]
    public void GivenTheGymOnComingIn(int x, int z)
    {
        _gym.Show(x, z);
        _places.AddObject(Candice, 11, 3, facing: 1, localId: 0);
        _places.AddObject(Guide, 12, 27, facing: 1, localId: 1);
        for (var i = 0; i < Trainers.Length; i++)
        {
            _places.AddObject(Trainer, Trainers[i].X, Trainers[i].Z, facing: 1, localId: 2 + i);
        }

        _places.Leader = CandicesName;
        _walking.MostFrames = MostFrames;
    }

    [Given(@"^the player is in the Snowpoint Gym, at (\d+),(\d+), with the snowball at (\d+),(\d+) broken$")]
    public void GivenTheGymWithASnowballBroken(int x, int z, int snowballX, int snowballZ)
    {
        GivenTheGymOnComingIn(x, z);
        _gym.Break(snowballX, snowballZ);
        _walking.Frame();
    }

    [Given(@"^the player has selected the trainer at (\d+),(\d+)$")]
    public void GivenThePlayerHasSelectedTheTrainer(int x, int z)
    {
        var steps = StepsTo(x, z);
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < MostPresses && !IsSaid(steps); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(IsSaid(steps), Is.True, $"nobody is {steps}; the last one heard: {Heard}");
    }

    [Given(@"^the trainer at (\d+),(\d+) has stopped the character at (\d+),(\d+), and the battle is over$")]
    public void GivenATrainerHasStoppedTheCharacter(int trainerX, int trainerZ, int x, int z)
    {
        Assert.That(Trainers, Does.Contain((trainerX, trainerZ)));
        _gym.TrainerStopsAt = (x, z);
        for (var frame = 0; !_places.Busy; frame++)
        {
            Assert.That(frame, Is.LessThan(MostFrames), $"the character never gets to {x},{z}; they are at {_places.PlayerObject}");
            _walking.Frame();
        }

        _walking.Frames(SettlingFrames);
        _places.GoToAnotherScreen();

        // A battle makes the avatar anew, at rest.
        _places.ForcedMovement = false;
        _places.Busy = false;
        _places.ComeBack();
        _walking.Frames(SettlingFrames);
        Assert.That(_places.PlayerObject, Is.EqualTo((x, z)), "the character stays where the trainer stopped them");
    }

    [Given("the player has pushed up, and the character is sliding")]
    public void GivenTheCharacterIsSliding()
    {
        _tool.Pad.PlayerDirection = Heading.Up;
        WaitToSlideUp();
        _tool.Pad.PlayerDirection = null;
    }

    [When("the player presses a direction while the character slides up")]
    public void WhenThePlayerPressesADirection()
    {
        WaitToSlideUp();
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);
        _tool.Pad.PlayerDirection = null;
    }

    [When("the player presses G while the character slides up")]
    public void WhenThePlayerPressesGDuringASlide()
    {
        WaitToSlideUp();
        _placesSteps.Press("G", held: false);
    }

    [When("the slide ends")]
    public void WhenTheSlideEnds()
    {
        _walking.WaitUntil(() => !_gym.Sliding, "the slide doesn't end");
        _walking.Frames(SettlingFrames);
    }

    [Then(@"^the character is at (\d+),(\d+), facing (\d+),(\d+)$")]
    public void ThenTheCharacterIsAtFacing(int x, int z, int facedX, int facedZ)
    {
        Assert.That(_places.PlayerObject, Is.EqualTo((x, z)));
        var heading = Enum.GetValues<Heading>().Single(each => WalkingGame.Next(x, z, each) == (facedX, facedZ));
        Assert.That(_places.PlayerFacing, Is.EqualTo(heading.ToFacing()), "the way the character looks");
    }

    [Then(@"^the snowballs at (.+) are broken$")]
    public void ThenTheSnowballsAreBroken(string tiles)
    {
        var standing = Regex.Matches(tiles, @"(\d+),(\d+)")
            .Select(each => (X: int.Parse(each.Groups[1].Value), Z: int.Parse(each.Groups[2].Value)))
            .Where(each => _gym.IsStanding(each.X, each.Z));
        Assert.That(standing, Is.Empty, "the snowballs still standing");
    }

    private string Heard => _tool.Speech.Said.Last().Text;

    // The trainers share their name, so the steps to them tell which one is selected.
    private bool IsSaid(string steps) => (Heard + ",").Contains(", " + steps + ",", StringComparison.Ordinal);

    private string StepsTo(int x, int z)
    {
        var (dx, dz) = (x - _places.X, z - _places.Z);
        var sideways = dx == 0 ? null : $"{Math.Abs(dx)} a la {(dx < 0 ? "izquierda" : "derecha")}";
        var along = dz == 0 ? null : $"{Math.Abs(dz)} {(dz < 0 ? "arriba" : "abajo")}";
        return string.Join(", ", new[] { sideways, along }.Where(each => each is not null));
    }

    private void WaitToSlideUp() => _walking.WaitUntil(() => _gym.SlidesTowards == Heading.Up, "the character doesn't slide up");
}
