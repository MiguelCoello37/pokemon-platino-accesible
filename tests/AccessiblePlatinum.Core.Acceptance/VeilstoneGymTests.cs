using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the Veilstone Gym's bags and tyres may do that the scenarios don't show (plan core/st-73, section 5).</summary>
public sealed class VeilstoneGymTests
{
    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;
    private VeilstoneGymGame _gym = null!;

    [SetUp]
    public void SetUpTheGym() => Start();

    [Test]
    public void EveryTileSendsABagAsFarAsTheGameDoes()
    {
        var wrong = new List<string>();
        for (var z = 0; z < 32; z++)
        {
            for (var x = 0; x < 32; x++)
            {
                _gym.Show(x - 1, z);
                _gym.AddBag(x, z);
                var reach = VeilstoneGymRails.ReachFrom(x, z);
                var moves = string.Join(", ", new[] { "izquierda", "derecha", "arriba", "abajo" }
                    .Select((way, i) => reach[i] == 0 ? null : $"{way} {reach[i]}")
                    .Where(move => move is not null));
                var sentence = "Saco de boxeo, 1 a la derecha. " + (moves.Length == 0 ? "No se mueve" : "Se mueve: " + moves);
                var heard = Press(Shortcut.NextPlace);
                if (heard != sentence)
                {
                    wrong.Add($"{x},{z}: {heard} / {sentence}");
                }
            }
        }

        Assert.That(wrong, Is.Empty);
    }

    // Turning while still moving would hit the bag: the walk comes to rest first (D5).
    [TestCase(false)]
    [TestCase(true)]
    public void AWalkThatTurnsToABagDoesntHitIt(bool running)
    {
        _walking.HasRunningShoes = running;
        _map.Show("#.S\n@.#", VeilstoneGymGame.Map, (0, 1), (13, 27), new Dictionary<char, ushort> { ['S'] = 0 });
        _gym.AddBag(15, 26);
        _gym.Sends((15, 26), Heading.Right, 4);

        WalkToTheNearest();

        Assert.That(_gym.BagTile((15, 26)), Is.EqualTo((15, 26)));
        Assert.That(_places.PlayerObject, Is.EqualTo((14, 26)));
        Assert.That(_places.PlayerFacing, Is.EqualTo(3), "facing the bag");
        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Has llegado"));
    }

    [Test]
    public void AWalkToTyresEndsFacingThem()
    {
        _map.Show("#.S\n@.#", VeilstoneGymGame.Map, (0, 1), (13, 27), new Dictionary<char, ushort> { ['S'] = 0 });
        _gym.AddTyres(15, 26);

        WalkToTheNearest();

        Assert.That(_places.PlayerObject, Is.EqualTo((14, 26)));
        Assert.That(_places.PlayerFacing, Is.EqualTo(3), "facing the tyres");
        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Has llegado"));
    }

