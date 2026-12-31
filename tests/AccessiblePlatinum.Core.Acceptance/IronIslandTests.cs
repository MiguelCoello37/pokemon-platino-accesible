using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the lifts of Iron Island's cave may do that their scenarios don't show (plan core/st-92, section 5). The person
/// each way goes to is the nearest thing of the map, which G and Shift+G take with nothing selected.
/// </summary>
public sealed class IronIslandTests
{
    private const int Girl = 6;
    private const string Room = "B3F";
    private const int MostPresses = 6;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private WalkingGame _walking = null!;
    private IronIslandGame _game = null!;

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        var save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), save);
        var map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, map, _tool.Pad, frames);
        _game = new IronIslandGame(_places, save, map, _walking);
        _tool.Start();
    }

    private IReadOnlyList<string> Heard => _tool.Speech.Said.Select(said => said.Text).ToList();

    [TestCase(false, 10, 11, 2, 5, "6 arriba, 7 a la izquierda")]
    [TestCase(true, 9, 10, 14, 15, "4 abajo, 5 a la derecha")]
    public void WhileTheLiftMovesGSaysTheWayFromItsEnd(bool high, int x, int z, int goalX, int goalZ, string way)
    {
        _game.Show(Room, high, x, z);
        AddAndSelectTheGirl(goalX, goalZ);
        StepOntoTheLift(high ? Heading.Down : Heading.Left);

        Assert.That(PressG(), Does.StartWith(way.Split(',')[0]));
    }

    [TestCase(false, 10, 11, true)]
    [TestCase(true, 9, 10, false)]
    public void ALiftInTheOtherPartCantBeSteppedOn(bool high, int x, int z, bool liftUp)
    {
        _game.Show(Room, high, x, z);
        _game.LeaveTheLift(liftUp);
        AddAndSelectTheGirl(high ? 14 : 2, high ? 15 : 5);

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void WhatIsFacedOnTheOtherSideOfTheCliffIsReachedByTheLift()
    {
        _game.Show(Room, high: false, 10, 11);
        AddAndSelectTheGirl(10, 10);

        Assert.That(PressG(), Does.Contain("ascensor sube"));
    }

    [Test]
    public void WhatIsntTheRoomsLiftIsMemoryThatCantBeRead([Values("features", "lift", "place")] string wrong)
    {
        _game.Show(Room, high: false, 10, 11);
        AddAndSelectTheGirl(2, 5);
        Assert.That(PressG(), Does.Contain("ascensor sube"), "with the room in memory");
        switch (wrong)
        {
            case "features": _game.KeepOtherFeatures(); break;
            case "lift": _game.KeepAnotherLift(); break;
            default: _game.KeepAnImpossiblePlace(); break;
        }

        Assert.That(PressG(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    [Test]
    public void ABattleOnTheLiftsTileEndsTheWalkInSilence()
    {
        _game.LiftStandsStill = true;
        _game.Show(Room, high: false, 10, 11);
        AddAndSelectTheGirl(2, 5);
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
    public void ALiftThatCantBeReadDuringAWalkEndsItSayingSo()
    {
        _game.Show(Room, high: false, 13, 15);
        AddAndSelectTheGirl(2, 5);
        PressShiftG();
        _walking.WalkSteps(1);
        // Past the frame that looks for the way again, which would say the same of the ground, and before the next step.
        _walking.Frames(3);

        _game.KeepOtherFeatures();
        _walking.Frame();

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    [Test]
    public void ADirectionBeforeTheLiftMovesStopsTheWalk()
    {
        _game.Show(Room, high: false, 10, 11);
        AddAndSelectTheGirl(2, 5);
        PressShiftG();
        _walking.WaitUntil(() => _game.Moving, "no lift moves");

        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frame();

        Assert.That(Heard.Last(), Is.EqualTo("Parado"));
    }

    [Test]
    public void ARideOfThePlayersOwnSaysNothing()
    {
        _game.Show(Room, high: false, 10, 11);
        var before = Heard.Count;

        StepOntoTheLift(Heading.Left);
        _walking.WaitUntil(() => !_game.Riding, "the lift doesn't stop");
        _walking.Frames(20);

        Assert.That(_places.PlayerHeight, Is.EqualTo(IronIslandGame.HighHeight));
        Assert.That(Heard, Has.Count.EqualTo(before));
    }

    // Braked, the bike would still roll onto the lift: what tells is the D-pad let go on the way there.
    [TestCase(1)]
    [TestCase(2)]
    public void TheBikeIsntBrakedBeforeARide(int stepsAfter)
    {
        _game.Show(Room, high: false, 9, 15);
        _places.AvatarState = RiddenBike.Riding;
        _places.FastGear = true;
        // Faced from rest: the one kind of goal the bike is braked for a stretch ahead of.
        _game.PutABookshelf(9, 11 - stepsAfter - 1);
        Select($"{stepsAfter + 5} arriba");

        PressShiftG();
        while (!_game.Riding)
        {
            _walking.Frame();
            Assert.That(_game.Riding || _tool.Pad.GameDirection == Heading.Up, $"the D-pad, at {_places.PlayerObject}");
        }

        _walking.WalkToTheEnd();

        Assert.That(Heard.Skip(Heard.Count - 2), Is.EqualTo(new[] { "Ascensor sube", "Has llegado" }));
        Assert.That(_places.AvatarState, Is.EqualTo(RiddenBike.Riding));
    }

    [TestCase("B1F's right room", 11, 22, 7, 26)]
    [TestCase("B2F's left room", 19, 43, 15, 48)]
    public void ShiftGRidesTheOtherRoomsLifts(string room, int x, int z, int goalX, int goalZ)
    {
        _game.Show(room, high: true, x, z);
        AddAndSelectTheGirl(goalX, goalZ);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Skip(Heard.Count - 2), Is.EqualTo(new[] { "Ascensor baja", "Has llegado" }));
    }

    [Test]
    public void AWalkByBikeRidesTheLiftAndArrives()
    {
        _game.Show(Room, high: false, 13, 15);
        _places.AvatarState = RiddenBike.Riding;
        _places.FastGear = true;
        AddAndSelectTheGirl(2, 5);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard, Does.Contain("Ascensor sube"));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    // Unselected, G and Shift+G take the nearest thing of the room, which is a door.
    private void AddAndSelectTheGirl(int x, int z)
    {
        _places.AddObject(Girl, x, z, facing: 1);
        Select(text => text.StartsWith("Chica, ", System.StringComparison.Ordinal));
    }

    private void Select(string where) => Select(text => text.EndsWith(", " + where, System.StringComparison.Ordinal));

    private void Select(System.Func<string, bool> isIt)
    {
        _tool.Press(Shortcut.SelectedPlace, held: false);
        for (var presses = 0; presses < MostPresses && !isIt(Heard.Last()); presses++)
        {
            _tool.Press(Shortcut.NextPlace, held: false);
        }

        Assert.That(isIt(Heard.Last()), () => string.Join(" | ", Heard));
    }

    private string PressG()
    {
        _tool.Press(Shortcut.Way, held: false);
        return Heard.Last();
    }

    private void PressShiftG() => _tool.Press(Shortcut.Walk, held: false);

    // On their own, up to some frames into the ride.
    private void StepOntoTheLift(Heading heading)
    {
        _tool.Pad.PlayerDirection = heading;
        _walking.WaitUntil(() => _game.Moving, "no lift moves");
        _tool.Pad.PlayerDirection = null;
        _walking.Frames(20);
    }
}
