using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the furnishings of a map may do that the scenarios don't show: how the sides of a tile's behaviour and of its
/// bg events combine, the numbering, which cells are read, and the way to a PC (plan core/st-40, section 5).
/// </summary>
public sealed class FurnishingTests
{
    // Where the player stands: a made-up Lake Verity, with no doors, so only the furnishings are heard.
    private const int X = 170;
    private const int Z = 860;
    private const int Facing = 0;
    private const int East = 1;
    private const int AllSides = 4;
    private const int WallSign = 1;
    private const int HiddenItem = 2;

    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;
    private int _lakeVerity;

    [SetUp]
    public void StartTheToolOnLakeVerity()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        _speech = _tool.Speech;
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory), new SaveData(memory));
        _map = new DrawnMap(_places, _tool.Rom);
        _lakeVerity = GameDoors.Maps["LAKE_VERITY"].Number;
        _tool.Start();
    }

    [Test]
    public void TheSidesOfABgEventJoinThoseOfTheBehaviour()
    {
        Show("###\n@P#\n###");
        Choose();
        Assert.That(Press(Shortcut.Way), Is.EqualTo("No hay camino"), "a PC is only examined from below");

        // A PC the game names (Pokétch Company's third floor, bg event 0, examined facing east) adds the side to its left.
        Show("###\n@P#\n###", GameDoors.Maps["POKETCH_CO_3F"].Number);
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, Facing, East) });
        Choose();
        Assert.That(Press(Shortcut.Way), Is.EqualTo("1 a la derecha"));
    }

    [Test]
    public void ABgEventThatIsNoFurnishingTakesItsSidesAway()
    {
        Show("@t");
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, Facing, AllSides) });
        Assert.That(Choose(), Is.EqualTo("Aparatos y muebles, 0"));

        // A wall sign takes the side it names away as a facing event does: the one side the player's tile has.
        Show("@t");
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, WallSign, East) });
        Assert.That(Press(Shortcut.CurrentCategory), Is.EqualTo("Aparatos y muebles, 1"), "the trash can keeps its other sides");
        Assert.That(Press(Shortcut.Way), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void AHiddenItemChangesNothing()
    {
        Show("@t");
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, HiddenItem, AllSides) });
        Assert.That(Choose(), Is.EqualTo("Aparatos y muebles, 1"));
        Assert.That(Press(Shortcut.Way), Is.EqualTo("1 a la derecha"));
    }

    [Test]
    public void TheNumbersGoFromLeftToRightAndInTheSameColumnFromTopToBottom()
    {
        Show("..b\n...\n..b\n...\n.@.");
        Choose();
        Assert.That(
            new[] { Press(Shortcut.NextPlace), Press(Shortcut.NextPlace) },
            Is.EqualTo(new[] { "Estantería 2, 1 a la derecha, 2 arriba", "Estantería 1, 1 a la derecha, 4 arriba" }));
    }

    [Test]
    public void TheFurnishingsAreReadAgainOnAnotherMapWithTheirNumbersStartingAgain()
    {
        Show("..b\n...\n..b\n...\n.@.");
        Choose();
        Assert.That(Press(Shortcut.NextPlace), Does.StartWith("Estantería 2"));

        Show("b@");
        _places.GoTo(GameDoors.Maps["ROUTE_205_SOUTH"].Number, System.Array.Empty<GameDoor>(), X, Z);
        Show("..b\n.@.", GameDoors.Maps["CANALAVE_CITY"].Number);
        Assert.That(Press(Shortcut.CurrentCategory), Is.EqualTo("Aparatos y muebles, 1"));
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Estantería, 1 a la derecha, 1 arriba"));
    }

    [Test]
    public void SeveralBgEventsAreReadEachAtItsOwnIndex()
    {
        // Veilstone's Gym names its bg events 2, 3 and 4 as posters; the ones before are hidden items of nowhere.
        Show("###\n.@.", GameDoors.Maps["VEILSTONE_CITY_GYM"].Number);
        _places.SetBgEvents(new[]
        {
            new GameBgEvent(0, 0, HiddenItem, Facing),
            new GameBgEvent(0, 0, HiddenItem, Facing),
            new GameBgEvent(X - 1, Z - 1, Facing, Facing),
            new GameBgEvent(X, Z - 1, WallSign, Facing),
            new GameBgEvent(X + 1, Z - 1, Facing, Facing),
        });
        // The three posters touch, so they are one furnishing, heard at the middle one, the nearest tile.
        Assert.That(Choose(), Is.EqualTo("Aparatos y muebles, 1"));
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Póster, 1 arriba"));
    }

    [Test]
    public void ACellOfAnotherMapIsNotRead()
    {
        Show("P@");
        _places.SetCellMap(X / 32, Z / 32, 999);
        Assert.That(Choose(), Is.EqualTo("Aparatos y muebles, 0"));
    }

    [Test]
    public void TheWayToAPcNeverEndsBesideIt()
    {
        Show("...\n.P@\n...");
        Choose();
        Assert.That(Press(Shortcut.Way), Is.EqualTo("1 abajo, 1 a la izquierda, 1 arriba"));
    }

    // The sides a dir allows (generated/bg_event_dirs.txt): the player's tile is the one side open to the wall tile, which
    // a PC of Pokétch Company's third floor (bg event 0) names.
    [TestCase(0, "#\n@", 0, -1, "1 arriba")]
    [TestCase(1, "@#", 1, 0, "1 a la derecha")]
    [TestCase(2, "#@", -1, 0, "1 a la izquierda")]
    [TestCase(3, "@\n#", 0, 1, "1 abajo")]
    [TestCase(5, "@#", 1, 0, "1 a la derecha")]
    [TestCase(6, "#\n@", 0, -1, "1 arriba")]
    public void ABgEventsDirIsTheSideThePlayerFaces(int dir, string drawing, int dx, int dz, string way)
    {
        Show(drawing, GameDoors.Maps["POKETCH_CO_3F"].Number);
        _places.SetBgEvents(new[] { new GameBgEvent(X + dx, Z + dz, Facing, dir) });
        Choose();
        Assert.That(Press(Shortcut.Way), Is.EqualTo(way));
    }

    [Test]
    public void ADirTheGameDoesntUseAllowsNoSide()
    {
        Show("@#", GameDoors.Maps["POKETCH_CO_3F"].Number);
        _places.SetBgEvents(new[] { new GameBgEvent(X + 1, Z, Facing, 0xA5A5) });
        Assert.That(Choose(), Is.EqualTo("Aparatos y muebles, 0"));
    }

    // The player stands on the "@" of the drawing, on the tile (X, Z).
    private void Show(string drawing, int? map = null)
    {
        var rows = drawing.Replace("\r", string.Empty).Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('@'));
        _map.Show(drawing, map ?? _lakeVerity, (rows[row].IndexOf('@'), row), (X, Z));
    }

    // Shift+L until the category of the furnishings, which says how many there are.
    private string Choose()
    {
        for (var presses = 0; presses < 10; presses++)
        {
            if (Press(Shortcut.NextCategory).StartsWith("Aparatos y muebles, ", System.StringComparison.Ordinal))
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