    // The game adds an object for the camera while a bag travels far.
    [Test]
    public void TheCamerasObjectIsntAnObstacle()
    {
        _gym.Show(14, 26);
        _places.AddObject(VeilstoneGymGame.Looks, 16, 26, facing: 1, shown: false, localId: 0);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo(Messages.Text(MessageId.NoPlaces, "es")));
    }

    [Test]
    public void ObjectsOfAnotherMapWithTheSameLocalIdArentHeard()
    {
        _places.Show(GameDoors.Maps["LAKE_VERITY"].Number, System.Array.Empty<GameDoor>(), 46, 40);
        _places.AddObject(VeilstoneGymGame.Looks, 46, 38, facing: 1, shown: false, localId: VeilstoneGymGame.LocalId, data: 1);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo(Messages.Text(MessageId.NoPlaces, "es")));
    }

    [Test]
    public void AnotherTaskInTheGymSaysNothing()
    {
        ShowOneBag();
        _gym.AddBag(18, 26);
        _places.PlayerFacing = 3;
        var said = _tool.Speech.Said.Count;
        // A task with data like a hit's, but of a tile that isn't the one in front of the player.
        _gym.TryHit(18, 26, Heading.Right);
        _walking.Frames(10);
        Assert.That(_tool.Speech.Said.Count, Is.EqualTo(said));
    }

    [TestCase(20)]
    [TestCase(150)]
    public void AFrameThatCantBeReadDuringAHitIsLetGo(int after)
    {
        ShowOneBag();
        // With tyres, what the bag travelled waits for them to go, after the bag has left its tile.
        _gym.AddTyres(20, 26);
        _gym.Sends((15, 26), Heading.Right, 4);
        _places.PlayerFacing = 3;
        _walking.Frames(3);
        _gym.TryHit(15, 26, Heading.Right);
        _walking.Frames(after);
        _places.SetObjectsReadable(false);
        _places.SetObjectsReadable(true);
        while (_gym.Hitting)
        {
            _walking.Frame();
        }

        Assert.That(_tool.Speech.Said.Count(said => said.Text == "Saco de boxeo, 4 a la derecha, neumáticos derribados"), Is.EqualTo(1));
    }

    [Test]
    public void AHitCutShortByALoadedStateSaysNothing()
    {
        ShowOneBag();
        _gym.Sends((15, 26), Heading.Right, 4);
        var said = _tool.Speech.Said.Count;
        _places.PlayerFacing = 3;
        Assert.That(_gym.TryHit(15, 26, Heading.Right), Is.True);
        _walking.Frames(20);
        _gym.CutShort();
        _walking.Frames(300);
        Assert.That(_tool.Speech.Said.Count, Is.EqualTo(said));
    }

    [Test]
    public void ASecondHitIsSaidAgain()
    {
        // A bag its rail doesn't let go to the right.
        _gym.Show(7, 20);
        _gym.AddBag(8, 20);
        _places.PlayerFacing = 3;
        for (var hit = 0; hit < 2; hit++)
        {
            _walking.Frames(3);
            _gym.TryHit(8, 20, Heading.Right);
            while (_gym.Hitting)
            {
                _walking.Frame();
            }
        }

        Assert.That(_tool.Speech.Said.Count(said => said.Text == "No se mueve"), Is.EqualTo(2));
    }

    [Test]
    public void AHitThatLeavesTheBagStillDoesntSilenceTheHint()
    {
        // Its rail doesn't let the bag on 15,26 go left.
        ShowTheGymOnComingIn(16, 26);
        _places.PlayerFacing = 2;
        var before = Press(Shortcut.Hint);
        _walking.Frames(3);
        Assert.That(_gym.TryHit(15, 26, Heading.Left), Is.True);
        _walking.Frames(20);

        Assert.That(Press(Shortcut.Hint), Is.EqualTo(before));
        Assert.That(before, Does.StartWith("Pista: "));
    }

    // The bag stops before the tyres it ran into go, and the game's task ends later still.
    [TestCase(150)]
    [TestCase(225)]
    public void NoHintUntilAHitIsOver(int after)
    {
        ShowTheGymOnComingIn(14, 26);
        _places.PlayerFacing = 3;
        _walking.Frames(3);
        _gym.TryHit(15, 26, Heading.Right);
        _walking.Frames(after);

        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.NotNow, "es")));
    }

    [Test]
    public void SomeoneInTheOnlyCorridorShutsTheWay()
    {
        _map.Show(".\n.\n.\n@", VeilstoneGymGame.Map, (0, 3), (12, 8));
        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.LeaderInReach, "es")));

        _map.Show(".\nG\n.\n@", VeilstoneGymGame.Map, (0, 3), (12, 8));
        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.NotNow, "es")));
    }

    [Test]
    public void TheFloorIsWalkedFromTheExitsOwnTile()
    {
        _map.Show(".\n@\nX", VeilstoneGymGame.Map, (0, 1), (12, 6));
        _places.PlayerObject = (12, 7);
        _places.MoveLocation(12, 7);
        _walking.Frames(1);

        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.LeaderInReach, "es")));
    }

    [Test]
    public void ObjectsThatCantBeReadAreSaidSo()
    {
        ShowTheGymOnComingIn(14, 26);
        _places.SetObjectsReadable(false);

        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void ACartridgeThatCantBeReadIsSaidSo()
    {
        ShowTheGymOnComingIn(14, 26);
        _tool.Rom.Readable = false;

        Assert.That(Press(Shortcut.Hint), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void TheSameGymGivesTheSameHintWithOrWithoutTheLeader()
    {
        ShowTheGymOnComingIn(14, 26);
        var first = Press(Shortcut.Hint);
        Assert.That(Press(Shortcut.Hint), Is.EqualTo(first));

        _places.AddObject(VeilstoneGymGame.Looks, 12, 4, facing: 1);
        Assert.That(Press(Shortcut.Hint), Is.EqualTo(first));
    }

    // The scenarios hear the gym in Spanish.
    [TestCase(MessageId.PunchingBag, "Punching bag")]
    [TestCase(MessageId.Tyres, "Tyres")]
    [TestCase(MessageId.ItMoves, "{0}. It moves: {1}")]
    [TestCase(MessageId.ItDoesntMove, "{0}. It doesn't move")]
    [TestCase(MessageId.DoesntMove, "It doesn't move")]
    [TestCase(MessageId.GoesLeft, "left {0}")]
    [TestCase(MessageId.GoesRight, "right {0}")]
    [TestCase(MessageId.GoesUp, "up {0}")]
    [TestCase(MessageId.GoesDown, "down {0}")]
    [TestCase(MessageId.UpToTyres, "{0} up to tyres")]
    [TestCase(MessageId.TyresKnockedDown, "{0}, tyres knocked down")]
    [TestCase(MessageId.GymHint, "Hint: {0}, hit it {1}")]
    [TestCase(MessageId.TowardsLeft, "left")]
    [TestCase(MessageId.TowardsRight, "right")]
    [TestCase(MessageId.TowardsUp, "up")]
    [TestCase(MessageId.TowardsDown, "down")]
    [TestCase(MessageId.LeaderInReach, "The way to the Leader is open")]
    public void TheWordingInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en", "{0}", "{1}"), Is.EqualTo(expected));

    private void Start()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), new SaveData(_tool.Memory));
        _map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, _map, _tool.Pad, frames);
        _gym = new VeilstoneGymGame(_places, _tool.Memory, _walking);
        _tool.Start();
    }

    private void ShowTheGymOnComingIn(int x, int z)
    {
        _gym.Show(x, z);
        _map.Show(VeilstoneGymFloor.WithThePlayerAt(x, z), VeilstoneGymGame.Map, (x, z), (x, z));
        foreach (var (bagX, bagZ) in VeilstoneGymSteps.Bags)
        {
            _gym.AddBag(bagX, bagZ);
        }

        foreach (var (tyresX, tyresZ) in VeilstoneGymSteps.Tyres)
        {
            _gym.AddTyres(tyresX, tyresZ);
        }

        _gym.SendsByTheRails();
        _walking.Frames(1);
    }

    private void ShowOneBag()
    {
        _gym.Show(14, 26);
        _gym.AddBag(15, 26);
    }

    private void WalkToTheNearest()
    {
        Press(Shortcut.Walk);
        _walking.WalkToTheEnd();
        _walking.Frames(300);
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
