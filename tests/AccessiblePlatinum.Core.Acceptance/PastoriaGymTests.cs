using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the Pastoria Gym's heights and water may do that the scenarios' floor doesn't show (plan core/st-78, section 5):
/// each on a corridor made up for it, from the player at 4,10 to a girl.
/// </summary>
public sealed class PastoriaGymTests
{
    private const int Girl = 6;
    private const int X = 4;
    private const int Z = 10;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private SaveData _save = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        _save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), _save);
        _map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, _map, _tool.Pad, frames);
        _tool.Start();
    }

    [Test]
    public void StairsAreSlopesBetweenTheirTwoHeights()
    {
        Show("@..G", new LandBdhc().Flat(X, Z, 0).Slope(X + 1, Z, 0, 16).Slope(X + 2, Z, 16, 32).Flat(X + 3, Z, 32));

        Assert.That(WayToTheGirl(), Is.EqualTo("3 a la derecha"));
    }

    [Test]
    public void APlateOutsideItsStripsListDoesntCount()
    {
        Show("@.G", new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 40).Flat(X + 1, Z, 0, strip: -1).Flat(X + 2, Z, 0));

        Assert.That(WayToTheGirl(), Is.EqualTo("No hay camino"));
    }

    // The centre of the row's tiles is 168 units from the land's north edge: a strip that ends there leaves them to the next.
    [Test]
    public void ATileOnTheEdgeOfTwoStripsIsTheSecondOnes()
    {
        var heights = new LandBdhc().StripEndsAt(Z, (Z * 16) + 8)
            .Flat(X, Z, 64, strip: Z + 1).Flat(X + 1, Z, 64, strip: Z + 1).Flat(X + 2, Z, 64, strip: Z + 1);
        Show("@.G", heights, height: 64);

        Assert.That(WayToTheGirl(), Is.EqualTo("2 a la derecha"));
    }

    [TestCase(20)]
    [TestCase(int.MaxValue)]
    public void HeightsCutShortAreMemoryThatCantBeRead(int cutAt)
    {
        var heights = new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 0);
        Show("@.G", heights, member => cutAt == int.MaxValue ? member.Take(member.Length - 2).ToArray() : member.Take(0x810 + cutAt).ToArray());

        Assert.That(WayToTheGirl(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void APlateThatDoesntExistIsMemoryThatCantBeRead()
    {
        var heights = new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 0);
        Show("@.G", heights, member =>
        {
            member[^2] = 9;
            return member;
        });

        Assert.That(WayToTheGirl(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [TestCase(0x56, 0, "2 a la derecha")]
    [TestCase(0x56, 8, "No hay camino")]
    [TestCase(0x57, 32, "2 a la derecha")]
    [TestCase(0x57, 24, "No hay camino")]
    [TestCase(0x58, 64, "2 a la derecha")]
    [TestCase(0x58, 56, "No hay camino")]
    public void ACrossingIsWalkedOnlyFromItsHeight(int behaviour, int height, string way)
    {
        var heights = new LandBdhc().Flat(X, Z, height).Flat(X + 1, Z, height).Flat(X + 2, Z, height);
        Show("@TG", heights, height: height, tiles: new Dictionary<char, ushort> { ['T'] = (ushort)behaviour });

        Assert.That(WayToTheGirl(), Is.EqualTo(way));
    }

    // Two walkways cross on one tile, a lower one across the player's and an upper one from it.
    [TestCase(0, "2 arriba")]
    [TestCase(64, "No hay camino")]
    public void AWalkerGoesUnderOrOverACrossingByTheirHeight(int height, string way)
    {
        var heights = new LandBdhc()
            .Flat(X, Z, height)
            .Flat(X, Z - 1, 0).Flat(X, Z - 1, 64)
            .Flat(X, Z - 2, 0);
        Show("G\n.\n@", heights, height: height, row: 2);

        Assert.That(WayToTheGirl(), Is.EqualTo(way));
    }

    [Test]
    public void AWalkerOverACrossingGoesOnAlongTheUpperWalkway()
    {
        var heights = new LandBdhc().Flat(X, Z, 64).Flat(X + 1, Z, 0).Flat(X + 1, Z, 64).Flat(X + 2, Z, 64);
        Show("@.G", heights, height: 64);

        Assert.That(WayToTheGirl(), Is.EqualTo("2 a la derecha"));
    }

    // With the water at the middle, a tile with no plate is walked at its height inside the water's plate, from
    // (1, 2) to (25, 39), and not at all past it.
    [TestCase(X, "2 a la derecha")]
    [TestCase(25, "No hay camino")]
    public void ATileWithNoHeightTakesTheWatersInsideItsPlate(int column, string way)
    {
        var heights = new LandBdhc().Flat(column, Z, 32).Flat(column + 2, Z, 32);
        SetWater(1);
        _places.PlayerHeight = 32;
        _map.Show("@.G", PastoriaGymGame.Map, (0, 0), (column, Z), ground: heights.After);

        Assert.That(WayToTheGirl(), Is.EqualTo(way));
    }

    [Test]
    public void AStatueOnAWallHasAWay()
    {
        Show("@.#", new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 0).Flat(X + 2, Z, 0));
        _places.AddObject(Girl, X + 2, Z, facing: 1);

        Assert.That(WayToTheGirl(), Is.EqualTo("2 a la derecha"));
    }

    // Halfway up, the character's height is between those of the tile they leave and the one they take.
    [Test]
    public void AWayAskedForHalfwayUpStairsStartsFromTheTilesHeight()
    {
        Show("@.G", new LandBdhc().Slope(X, Z, 0, 32).Flat(X + 1, Z, 32).Flat(X + 2, Z, 32), height: 4);

        Assert.That(WayToTheGirl(), Is.EqualTo("2 a la derecha"));
    }

    [Test]
    public void TheWaterOfALoadedStateSaysNothing()
    {
        var gym = new PastoriaGymGame(_places, _save, _map, _walking);
        gym.Show(PastoriaGymGame.Middle, 3, 34);
        var heard = _tool.Speech.Said.Count;

        SetWater(0);
        _walking.Frames(5);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void ComingInSaysNothingOfTheWater()
    {
        var heard = _tool.Speech.Said.Count;

        new PastoriaGymGame(_places, _save, _map, _walking).Show(PastoriaGymGame.Middle, 3, 34);
        _walking.Frames(5);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(heard));
    }

    // The state loaded while the water moves has the other button pressed and no task running.
    [Test]
    public void AStateLoadedWhileTheWaterMovesDropsThePress()
    {
        var gym = new PastoriaGymGame(_places, _save, _map, _walking);
        gym.Show(PastoriaGymGame.Middle, 3, 33);
        _tool.Pad.PlayerDirection = Heading.Down;
        _walking.WalkSteps(1);
        _tool.Pad.PlayerDirection = null;
        _walking.Frames(20);
        Assert.That(gym.Water, Is.EqualTo(PastoriaGymGame.Down), "the water is moving");
        var heard = _tool.Speech.Said.Count;

        _walking.Gym = null;
        SetWater(2);
        _places.Busy = false;
        _walking.Frames(5);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void AWalkToAButtonAlreadyPressedOnlyArrives()
    {
        var gym = new PastoriaGymGame(_places, _save, _map, _walking);
        gym.Show(PastoriaGymGame.Down, 3, 33);
        for (var presses = 0; presses < 20 && !Press(Shortcut.NextPlace).StartsWith("Botón naranja 1, ", StringComparison.Ordinal); presses++)
        {
        }

        Press(Shortcut.Walk);
        _walking.WalkToTheEnd();
        _walking.Frames(200);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Has llegado"));
    }

    [Test]
    public void TheFeaturesOfAnotherMapAreMemoryThatCantBeRead()
    {
        Show("@.G", new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 0).Flat(X + 2, Z, 0));
        _save.SetMapFeatures(2, new byte[] { 1 });

        Assert.That(WayToTheGirl(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    // On any other map, whether the player can surf decides which ground the way goes over.
    [Test]
    public void OnFootWhetherThePlayerCanSurfIsntAsked()
    {
        Show("@.G", new LandBdhc().Flat(X, Z, 0).Flat(X + 1, Z, 0).Flat(X + 2, Z, 0));
        _save.ForgetTheBadges();

        Assert.That(WayToTheGirl(), Is.EqualTo("2 a la derecha"));
    }

    [Test]
    public void ASurferGoesOverTheWaterWithoutAskingTheGymsLevel()
    {
        _map.Show("@~~G", PastoriaGymGame.Map, (0, 0), (X, Z));
        _map.PutThePlayerSurfing();
        _save.SetMapFeatures(2, new byte[] { 1 });

        Assert.That(WayToTheGirl(), Is.EqualTo("3 a la derecha"));
    }

    // The scenarios hear the gym in Spanish.
    [TestCase(MessageId.OrangeButton, "Orange button")]
    [TestCase(MessageId.GreenButton, "Green button")]
    [TestCase(MessageId.BlueButton, "Blue button")]
    [TestCase(MessageId.LowWater, "low water")]
    [TestCase(MessageId.MiddleWater, "middle water")]
    [TestCase(MessageId.HighWater, "high water")]
    public void TheWordingInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en"), Is.EqualTo(expected));

    // The drawing on the gym's map with the water down, the player on 4,10 and the girl where it has "G".
    private void Show(string drawing, LandBdhc heights, Func<byte[], byte[]>? spoil = null, int height = 0,
        IReadOnlyDictionary<char, ushort>? tiles = null, int row = 0)
    {
        SetWater(0);
        _places.PlayerHeight = height;
        _map.Show(drawing, PastoriaGymGame.Map, (0, row), (X, Z), tiles,
            ground: member => spoil is null ? heights.After(member) : spoil(heights.After(member)));
    }

    private void SetWater(byte level) => _save.SetMapFeatures(1, new[] { level });

    private string WayToTheGirl()
    {
        for (var presses = 0; presses < 20 && !Press(Shortcut.NextPlace).StartsWith("Chica, ", StringComparison.Ordinal); presses++)
        {
        }

        return Press(Shortcut.Way);
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
