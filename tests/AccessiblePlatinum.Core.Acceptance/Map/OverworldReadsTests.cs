using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld is read once in a frame, whatever is said of it (ISSUE-10), and what a frame read never answers a key
/// or outlives the frame.
/// </summary>
public sealed class OverworldReadsTests
{
    private const int Girl = 6;
    private const int GymFeatures = 2;
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private PlacesGame _places = null!;
    private SaveData _save = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        _save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, _frames, new FieldSystem(_tool.Memory), _save);
        _map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, _map, _tool.Pad, _frames);
        _tool.Start();
    }

    [Test]
    public void StandingStillReadsTheOverworldOnce()
    {
        Show("..G\n@..");

        AssertEachFrameReadsTheOverworldOnce(1);
    }

    [Test]
    public void WithAPersonSelectedTheOverworldIsReadOnce()
    {
        Show("..G\n@..");
        Assert.That(Press(Shortcut.NextPlace), Does.StartWith("Chica"));

        AssertEachFrameReadsTheOverworldOnce(1);
    }

    [Test]
    public void WalkingReadsTheOverworldOnce()
    {
        Show("....G\n@....");
        Press(Shortcut.Walk);

        // Long enough to start steps, which look for the way again.
        AssertEachFrameReadsTheOverworldOnce(40);
        Assert.That(_walking.Steps, Has.Count.GreaterThan(1));
    }

    [Test]
    public void AHitInTheVeilstoneGymReadsTheOverworldOnce()
    {
        HitABag();

        AssertEachFrameReadsTheOverworldOnce(20);
    }

    [TestCase(Shortcut.SelectedPlace)]
    [TestCase(Shortcut.Way)]
    public void AKeyBetweenFramesSeesWhatChangedSinceTheLastOne(Shortcut shortcut)
    {
        Show("....\n....\n@...");
        var (x, z) = _map.TileOf('@');
        var girl = _places.AddObject(Girl, x, z - 2, facing: 1);
        Press(Shortcut.NextPlace);
        var before = Press(shortcut);

        _places.MoveObjectTo(girl, x + 3, z);
        _frames.ChangeWithNoFrame();

        Assert.That(before, Does.Contain("2 arriba"));
        Assert.That(Press(shortcut), Does.Contain("3 a la derecha"));
    }

    [Test]
    public void AKeyBetweenFramesSeesATaskThatHasStarted()
    {
        Show("..G\n@..");

        _places.Busy = true;

        Assert.That(Press(Shortcut.Walk), Is.EqualTo("Ahora no"));
    }

    [Test]
    public void AKeyBetweenFramesSeesThatTheMemoryCantBeRead()
    {
        Show("..G\n@..");

        _tool.Memory.Readable = false;

        Assert.That(Press(Shortcut.Way), Is.EqualTo(Unreadable));
    }

    [Test]
    public void AStateLoadedInTheSameMapIsSeenInTheNextFrame()
    {
        Show("....\n....\n@...");
        var (x, z) = _map.TileOf('@');
        var girl = _places.AddObject(Girl, x, z - 2, facing: 1);
        Press(Shortcut.NextPlace);

        // The state has nobody there: the person selected is forgotten in that frame, and isn't selected when back.
        _places.RemoveObject(girl);
        _places.AddObject(Girl, x + 1, z, facing: 1);
        _places.ReturnObject(girl);

        Assert.That(Press(Shortcut.SelectedPlace), Does.Contain("1 a la derecha"));
    }

    [Test]
    public void AFrameThatCantBeReadLeavesTheSelection()
    {
        // Not the nearest, which a lost selection would say.
        Show("..G..G\n@.....");
        var nearest = Press(Shortcut.NextPlace);
        var selected = Press(Shortcut.NextPlace);
        Assert.That(selected, Is.Not.EqualTo(nearest));

        FrameThatCantBeRead();

        Assert.That(Press(Shortcut.SelectedPlace), Is.EqualTo(selected));
    }

    [Test]
    public void AFrameThatCantBeReadEndsTheWalkSayingSo()
    {
        Show("....G\n@....");
        Press(Shortcut.Walk);
        _walking.WalkSteps(1);

        FrameThatCantBeRead();

        Assert.That(Heard.Last(), Is.EqualTo(Unreadable));
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    [Test]
    public void AFrameThatCantBeReadDuringAHitIsLetGo()
    {
        var gym = HitABag();
        // The bag has left its tile and the tyres still stand: a hit forgotten here couldn't be started again.
        _walking.WaitUntil(() => gym.BagTile((15, 26)) == (19, 26), "the bag never moves");
        _walking.Frames(3);
        Assert.That(Heard, Has.None.Contains("neumáticos derribados"));

        FrameThatCantBeRead();
        while (gym.Hitting)
        {
            _walking.Frame();
        }

        Assert.That(Heard.Count(said => said == "Saco de boxeo, 4 a la derecha, neumáticos derribados"), Is.EqualTo(1));
    }

    // With the frame before unread, nothing tells a step from a state loaded on the tile.
    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public void ABlueTileIsSaidOnlyWhenTheFrameBeforeWasRead(bool readable, int times)
    {
        const int X = 6;
        const int Z = 6;
        _save.SetMapFeatures(GymFeatures, new[] { 1, 1, X, Z - 1 }.SelectMany(value => BitConverter.GetBytes((short)value)).ToArray());
        _map.Show(".\n@", GameDoors.Maps["HEARTHOME_CITY_GYM_TRAINER_ROOM_1"].Number, (0, 1), (X, Z));
        _walking.Frames(2);

        _tool.Memory.Readable = readable;
        _frames.Frame();
        _tool.Memory.Readable = true;
        _places.StandAt(X, Z - 1);
        _walking.Frames(2);

        Assert.That(Heard.Count(said => said == "Baldosa azul: cuadrado"), Is.EqualTo(times));
    }

    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public void AFrameThatCantBeReadWhileTheWaterMovesDropsThePress(bool readable, int times)
    {
        var gym = new PastoriaGymGame(_places, _save, _map, _walking);
        gym.Show(PastoriaGymGame.Middle, 3, 33);
        _tool.Pad.PlayerDirection = Heading.Down;
        _walking.WalkSteps(1);
        _tool.Pad.PlayerDirection = null;
        _walking.Frames(20);
        Assert.That(gym.Water, Is.EqualTo(PastoriaGymGame.Down), "the water is moving");

        _tool.Memory.Readable = readable;
        _walking.Frame();
        _tool.Memory.Readable = true;
        _walking.WaitUntil(() => !gym.Moving, "the water never stops");
        _walking.Frames(3);

        Assert.That(Heard.Count(said => said.StartsWith("Botón naranja", StringComparison.Ordinal)), Is.EqualTo(times));
    }

    private IEnumerable<string> Heard => _tool.Speech.Said.Select(said => said.Text);

    private void AssertEachFrameReadsTheOverworldOnce(int frames)
    {
        for (var frame = 0; frame < frames; frame++)
        {
            var reads = _tool.Memory.ReadsDuring(_walking.Frame);
            var times = _places.OverworldAddresses.Select(address => reads.Count(read => read.Covers(address))).Distinct();

            Assert.That(times, Is.EqualTo(new[] { 1 }), $"times the location and each map object are read in frame {frame}");
        }
    }

    // The bag's rail lets it go 4 tiles, up to the tyres.
    private VeilstoneGymGame HitABag()
    {
        var gym = new VeilstoneGymGame(_places, _tool.Memory, _walking);
        gym.Show(14, 26);
        gym.AddBag(15, 26);
        gym.AddTyres(20, 26);
        gym.Sends((15, 26), Heading.Right, 4);
        _places.PlayerFacing = 3;
        _walking.Frames(3);
        Assert.That(gym.TryHit(15, 26, Heading.Right), Is.True);
        _walking.Frames(20);
        return gym;
    }

    private void FrameThatCantBeRead()
    {
        _tool.Memory.Readable = false;
        _walking.Frame();
        _tool.Memory.Readable = true;
    }

    private void Show(string drawing)
    {
        var rows = drawing.Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('@'));
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (rows[row].IndexOf('@'), row), (170, 860));
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return Heard.Last();
    }
}
