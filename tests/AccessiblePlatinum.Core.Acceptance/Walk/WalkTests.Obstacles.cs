using System;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the walk through trees and rocks does that no scenario shows (plan core/st-45, section 5).</summary>
public sealed partial class WalkTests
{
    private const string Rock = "D\n.\nR\n.\n@";

    [Test]
    public void TheQuestionAndTheMessageOfAnObstacleAreSaid()
    {
        CanBreak("#D#\n#R#\n#@#");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_tool.Speech.Said, Is.SupersetOf(new[] { ("¿Quieres usar Golpe Roca?", true), ("Sí, 1 de 2", false), ("Bibarel va a usar Golpe Roca.", true) }));
        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard, Does.Contain("Has llegado"));
    }

    [TestCase("the question", true)]
    [TestCase("the message", true)]
    [TestCase("the animation", true)]
    [TestCase("the question", false)]
    [TestCase("the message", false)]
    [TestCase("the animation", false)]
    public void TheWalkIsStoppedWhileAnObstacleIsCleared(string during, bool byADirection)
    {
        CanBreak("#D#\n#R#\n#@#");

        PressShiftG();
        WalkToTheObstacle(during);
        if (byADirection)
        {
            _tool.Pad.PlayerDirection = Heading.Left;
            _walking.Frames(3);
            _tool.Pad.PlayerDirection = null;
        }
        else
        {
            PressShiftG();
        }

        _walking.WalkToTheEnd();

        Assert.That(Heard, Does.Contain("Parado"));
        Assert.That(_tool.Pad.AHeld, Is.False);
        Assert.That(_places.Map, Is.Not.EqualTo(_inside));
    }

    [Test]
    public void ThePlayersNoToAnObstacleEndsTheWalkInSilence()
    {
        CanBreak(Rock);

        PressShiftG();
        WalkToTheObstacle("the question");
        _obstacles.PlayerAnswersNo();
        _walking.WalkToTheEnd();

        AssertEndedInSilence();
        Assert.That(_obstacles.Removed, Is.Empty);
    }

    [Test]
    public void AnotherScriptAtAnObstacleEndsTheWalkInSilence()
    {
        CanBreak(Rock);
        _obstacles.Script = 10005;

        PressShiftG();
        _walking.WalkToTheEnd();

        AssertEndedInSilence();
    }

    [Test]
    public void AnObstacleThatDoesntAnswerAEndsWithNoWay()
    {
        CanBreak(Rock);
        _obstacles.Deaf = true;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard, Does.Contain("No hay camino"));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    [Test]
    public void TwoObstaclesInARowAreClearedOneAfterTheOther()
    {
        CanBreak("#D#\n#R#\n#R#\n#@#");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_obstacles.Removed, Has.Count.EqualTo(2));
        Assert.That(_places.Map, Is.EqualTo(_inside));
    }

    [Test]
    public void AnObstacleAndThenTheWater()
    {
        Show("#D#\n#.#\n#~#\n#.#\n#R#\n#@#");
        _save.SetBadge(SaveData.CoalBadge, true);
        _save.Teach(SaveData.RockSmash);
        _save.LetThePlayerSurf();
        _map.DrawTheWaterToSurfOn();
        SelectTheCenter();

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_obstacles.Removed, Has.Count.EqualTo(1));
        Assert.That(_shore.Started, Is.EqualTo(1));
        Assert.That(_places.Map, Is.EqualTo(_inside));
    }

    [Test]
    public void OnTheBikeThePlayerStaysOnItThroughAnObstacle()
    {
        CanBreak("#D#\n#.#\n#R#\n#.#\n#.#\n#.#\n#@#");
        _places.AvatarState = RiddenBike.Riding;
        _places.FastGear = true;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.AvatarState, Is.EqualTo(RiddenBike.Riding));
        Assert.That(_places.Map, Is.EqualTo(_inside));
    }

    [Test]
    public void AnObstacleThatComesOntoTheOnlyWaySaysWhatIsMissing()
    {
        Show("#D#\n#.#\n#.#\n#.#\n#@#");

        PressShiftG();
        _walking.WalkSteps(1);
        var (x, z) = _map.TileOf('D');
        _places.AddObject(85, x, z + 1, facing: 1, script: 10001);
        _walking.WalkToTheEnd();

        Assert.That(Heard, Does.Contain("No hay camino, hacen falta la MO Golpe Roca y la medalla Lignito"));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    private void CanBreak(string drawing)
    {
        Show(drawing);
        _save.SetBadge(SaveData.CoalBadge, true);
        _save.Teach(SaveData.RockSmash);
        SelectTheCenter();
    }

    // The obstacles are places too, and nearer than the door the walk goes to.
    private void SelectTheCenter()
    {
        for (var presses = 0; presses < 10; presses++)
        {
            _tool.Press(Shortcut.NextPlace, held: false);
            if (_tool.Speech.Said.Last().Text.StartsWith("Centro Pokémon, ", StringComparison.Ordinal))
            {
                return;
            }
        }

        Assert.Fail("the Pokémon Center is not among the places");
    }

    private void WalkToTheObstacle(string moment)
    {
        Func<bool> there = moment switch
        {
            "the question" => () => _obstacles.IsAsking,
            "the message" => () => _obstacles.IsSaying,
            _ => () => _obstacles.IsClearing,
        };
        _walking.WaitUntil(there, $"the game never gets to {moment}");
    }
}
