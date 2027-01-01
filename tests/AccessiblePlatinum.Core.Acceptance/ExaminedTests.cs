using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the things to interact with may do that the scenarios don't show: which objects are things, which events the
/// table names, and the spots of Rotom's room (plan core/st-82, section 5).
/// </summary>
public sealed class ExaminedTests
{
    private const int X = 170;
    private const int Z = 860;
    private const int Book = 183;
    private const int AirVent = 182;
    private const int Door = 202;
    private const int RotomsRoom = 571;

    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        _speech = _tool.Speech;
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory), new SaveData(memory));
        _map = new DrawnMap(_places, _tool.Rom);
        _tool.Start();
    }

    [Test]
    public void AnObjectWithNothingBehindAOrFromANeighbourMapIsNoThing()
    {
        Show();
        _places.AddObject(Book, X + 1, Z, 1, script: 0);
        _places.AddObject(AirVent, X + 2, Z, 1, script: 0xFFFF);

        Assert.That(Choose(), Is.EqualTo("Para interactuar, 0"));
    }

    // The looks of a thing that the scenarios don't put on a map: there the cave painting is bg events, and the painting
    // remains are the other of its two looks.
    [TestCase(203, "Pintura rupestre")]
    [TestCase(251, "Restos de pintura")]
    public void AnObjectIsNamedByItsLooks(int looks, string name)
    {
        Show();
        _places.AddObject(looks, X + 1, Z, 1);
        Choose();

        Assert.That(Press(Shortcut.NextPlace), Does.StartWith(name + ", "));
    }

    [Test]
    public void TwoTouchingLeavesAreOneDoorAndTwoTouchingVentsAreTwo()
    {
        Show();
        _places.AddObject(Door, X + 1, Z, 1);
        _places.AddObject(Door, X + 2, Z, 1);
        _places.AddObject(AirVent, X - 1, Z, 1);
        _places.AddObject(AirVent, X - 2, Z, 1);

        Assert.That(Choose(), Is.EqualTo("Para interactuar, 3"));
    }

    [Test]
    public void ASpotSentOutOfTheRoomIsntHeard()
    {
        Show(RotomsRoom);
        _places.SetBgEvents(new[] { new GameBgEvent(4, 1, 0, 4), new GameBgEvent(X + 1, Z, 0, 4) });

        Assert.That(Choose(), Is.EqualTo("Para interactuar, 1"));
    }

    [Test]
    public void ASpotWithAnObjectOnItIsntHeardAndTheOthersKeepTheirNumber()
    {
        Show(RotomsRoom);
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, 0, 4), new GameBgEvent(X + 3, Z, 0, 4) });
        _places.AddObject(6, X + 1, Z, 1);
        Choose();

        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Hueco para aparato 2, 3 a la derecha"));
    }

    // The doors of ST-61's buildings: bg events of Canalave City, the Valley Windworks and the Survival Area.
    [TestCase("CANALAVE_CITY", 0)]
    [TestCase("VALLEY_WINDWORKS_OUTSIDE", 1)]
    [TestCase("SURVIVAL_AREA", 1)]
    public void ALockedDoorOfABuildingIsNoThing(string map, int index)
    {
        Show(GameDoors.Maps[map].Number);
        _places.SetBgEvents(Enumerable.Range(0, index + 1)
            .Select(i => i == index ? new GameBgEvent(X + 1, Z, 0, 4) : new GameBgEvent(0, 0, 2, 0))
            .ToList());

        Assert.That(Choose(), Is.EqualTo("Para interactuar, 0"));
    }

    // Each event of each map on a tile of its own: the things of ExaminedEvents (173) and the bg events that are
    // furnishings (113), which don't touch. A row or a furnishing's event lost changes the total.
    [Test]
    public void TheTablesNameEveryThingOfEveryMap()
    {
        Show();
        Choose();
        var total = 0;
        for (var map = 1; map < 600; map++)
        {
            _places.GoTo(map, System.Array.Empty<GameDoor>(), X, Z);
            _places.SetBgEvents(Enumerable.Range(0, 40).Select(i => new GameBgEvent(X + (2 * i), Z + 2, 0, 4)).ToList());
            var said = Press(Shortcut.CurrentCategory);
            total += int.Parse(said.Substring(said.LastIndexOf(' ') + 1));
        }

        Assert.That(total, Is.EqualTo(173 + 113));
    }

    private void Show(int? map = null) =>
        _map.Show("@.", map ?? GameDoors.Maps["LAKE_VERITY"].Number, (0, 0), (X, Z));

    // Shift+L until the category, which says how many there are.
    private string Choose()
    {
        for (var presses = 0; presses < 10; presses++)
        {
            if (Press(Shortcut.NextCategory).StartsWith("Para interactuar, ", System.StringComparison.Ordinal))
            {
                break;
            }
        }

        return _speech.Said.Last().Text;
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _speech.Said.Last().Text;
    }
}
