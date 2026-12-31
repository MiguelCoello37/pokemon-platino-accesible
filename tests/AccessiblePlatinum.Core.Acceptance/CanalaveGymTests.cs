using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the Canalave Gym's lifts may do that its scenarios don't show (plan core/st-91, section 5). The person each way
/// goes to is the nearest thing of the map, which G and Shift+G take with nothing selected, unless a test selects her.
/// </summary>
public sealed class CanalaveGymTests
{
    private const int Girl = 6;
    private const int FirstLift = 1;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private WalkingGame _walking = null!;
    private CanalaveGymGame _gym = null!;

    // On a frame the game has already moved, which no step of a test can come between.
    private Action _beforeTheToolLooks = () => { };

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        _beforeTheToolLooks = () => { };
        frames.Writing += () => _beforeTheToolLooks();
        var save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), save);
        var map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, map, _tool.Pad, frames);
        _gym = new CanalaveGymGame(_tool.Memory, _places, save, map, _walking);
        _tool.Start();
    }

    private IReadOnlyList<string> Heard => _tool.Speech.Said.Select(said => said.Text).ToList();

    [Test]
    public void ARideAddsNoStepAndTheStepAfterItBeginsAStretch()
    {
        _gym.Show(7, 4, 3);
        _gym.AddPerson(Girl, 17, 3, 3);

        Assert.That(PressG(), Is.EqualTo("3 a la derecha, plataforma a la derecha, 3 a la derecha, 1 arriba"));
    }

    [Test]
    public void OfTwoWaysAsShortTheOneWithNoRideWins()
    {
        _gym.Show(5, 20, 4);
        foreach (var (x, z) in new[] { (5, 20), (6, 20), (5, 19), (6, 19), (7, 19), (6, 18), (7, 18), (8, 18) })
        {
            _gym.WriteWall(4, x, z, 0);
        }

        _gym.WriteLift(2, (6, 20, 4), (6, 18, 4));
        _gym.AddPerson(Girl, 8, 19, 4);

        Assert.That(PressG(), Is.EqualTo("1 arriba, 3 a la derecha"));
    }

    [Test]
    public void WhereALiftIsAwayTheFloorIsPlain()
    {
        _gym.Show(23, 9, 1);
        _gym.AddPerson(Girl, 26, 9, 1);

        Assert.That(PressG(), Is.EqualTo("3 a la derecha"));
    }

    [Test]
    public void TheGoalsTileOnAnotherFloorIsWalkedOver()
    {
        _gym.Show(11, 16, 1);
        _gym.AddPerson(Girl, 11, 14, 2);

        Assert.That(PressG(), Is.EqualTo("3 arriba, ascensor sube, 1 abajo"));
    }

    [Test]
    public void AStatueOfTheFirstFloorHasAWayFromTheSecond()
    {
        _gym.Show(11, 12, 2, FirstLift);
        _places.SetBgEvents(new[] { new GameBgEvent(12, 13, 0, 4), new GameBgEvent(30, 30, 0, 4) });

        Assert.That(PressG(), Is.EqualTo("1 abajo, ascensor baja, 1 a la derecha"));
    }

    [Test]
    public void WhileALiftGoesUpGSaysTheWayFromItsEnd()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        StepOntoALift(Heading.Right);

        Assert.That(PressG(), Is.EqualTo("10 arriba, 3 a la derecha"));
    }

    [Test]
    public void WhileAPlatformSlidesGSaysTheWayFromItsEnd()
    {
        _gym.Show(19, 22, 2);
        _gym.AddPerson(Girl, 7, 22, 2);
        // The exit is nearer.
        _tool.Press(Shortcut.SelectedPlace, held: false);
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(Heard.Last(), Does.StartWith("Chica, "));
        StepOntoALift(Heading.Left);

        Assert.That(PressG(), Is.EqualTo("4 a la izquierda"));
    }

    [Test]
    public void WhatIsntTheGymsIsMemoryThatCantBeRead([Values("features", "wall", "tile", "floor")] string wrong)
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        Assert.That(PressG(), Is.EqualTo("1 a la derecha, ascensor sube, 10 arriba, 3 a la derecha"), "with the gym in memory");
        switch (wrong)
        {
            case "features": _gym.KeepOtherFeatures(); break;
            case "wall": _gym.WriteWall(4, 31, 31, 2); break;
            case "tile": _gym.WriteLift(23, (32, 5, 1), (5, 5, 1)); break;
            default: _gym.WriteLift(23, (5, 5, 1), (5, 5, 5)); break;
        }

        Assert.That(PressG(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    [Test]
    public void ABattleOnALiftsTileEndsTheWalkInSilence()
    {
        _gym.LiftsStandStill = true;
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WalkSteps(1);
        _walking.Frames(17);
        var before = Heard.Count;

        _places.Busy = true;
        _walking.Frames(30);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard, Has.Count.EqualTo(before));
    }

    [Test]
    public void ALiftThatNeverMovesEndsTheWalk()
    {
        _gym.LiftsStandStill = true;
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.PlayerObject, Is.EqualTo((11, 13)));
        Assert.That(Heard.Last(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void AShortTaskOnALiftsTileDoesntEndTheWalk()
    {
        _gym.LiftsStandStill = true;
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WalkSteps(1);
        _walking.Frames(17);

        // Twice: the frames a lift may take to move are counted anew for each task.
        for (var task = 0; task < 2; task++)
        {
            _places.Busy = true;
            _walking.Frames(3);
            _places.Busy = false;
            _walking.Frame();
        }

        Assert.That((_tool.Pad.Holding, _tool.Pad.Wanted), Is.EqualTo((true, (Heading?)null)), "the walk waits for the lift");
        _walking.WalkToTheEnd();
        Assert.That(Heard.Last(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void ADirectionAsARideBeginsIsHeardAfterTheRide()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        _beforeTheToolLooks = () => _tool.Pad.PlayerDirection = _gym.Moving ? Heading.Left : null;

        PressShiftG();
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");

        Assert.That(_tool.Speech.Said.TakeLast(2), Is.EqualTo(new[] { ("Ascensor sube", false), ("Parado", true) }));
    }

    // As the map goes from memory its objects may go first.
    [Test]
    public void TheWayOutIsWalkedOutOfThoughTheObjectsCantBeRead()
    {
        _gym.Show(16, 25, 1);
        _beforeTheToolLooks = () => _places.ObjectsReadable = !_places.Busy;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.Not.EqualTo(CanalaveGymGame.Map));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
        Assert.That(Heard, Does.Not.Contain("No puedo leer la memoria del juego"));
    }

    [Test]
    public void ATrainerWhoTakesTheCharacterAsTheLiftStopsEndsTheWalkInSilence()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        _gym.AsTheLiftStops = () => _places.Busy = true;

        PressShiftG();
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");
        _walking.WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(20);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo("Ascensor sube"));
    }

    [Test]
    public void ShiftGDuringARideStopsTheWalk()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");
        _walking.Frames(5);

        PressShiftG();
        _walking.WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(40);

        Assert.That(Heard.Last(), Is.EqualTo("Parado"));
        Assert.That((_places.PlayerObject, _gym.Floor), Is.EqualTo(((11, 13), 2)));
    }

    [Test]
    public void ALiftThePlayerRodeBetweenTwoWalksIsntTheNextWalksRide()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.Frame();
        PressShiftG();
        _walking.Frames(3);
        StepOntoALift(Heading.Right);
        _walking.WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(20);

        PressShiftG();
        _places.Busy = true;
        _walking.Frames(5);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard, Does.Not.Contain("Ascensor sube"));
    }

    [Test]
    public void AStateLoadedDuringARideEndsTheWalk()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");
        _walking.Frames(5);

        _places.StandAt(10, 16);
        _walking.WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(5);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo("Ascensor sube"));
    }

    [Test]
    public void PeopleWhoCantBeReadDuringARideEndTheWalkSayingSo()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");
        _walking.Frames(5);

        _places.SetObjectsReadable(false);
        _walking.Frames(2);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    [Test]
    public void LiftsThatCantBeReadDuringAWalkEndItSayingSo()
    {
        _gym.Show(10, 16, 1);
        _gym.AddPerson(Girl, 14, 3, 2);
        PressShiftG();
        _walking.WalkSteps(1);
        // Past the frame that looks for the way again, which would say the same of the ground, and before the next step.
        _walking.Frames(3);

        _gym.KeepOtherFeatures();
        _walking.Frame();

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    // Seen from the lift she is one step away, but the lift hasn't gone up and come back yet.
    [Test]
    public void SteppingOnALiftNextToTheGoalIsntHavingArrived()
    {
        _gym.Show(10, 13, 1);
        _gym.AddPerson(Girl, 11, 12, 1);
        Assert.That(PressG(), Is.EqualTo("1 a la derecha, ascensor sube, 1 arriba, 1 abajo, ascensor baja, 1 arriba"));

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Skip(Heard.Count - 3), Is.EqualTo(new[] { "Ascensor sube", "Ascensor baja", "Has llegado" }));
        Assert.That((_places.PlayerObject, _gym.Floor, _places.PlayerFacing), Is.EqualTo(((11, 13), 1, Heading.Up.ToFacing())));
    }

    [Test]
    public void ARideOfThePlayersOwnSaysNothing()
    {
        _gym.Show(10, 13, 1);
        var before = Heard.Count;

        StepOntoALift(Heading.Right);
        _walking.WaitUntil(() => !_gym.Riding, "the lift doesn't stop");
        _walking.Frames(20);

        Assert.That(_gym.Floor, Is.EqualTo(2), "the floor the lift goes to");
        Assert.That(Heard, Has.Count.EqualTo(before));
    }

    [TestCase(MessageId.LiftGoesUp, "lift goes up")]
    [TestCase(MessageId.LiftGoesDown, "lift goes down")]
    [TestCase(MessageId.PlatformLeft, "platform left")]
    [TestCase(MessageId.PlatformRight, "platform right")]
    [TestCase(MessageId.PlatformUp, "platform up")]
    [TestCase(MessageId.PlatformDown, "platform down")]
    public void TheRidesInEnglish(MessageId ride, string words) => Assert.That(Messages.Text(ride, "en"), Is.EqualTo(words));

    private string PressG()
    {
        _tool.Press(Shortcut.Way, held: false);
        return Heard.Last();
    }

    private void PressShiftG() => _tool.Press(Shortcut.Walk, held: false);

    // On their own, up to some frames into the ride.
    private void StepOntoALift(Heading heading)
    {
        _tool.Pad.PlayerDirection = heading;
        _walking.WaitUntil(() => _gym.Moving, "no lift moves");
        _tool.Pad.PlayerDirection = null;
        _walking.Frames(10);
    }
}
