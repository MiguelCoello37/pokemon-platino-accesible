using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the criteria of the walk ask that no scenario shows (plan core/st-63, section 5).</summary>
[TestFixture]
public sealed partial class WalkTests
{
    private const int Center = 0;
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;
    private int _inside;
    private SaveData _save = null!;
    private SurfShore _shore = null!;
    private FieldObstacles _obstacles = null!;

    // On a frame the game has already moved, which no step of a test can come between.
    private Action _beforeTheToolLooks = () => { };

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        var save = new SaveData(_tool.Memory);
        var fieldSystem = new FieldSystem(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, fieldSystem, save);
        _beforeTheToolLooks = () => { };
        // After the places have written their frame, or they would undo it.
        frames.Writing += () => _beforeTheToolLooks();
        _map = new DrawnMap(_places, _tool.Rom);
        _save = save;
        var textBox = new TextBoxGame(_tool.Memory, frames);
        _shore = new SurfShore(_tool.Memory, _places, _map, _tool.Pad, textBox, fieldSystem, frames);
        _obstacles = new FieldObstacles(_tool.Memory, _places, _map, _tool.Pad, textBox, fieldSystem, frames);
        _walking = new WalkingGame(_places, _map, _tool.Pad, frames, _shore, _obstacles);
        _inside = GameDoors.Maps["JUBILIFE_CITY_POKECENTER_1F"].Number + Center;
        _tool.Start();
    }

    [Test]
    public void ACounterIsWalkedUpToAndFacedAcross()
    {
        Show(".N.\n.=.\n...\n@..");

        PressShiftG();
        _walking.WalkToTheEnd();

        var (nurseX, nurseZ) = _map.TileOf('N');
        Assert.That(_places.PlayerObject, Is.EqualTo((nurseX, nurseZ + 2)));
        Assert.That(_places.PlayerFacing, Is.EqualTo(0), "the character looks up, at the nurse");
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void SomeoneWhoMovesIsFollowed()
    {
        Show("....\n....\n@...");
        var girl = _places.AddObject(6, _map.TileOf('@').X + 2, _map.TileOf('@').Z - 2, facing: 1);

        PressShiftG();
        _walking.WalkSteps(1);
        _places.WalkObject(girl, 1, 0);
        _walking.WalkToTheEnd();

        var (x, z) = _places.PlayerObject;
        var (girlX, girlZ) = _places.ObjectTile(girl);
        Assert.That(System.Math.Abs(x - girlX) + System.Math.Abs(z - girlZ), Is.EqualTo(1), "next to where she is now");
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void ATurnToFaceAThingOnAnOpenTileDoesntStepOntoIt()
    {
        // An appliance spot of Rotom's room on floor, examined from below: the walk arrives from the side.
        _map.Show("...\n@..", 571, (0, 1), (170, 860));
        _places.SetBgEvents(new[] { new GameBgEvent(172, 859, 0, 0) });

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.PlayerObject, Is.EqualTo((172, 860)), "below the spot");
        Assert.That(_places.PlayerFacing, Is.EqualTo(0), "the character looks up, at the spot");
    }

    [Test]
    public void AnExitMatIsPushedOutOf()
    {
        Show("@\n.\nX");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside), "the map the mat leads to");
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void AConnectionIsWalkedInto()
    {
        _map.Show("C..@", GameDoors.Maps["TWINLEAF_TOWN"].Number, (0, 0), (113, 863));
        // Any other map: the walk only has to see it change.
        _walking.BeyondTheConnection = GameDoors.Maps["LAKE_VERITY"].Number;
        var (x, z) = _map.TileOf('C');
        _places.StandAt(x + 3, z);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.PlayerObject, Is.EqualTo((x, z)));
        Assert.That(Heard, Does.Contain("Caminando hasta Ruta 201").And.Contain("Has llegado"));
        Assert.That(Heard, Does.Not.Contain("No hay camino"));
    }

    [Test]
    public void ALockedDoorSaysNothing()
    {
        Show("D\n.\n@");
        _walking.DoorsLocked = true;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Caminando hasta Centro Pokémon"));
    }

    [Test]
    public void ASaveStateLoadedEndsTheWalk()
    {
        Show("D\n.\n.\n.\n@");

        PressShiftG();
        _walking.WalkSteps(1);
        _walking.Frames(3);
        _places.StandAt(_places.X + 20, _places.Z);
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Caminando hasta Centro Pokémon"));
        Assert.That(_walking.Steps, Has.Count.EqualTo(1));
    }

    [Test]
    public void ACharacterThatIsHeldStopsTheWalkWithNoWay()
    {
        Show("D\n.\n@");
        _walking.Stuck = true;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("No hay camino"));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    [Test]
    public void ChoosingSomethingElseDoesNotChangeTheGoal()
    {
        Show("D..\n...\n@.B");

        _tool.Press(Shortcut.SelectedPlace, held: false);
        while (!Heard.Last().StartsWith("Centro Pokémon", System.StringComparison.Ordinal))
        {
            _tool.Press(Shortcut.NextPlace, held: false);
        }

        PressShiftG();
        _tool.Press(Shortcut.NextPlace, held: false);
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
    }

    [Test]
    public void HoldingShiftGCountsOnce()
    {
        Show("D\n.\n@");

        PressShiftG();
        _tool.Press(Shortcut.Walk, held: true);
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard, Does.Not.Contain("Parado"));
    }

    [Test]
    public void ShiftGInterrupts()
    {
        Show("D\n.\n@");

        PressShiftG();
        PressShiftG();

        Assert.That(_tool.Speech.Said.TakeLast(2), Is.EqualTo(new[] { ("Caminando hasta Centro Pokémon", true), ("Parado", true) }));
    }

    [Test]
    public void AfterStoppingADirectionMovesTheCharacterAgain()
    {
        Show("D\n.\n.\n.\n@.");

        PressShiftG();
        _walking.WalkSteps(1);
        _tool.Pad.PlayerDirection = Heading.Right;
        _walking.Frames(20);
        var held = _places.PlayerObject;
        _tool.Pad.PlayerDirection = null;
        _walking.Frames(2);
        Assert.That(_places.PlayerObject, Is.EqualTo(held), "the press that stops doesn't move the character");

        _tool.Pad.PlayerDirection = Heading.Down;
        _walking.Frames(30);

        Assert.That(_places.PlayerObject, Is.Not.EqualTo(held));
    }

    [Test]
    public void SomethingThatTakesTheCharacterOnTheLastStepEndsTheWalkSayingNothing()
    {
        // A way onto a tile of the floor: the connection, one step short of which the game starts a battle.
        _map.Show("C..@", GameDoors.Maps["TWINLEAF_TOWN"].Number, (0, 0), (113, 863));
        var (x, z) = _map.TileOf('C');
        _places.StandAt(x + 3, z);

        PressShiftG();
        _walking.WalkSteps(2);
        _walking.Frames(12);
        _places.Busy = true;
        _walking.Frames(3);
        PressShiftG();

        Assert.That(Heard.Last(), Is.EqualTo("Ahora no"));
        _places.GoTo(_inside, System.Array.Empty<GameDoor>(), 5, 5);
        _walking.Frames(3);
        Assert.That(Heard, Does.Not.Contain("Has llegado").And.Not.Contain("Parado"));
    }

    [Test]
    public void ShiftGWhileADoorOpensSaysNotNow()
    {
        Show("D\n.\n@");

        PressShiftG();
        while (!_places.Busy)
        {
            _walking.Frame();
        }

        _walking.Frames(2);
        PressShiftG();
        Assert.That(Heard.Last(), Is.EqualTo("Ahora no"));
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void NextToSomeoneAndFacingThemIsHere()
    {
        Show(".G.\n.@.");
        _places.PlayerFacing = 0;
        _walking.Frames(1);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Aquí"));
    }

    [Test]
    public void ABattleOnTheLastWaterTileEndsTheWalkSayingNothing()
    {
        Surf("D\n.\n~\n@");

        PressShiftG();
        _walking.WalkSteps(1);
        _places.Busy = true;
        _walking.Frames(10);

        Assert.That(_tool.Pad.Holding, Is.False);
        _places.Busy = false;
        _walking.Frames(20);
        Assert.That(_walking.Steps, Has.Count.EqualTo(1));
        Assert.That(Heard.Last(), Is.EqualTo("Caminando hasta Centro Pokémon"));
    }

    [Test]
    public void ATaskThatOutlastsTheLandingEndsTheWalk()
    {
        Surf("D\n.\n~\n@");
        _walking.FramesAshore = 200;

        PressShiftG();
        _walking.WalkUntilBusy();
        _walking.Frames(100);

        Assert.That(_tool.Pad.Holding, Is.False);
        _walking.WalkToTheEnd();
        Assert.That(_walking.Steps, Has.Count.EqualTo(2));
        Assert.That(Heard.Last(), Is.EqualTo("Caminando hasta Centro Pokémon"));
    }

    [Test]
    public void ADirectionDuringTheLandingStopsTheWalk()
    {
        Surf("D\n.\n.\n~\n@");

        PressShiftG();
        _walking.WalkUntilBusy();
        _walking.Frames(8);
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);
        _tool.Pad.PlayerDirection = null;
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Parado"));
        Assert.That(_places.Map, Is.Not.EqualTo(_inside));
    }

    [Test]
    public void ShiftGDuringTheLandingStopsTheWalk()
    {
        Surf("D\n.\n.\n~\n@");

        PressShiftG();
        _walking.WalkUntilBusy();
        _walking.Frames(8);
        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Parado"));
        Assert.That(_places.Map, Is.Not.EqualTo(_inside));
    }

    [Test]
    public void ADoorStraightFromTheWaterIsWalkedInto()
    {
        Surf("D\n~\n@");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    private const string Water = "D\n.\n~\n~\n.\n@";

    [Test]
    public void TheGamesTextsAreSaidAsWhenThePlayerPressesAQuickly()
    {
        CanSurf(Water);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_tool.Speech.Said, Is.SupersetOf(new[] { ("¿Quieres hacer Surf?", true), ("Sí, 1 de 2", false), ("Ash ha usado Surf.", true) }));
        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(_shore.RanAtTheQuestion, Is.False, "B answers No");
        Assert.That(_shore.AHeldWhenFree, Is.False);
    }

    [TestCase("the question")]
    [TestCase("the message")]
    [TestCase("the surf itself")]
    public void ADirectionStopsTheWalkWhileItStartsToSurf(string during)
    {
        CanSurf(Water);

        PressShiftG();
        WalkUntil(during);
        _tool.Pad.PlayerDirection = Heading.Left;
        _walking.Frames(3);

        Assert.That(Heard, Does.Contain("Parado"));
        Assert.That(_tool.Pad.AHeld, Is.False);
        _tool.Pad.PlayerDirection = null;
        _walking.WalkToTheEnd();
        Assert.That(_places.Map, Is.Not.EqualTo(_inside));
    }

    [TestCase("the question")]
    [TestCase("the message")]
    [TestCase("the surf itself")]
    public void ShiftGStopsTheWalkWhileItStartsToSurf(string during)
    {
        CanSurf(Water);

        PressShiftG();
        WalkUntil(during);
        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard, Does.Contain("Parado"));
        Assert.That(_places.Map, Is.Not.EqualTo(_inside));
    }

    [TestCase(true, TestName = "The player's B ends the walk in silence")]
    [TestCase(false, TestName = "The cursor moved to No ends the walk in silence")]
    public void AnAnswerOfNoEndsTheWalk(bool pressingB)
    {
        CanSurf(Water);

        PressShiftG();
        WalkUntil("the question");
        if (pressingB)
        {
            _shore.PlayerAnswersNo();
        }
        else
        {
            _shore.PlayerPointsAtNo();
        }

        _walking.WalkToTheEnd();

        AssertEndedInSilence();
        Assert.That(_shore.Started, Is.Zero);
    }

    [Test]
    public void AnotherScriptAtTheShoreEndsTheWalkInSilence()
    {
        CanSurf(Water);
        _shore.Script = 10005;

        PressShiftG();
        _walking.WalkToTheEnd();

        AssertEndedInSilence();
    }

    [Test]
    public void AGameThatDoesntAnswerAEndsWithNoWay()
    {
        CanSurf(Water);
        _shore.Deaf = true;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("No hay camino"));
        Assert.That(_tool.Pad.APresses, Is.GreaterThan(1));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    [Test]
    public void TheWalkGoesIntoTheWaterTwice()
    {
        CanSurf("D\n~\n.\n~\n@");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_shore.Started, Is.EqualTo(2));
        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void TheLastStepIntoAConnectionOverWaterArrives()
    {
        _map.Show("C\n@", GameDoors.Maps["TWINLEAF_TOWN"].Number, (0, 0), (113, 863));
        _save.LetThePlayerSurf();
        _map.DrawTheWaterToSurfOn();
        _map.FloodTheConnection();
        _shore.BeyondTheConnection = GameDoors.Maps["JUBILIFE_CITY"].Number;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_shore.Started, Is.EqualTo(1));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    private void AssertEndedInSilence()
    {
        Assert.That(Heard, Has.None.EqualTo("Parado").And.None.EqualTo("No hay camino").And.None.EqualTo("Has llegado"));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    private void WalkUntil(string moment)
    {
        System.Func<bool> there = moment switch
        {
            "the question" => () => _shore.IsAsking,
            "the message" => () => _shore.IsSaying,
            _ => () => _shore.IsSurfingStarting,
        };
        for (var frame = 0; !there(); frame++)
        {
            Assert.That(frame, Is.LessThan(500), $"the game never gets to {moment}");
            _walking.Frame();
        }
    }

    private void CanSurf(string drawing)
    {
        Show(drawing);
        _save.LetThePlayerSurf();
        _map.DrawTheWaterToSurfOn();
    }

    private void Surf(string drawing)
    {
        Show(drawing);
        _map.PutThePlayerSurfing();
    }

    private IEnumerable<string> Heard => _tool.Speech.Said.Select(said => said.Text);

    // The drawing on a map with no connections, its player the "@".
    private void Show(string drawing)
    {
        var rows = drawing.Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('@'));
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (rows[row].IndexOf('@'), row), (170, 860));
    }

    private void PressShiftG() => _tool.Press(Shortcut.Walk, held: false);
}
