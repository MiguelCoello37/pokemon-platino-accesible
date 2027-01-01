using System;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the Hearthome Gym's saved game may hold that the scenarios don't show: when there is no blue tile, and the order
/// of what a walk to it says (plan core/st-71, sections 2 and 5).
/// </summary>
[TestFixture]
public sealed class HearthomeGymTests
{
    private const int GymFeatures = 2;
    private const string FirstRoom = "HEARTHOME_CITY_GYM_TRAINER_ROOM_1";

    // Where the player stands in the first room, and the tile asked for: both inside it, the tile 3 steps up.
    private const int X = 6;
    private const int Z = 6;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private SaveData _save = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        _save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), _save);
        _map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, _map, _tool.Pad, frames);
        _tool.Start();
    }

    // A buffer that isn't the gym's, isn't set up, names a door of the other room, or puts the tile out of the room.
    [TestCase(1, 1, 0, X, Z - 3, TestName = "OtherFeatures")]
    [TestCase(GymFeatures, 0, 0, X, Z - 3, TestName = "NotInitialized")]
    [TestCase(GymFeatures, 1, 3, X, Z - 3, TestName = "DoorOfTheOtherRoom")]
    [TestCase(GymFeatures, 1, 0, 0, Z - 3, TestName = "TileLeftOfTheRoom")]
    [TestCase(GymFeatures, 1, 0, X, 2, TestName = "TileInTheRowOfDoors")]
    public void ABufferThatIsntThisRoomsPuzzleIsNoBlueTile(int id, int initialized, int door, int x, int z)
    {
        _save.SetMapFeatures(id, new[] { initialized, door, x, z }.SelectMany(value => BitConverter.GetBytes((short)value)).ToArray());
        _places.Show(GameDoors.Maps[FirstRoom].Number, Array.Empty<GameDoor>(), X, Z);

        _tool.Press(Shortcut.NextPlace, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.NoPlaces, "es")));
    }

    [Test]
    public void OutsideTheTrainerRoomsTheSavedGamesPuzzleIsNotRead()
    {
        _save.SetMapFeatures(GymFeatures, new[] { 1, 0, X, Z - 3 }.SelectMany(value => BitConverter.GetBytes((short)value)).ToArray());
        _places.Show(GameDoors.Maps["HEARTHOME_CITY_GYM_ENTRANCE_ROOM"].Number, Array.Empty<GameDoor>(), X, Z);

        _tool.Press(Shortcut.NextPlace, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.NoPlaces, "es")));
    }

    [Test]
    public void ATrainerRoomsPuzzleThatCantBeReadIsMemoryThatCantBeRead([Values(Shortcut.NextPlace, Shortcut.Way)] Shortcut shortcut)
    {
        _map.Show("D\n.\n.\n@", GameDoors.Maps[FirstRoom].Number, (0, 3), (X, Z));
        _save.ForgetTheMapFeatures();

        _tool.Press(shortcut, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("No puedo leer la memoria del juego"));
    }

    // The mark waits for "You're there" when the walk goes to the tile itself (plan core/st-71, D1).
    [Test]
    public void AWalkToTheBlueTileSaysTheArrivalBeforeTheMark()
    {
        _save.SetMapFeatures(GymFeatures, new[] { 1, 2, X, Z - 3 }.SelectMany(value => BitConverter.GetBytes((short)value)).ToArray());
        _map.Show(".\n.\n.\n@", GameDoors.Maps[FirstRoom].Number, (0, 3), (X, Z));

        _tool.Press(Shortcut.Walk, held: false);
        _walking.WalkToTheEnd();

        var heard = _tool.Speech.Said.Select(said => said.Text).TakeLast(2).ToList();
        Assert.That(heard, Is.EqualTo(new[] { "Has llegado", "Baldosa azul: triángulo" }));
    }

    // On a walk elsewhere the mark is said at once, without stopping the walk.
    [Test]
    public void AWalkPastTheBlueTileSaysTheMarkAndGoesOn()
    {
        _save.SetMapFeatures(GymFeatures, new[] { 1, 1, X, Z - 1 }.SelectMany(value => BitConverter.GetBytes((short)value)).ToArray());
        _map.Show("D\n.\n.\n.\n@", GameDoors.Maps[FirstRoom].Number, (0, 4), (X, Z));

        _tool.Press(Shortcut.NextPlace, held: false);
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith("Puerta"), "the door is the selected place");
        _tool.Press(Shortcut.Walk, held: false);
        _walking.WalkToTheEnd();

        var heard = _tool.Speech.Said.Select(said => said.Text).ToList();
        Assert.That(heard, Does.Contain("Baldosa azul: cuadrado"));
        Assert.That(heard.IndexOf("Baldosa azul: cuadrado"), Is.LessThan(heard.IndexOf("Has llegado")));
    }
}
