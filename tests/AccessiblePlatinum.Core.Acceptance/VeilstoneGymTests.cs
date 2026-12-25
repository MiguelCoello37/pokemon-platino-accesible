using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the Veilstone Gym's bags and tyres may do that the scenarios don't show (plan core/st-73, section 5).</summary>
public sealed class VeilstoneGymTests
{
    // Where a hit sends a bag from each tile, with no tyres, as left, right, up and down: the game's rule over its own
    // table (sVeilstoneTileBehaviors). A tile not listed has a bag that doesn't move.
    private static readonly string[] Reaches =
    {
        "8,6:0,0,0,1 9,6:0,0,0,1 10,6:0,0,0,1 11,6:0,0,0,1 12,6:0,0,0,1 13,6:0,0,0,1 14,6:0,0,0,1 15,6:0,0,0,1 16,6:0,0,0,1 17,6:0,0,0,1",
        "18,6:0,0,0,1 19,6:0,0,0,1 20,6:0,0,0,1 21,6:0,0,0,1 7,7:0,4,0,0 8,7:0,3,0,0 9,7:1,2,0,0 10,7:2,1,0,0 11,7:3,10,0,0 12,7:1,9,0,0",
        "13,7:2,8,0,0 14,7:3,7,0,0 15,7:4,6,0,0 16,7:5,5,0,0 17,7:6,4,0,0 18,7:7,3,0,0 19,7:8,2,0,0 20,7:9,1,0,0 21,7:10,0,0,0 22,7:11,0,0,0",
        "8,8:0,0,1,0 9,8:0,0,1,0 10,8:0,0,1,0 11,8:0,0,1,0 12,8:0,0,1,0 13,8:0,0,1,0 14,8:0,0,1,0 15,8:0,0,1,0 16,8:0,0,1,0 17,8:0,0,1,0",
        "18,8:0,0,1,0 19,8:0,0,1,0 20,8:0,0,1,0 21,8:0,0,1,0 3,9:0,0,0,5 9,9:0,0,0,1 10,9:0,0,0,1 11,9:0,0,0,1 12,9:0,0,0,1 13,9:0,0,0,1",
        "14,9:0,0,0,1 15,9:0,0,0,1 16,9:0,0,0,1 17,9:0,0,0,1 18,9:0,0,0,1 2,10:0,1,0,0 3,10:0,0,0,4 4,10:1,0,0,0 8,10:0,5,0,0 9,10:0,4,0,0",
        "10,10:1,3,0,0 11,10:2,2,0,0 12,10:3,1,0,0 13,10:4,3,0,0 14,10:1,2,0,0 15,10:2,1,0,0 16,10:3,2,0,0 17,10:1,1,0,0 18,10:2,0,0,0 19,10:3,0,0,0",
        "23,10:0,0,0,17 2,11:0,1,0,0 3,11:0,0,1,3 4,11:1,0,0,11 5,11:0,0,0,1 6,11:0,0,0,1 7,11:0,0,0,1 9,11:0,0,1,0 10,11:0,0,1,0 11,11:0,0,1,0",
        "12,11:0,0,1,0 13,11:0,0,1,0 14,11:0,0,1,0 15,11:0,0,1,0 16,11:0,0,1,0 17,11:0,0,1,0 18,11:0,0,1,0 20,11:0,0,0,6 22,11:0,1,0,0 23,11:0,0,0,16",
        "24,11:1,0,0,0 2,12:0,1,0,0 3,12:0,0,2,2 4,12:0,3,0,10 5,12:1,2,0,0 6,12:2,1,0,0 7,12:3,0,0,0 8,12:4,0,0,0 19,12:0,1,0,0 20,12:0,0,0,5",
        "21,12:1,0,0,0 22,12:0,1,0,0 23,12:0,0,1,15 24,12:1,0,0,0 2,13:0,1,0,0 3,13:0,0,3,1 4,13:1,0,1,9 5,13:2,0,1,1 6,13:0,0,1,1 7,13:0,0,1,1",
        "19,13:0,1,0,0 20,13:0,0,1,4 21,13:1,0,0,0 22,13:0,1,0,0 23,13:0,0,2,14 24,13:1,0,0,0 2,14:0,5,0,0 3,14:0,4,4,0 4,14:1,3,2,8 5,14:2,2,0,0",
        "6,14:3,1,0,0 7,14:4,0,0,0 8,14:5,0,0,0 19,14:0,1,0,0 20,14:0,0,2,3 21,14:1,0,0,0 22,14:0,1,0,0 23,14:0,0,3,13 24,14:1,0,0,0 3,15:0,1,5,0",
        "4,15:0,0,3,7 5,15:1,0,1,0 6,15:0,0,1,0 7,15:0,0,1,0 19,15:0,1,0,0 20,15:0,0,3,2 21,15:1,0,0,5 22,15:0,1,0,0 23,15:0,0,4,12 24,15:1,0,0,0",
        "3,16:0,1,0,4 4,16:0,0,4,6 5,16:1,0,0,1 6,16:0,0,0,1 7,16:0,0,0,1 8,16:0,0,0,4 19,16:0,1,0,0 20,16:0,0,4,1 21,16:1,0,0,4 22,16:2,1,0,0",
        "23,16:0,0,5,11 24,16:1,0,0,0 2,17:0,6,0,0 3,17:0,5,0,3 4,17:1,4,5,5 5,17:2,3,0,0 6,17:3,2,0,0 7,17:4,1,0,0 8,17:5,0,0,3 9,17:6,0,0,0",
        "19,17:0,1,0,0 20,17:0,0,5,0 21,17:1,0,1,3 22,17:2,1,0,0 23,17:0,0,6,10 24,17:1,0,0,0 2,18:0,2,0,0 3,18:0,1,1,2 4,18:1,0,6,4 5,18:2,0,1,0",
        "6,18:0,0,1,0 7,18:0,1,1,0 8,18:0,0,1,2 9,18:1,0,0,0 20,18:0,1,6,0 21,18:0,0,2,2 22,18:1,1,0,0 23,18:0,0,7,9 24,18:1,0,0,0 2,19:0,2,0,0",
        "3,19:0,1,2,1 4,19:1,0,7,3 5,19:2,0,0,1 6,19:0,0,0,1 7,19:0,1,0,1 8,19:0,0,2,1 9,19:1,0,0,0 20,19:0,1,0,0 21,19:0,0,3,1 22,19:1,1,0,0",
        "23,19:0,0,8,8 24,19:1,0,0,0 2,20:0,6,0,0 3,20:0,5,3,0 4,20:1,4,8,2 5,20:2,3,0,0 6,20:3,2,0,0 7,20:4,1,0,0 8,20:5,0,3,0 9,20:6,0,0,0",
        "20,20:0,1,0,0 21,20:0,0,4,4 22,20:1,1,0,0 23,20:0,0,9,7 24,20:1,0,0,0 3,21:0,1,4,0 4,21:0,0,9,1 5,21:1,0,1,0 6,21:0,0,1,0 7,21:0,0,1,0",
        "8,21:0,0,4,0 20,21:0,1,0,0 21,21:0,0,1,3 22,21:1,1,0,0 23,21:0,0,10,6 24,21:1,0,0,0 3,22:0,1,0,0 4,22:0,0,10,0 5,22:1,0,0,0 20,22:0,1,0,0",
        "21,22:0,0,2,2 22,22:1,1,0,0 23,22:0,0,11,5 24,22:1,0,0,0 4,23:0,0,11,0 20,23:0,1,0,0 21,23:0,0,3,1 22,23:1,1,0,0 23,23:0,0,12,4 24,23:1,0,0,0",
        "20,24:0,1,0,0 21,24:0,0,4,0 22,24:1,1,0,0 23,24:0,0,13,3 24,24:1,0,0,0 15,25:0,0,0,1 16,25:0,0,0,1 17,25:0,0,0,1 18,25:0,0,0,1 19,25:0,0,0,1",
        "21,25:0,0,5,0 22,25:0,1,0,0 23,25:0,0,14,2 24,25:1,0,0,0 14,26:0,5,0,0 15,26:0,4,0,0 16,26:1,3,0,0 17,26:2,2,0,0 18,26:3,1,0,0 19,26:4,0,0,0",
        "20,26:5,0,0,0 22,26:0,1,0,0 23,26:0,0,15,1 24,26:1,0,0,0 15,27:0,0,1,0 16,27:0,0,1,0 17,27:0,0,1,0 18,27:0,0,1,0 19,27:0,0,1,0 22,27:0,1,0,0",
        "23,27:0,0,16,0 24,27:1,0,0,0 23,28:0,0,17,0",
    };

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
        var expected = Reaches.SelectMany(line => line.Split(' ')).ToDictionary(
            each => each.Split(':')[0],
            each => each.Split(':')[1].Split(',').Select(int.Parse).ToArray());
        var wrong = new List<string>();
        for (var z = 0; z < 32; z++)
        {
            for (var x = 0; x < 32; x++)
            {
                _gym.Show(x - 1, z);
                _gym.AddBag(x, z);
                var reach = expected.GetValueOrDefault($"{x},{z}", new int[4]);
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
