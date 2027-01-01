using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the ice of the Snowpoint Gym may do that the scenarios' floor doesn't show (plan core/st-97, section 5): each on a
/// small floor made up for it, from the player, `@`, to a girl, `G`. `o` is ice with a snowball on it.
/// </summary>
public sealed class SnowpointGymTests
{
    private const int X = 4;
    private const int Z = 10;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private WalkingGame _walking = null!;
    private SnowpointGymGame _gym = null!;
    private GameFrames _frames = null!;

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        _places = new PlacesGame(_tool.Memory, _frames, new FieldSystem(_tool.Memory), new SaveData(_tool.Memory));
        var map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, map, _tool.Pad, _frames);
        _gym = new SnowpointGymGame(_places, map, _walking);
        _tool.Start();
    }

    [TestCase("@il.G", "No hay camino", TestName = "ASlopeUpFromRestSendsTheCharacterBack")]
    [TestCase("@irl.G", "desliza a la derecha, 1 a la derecha", TestName = "TheSpeedOfASlopeDownClimbsAnother")]
    [TestCase("##G##\n@irl#", "desliza a la derecha, 1 arriba", TestName = "AWallAtTheTopOfASlopeSendsTheCharacterBackOneTile")]
    [TestCase("#G#\n@il", "1 a la derecha, 1 arriba", TestName = "SlidingBackOntoTheNextTileIsSaidAsAStep")]
    [TestCase("@ioi.G", "No hay camino", TestName = "ASnowballStopsASlideWithNoSpeed")]
    [TestCase("@iroi.G", "No hay camino", TestName = "ASnowballRightAfterTheSlopeStopsTheSlide")]
    [TestCase("@irioi.G", "desliza a la derecha, 1 a la derecha", TestName = "ASlideWithSpeedBreaksASnowball")]
    [TestCase("##G##\n@ii<i", "desliza a la derecha, 1 arriba", TestName = "AOneWayTileStopsASlide")]
    [TestCase("@ii.iiG", "desliza a la derecha 2 veces, 1 a la derecha", TestName = "SnowStopsASlide")]
    [TestCase("..G..\ni###i\n.ii@.", "1 a la derecha, desliza arriba, 2 a la izquierda", TestName = "OfTwoWaysOfTheSamePushesTheOneOverFewerTilesWins")]
    [TestCase("..G..\ni###i\n.i@i.", "desliza a la izquierda, desliza arriba, 2 a la derecha", TestName = "OfTwoWaysOverTheSameTilesTheLeftOneWins")]
    public void TheWayOverTheIce(string floor, string way)
    {
        Show(floor);

        Press(Shortcut.Way);

        Assert.That(Heard, Is.EqualTo(way));
    }

    [TestCase(MessageId.SlideLeft, "slide left")]
    [TestCase(MessageId.SlideRight, "slide right")]
    [TestCase(MessageId.SlideUp, "slide up")]
    [TestCase(MessageId.SlideDown, "slide down")]
    [TestCase(MessageId.SlideLeftTimes, "slide left 6 times")]
    [TestCase(MessageId.SlideRightTimes, "slide right 6 times")]
    [TestCase(MessageId.SlideUpTimes, "slide up 6 times")]
    [TestCase(MessageId.SlideDownTimes, "slide down 6 times")]
    public void TheSlidesInEnglish(MessageId message, string text) => Assert.That(Messages.Text(message, "en", 6), Is.EqualTo(text));

    // The words of the avatar the game leaves with the character at rest, or not going anywhere (plan core/st-97, section 2).
    [TestCase(true, 0, 0, TestName = "AfterATrainerStopsASlideGSaysTheWay")]
    [TestCase(false, 2, 2, TestName = "TurningOnTheIceIsntSliding")]
    [TestCase(false, 1, 0, TestName = "PushingAgainstAWallOnTheIceIsntSliding")]
    public void ACharacterWhoDoesntSlideHearsTheWay(bool forced, int moveState, int playerMoveState)
    {
        _gym.ShowFloor("iiG", (X, Z), (X, Z));
        (_places.ForcedMovement, _places.MoveState, _places.PlayerMoveState) = (forced, moveState, playerMoveState);
        _walking.Frame();

        Press(Shortcut.Way);

        Assert.That(Heard, Is.EqualTo("2 a la derecha"));
    }

    [Test]
    public void ThePushIsASlideFromItsFirstFrame()
    {
        Show("@iiii.G");

        _tool.Pad.PlayerDirection = Heading.Right;
        _walking.WaitUntil(() => _gym.Sliding, "the character isn't pushed");
        Press(Shortcut.Way);

        Assert.That(Heard, Is.EqualTo("Ahora no"));
    }

    [TestCase(Shortcut.Way)]
    [TestCase(Shortcut.Walk)]
    public void MotionThatCantBeReadIsSaid(Shortcut key)
    {
        Show("@ii.G");
        _places.ForgetTheMotion();

        Press(key);

        Assert.That(Heard, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void NothingIsHeldWhileTheCharacterSlides()
    {
        Show("@irrriiiiii.iiG");

        Press(Shortcut.Walk);
        var topSpeed = 0;
        for (var frame = 0; _tool.Pad.Holding || frame < 10; frame++)
        {
            Assert.That(frame, Is.LessThan(600), "the walk doesn't end");
            _walking.Frame();
            topSpeed = System.Math.Max(topSpeed, _gym.Speed);
            if (_gym.Sliding)
            {
                Assert.That((_tool.Pad.Holding, _tool.Pad.Wanted), Is.EqualTo((true, (Heading?)null)), $"held in frame {frame}");
            }
        }

        Assert.That(topSpeed, Is.EqualTo(3));
        Assert.That(Heard, Is.EqualTo("Has llegado"));
    }

    [Test]
    public void AStateLoadedDuringASlideEndsTheWalkInSilence()
    {
        Show("@iiiiii.G");

        Press(Shortcut.Walk);
        _walking.WaitUntil(() => _places.X >= X + 4, "the character doesn't slide");
        _places.StandAt(X, Z);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard, Is.EqualTo("Caminando hasta Chica"));
    }

    [Test]
    public void GDuringASlideOfTheWalkSaysNotNowAndTheWalkGoesOn()
    {
        Show("@iiiiii.G");

        Press(Shortcut.Walk);
        _walking.WaitUntil(() => _gym.SlidesTowards is not null, "the character doesn't slide");
        Press(Shortcut.Way);
        Assert.That(Heard, Is.EqualTo("Ahora no"));
        _walking.WalkToTheEnd();

        Assert.That(_places.PlayerObject, Is.EqualTo((X + 7, Z)));
        Assert.That(Heard, Is.EqualTo("Has llegado"));
    }

    [Test]
    public void MotionThatCantBeReadDuringTheWalkEndsItSayingSo()
    {
        Show("@iiiiii.G");

        Press(Shortcut.Walk);
        _walking.WaitUntil(() => _gym.SlidesTowards is not null, "the character doesn't slide");
        _frames.BeforeTheToolLooks = _places.ForgetTheMotion;
        _walking.Frame();

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    private string Heard => _tool.Speech.Said.Last().Text;

    private void Press(Shortcut shortcut) => _tool.Press(shortcut, held: false);

    private void Show(string floor)
    {
        var rows = floor.Split('\n');
        var tiles = (from row in Enumerable.Range(0, rows.Length)
                     from column in Enumerable.Range(0, rows[row].Length)
                     select (Character: rows[row][column], At: (X: X + column, Z: Z + row))).ToList();
        _gym.ShowFloor(floor.Replace('o', 'i'), (X, Z), tiles.Single(each => each.Character == '@').At);
        foreach (var (_, at) in tiles.Where(each => each.Character == 'o'))
        {
            _gym.AddSnowball(at.X, at.Z);
        }
    }
}
