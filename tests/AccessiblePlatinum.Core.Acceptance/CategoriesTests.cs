using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the scenarios of the categories don't show: the memory failing between two presses, and a path the game opens (plan core/st-26, section 5).</summary>
public sealed class CategoriesTests
{
    private FakeMemory _memory = null!;
    private FakeSpeech _speech = null!;
    private PlacesGame _places = null!;
    private GameSession _game = null!;

    [SetUp]
    public void StartTheTool()
    {
        _memory = new FakeMemory();
        _memory.WriteRomHeader("CPUS", 0);
        _speech = new FakeSpeech();
        var tool = new ToolSession();
        _places = new PlacesGame(_memory, new GameFrames(_memory, tool), new FieldSystem(_memory));
        _game = GameSession.Start(_memory, new FakeRom(), _speech, new FakeTouchScreen(), "C", "es");
        tool.Game = _game;
    }

    // Plan core/st-26, D1: the player hears no new category, so none is set. The house is the second
    // entry of "Todos", after Route 201: a selection cleared would be heard as the route.
    [Test]
    public void WithTheMemoryUnreadableShiftLKeepsTheCategoryAndWhatIsSelected()
    {
        var twinleaf = GameDoors.Maps["TWINLEAF_TOWN"];
        _places.Show(twinleaf.Number, twinleaf.Doors, 116 - 4, 875 - 5);
        Press(Shortcut.NextPlace);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Casa 1, 4 a la derecha, 5 abajo"));
        _memory.Readable = false;

        Assert.That(Press(Shortcut.NextCategory), Is.EqualTo("No puedo leer la memoria del juego"));

        _memory.Readable = true;
        Assert.That(Press(Shortcut.CurrentCategory), Is.EqualTo("Todos, 5"));
        Assert.That(Press(Shortcut.SelectedPlace), Is.EqualTo("Casa 1, 4 a la derecha, 5 abajo"));
    }

    // Near Spring Path, on the land that tells it open (plan core/st-25, section 1).
    [Test]
    public void AHiddenPathCountsOnceTheGameOpensIt()
    {
        var route214 = GameDoors.Maps["ROUTE_214"];
        _places.Show(route214.Number, route214.Doors, 737, 706);
        var hidden = Count(Press(Shortcut.NextCategory));

        _places.SetLand(23, 22, 161);

        Assert.That(Count(Press(Shortcut.CurrentCategory)), Is.EqualTo(hidden + 1));
    }

    private static int Count(string heard) => int.Parse(heard.Split(", ").Last());

    private string Press(Shortcut shortcut)
    {
        _game.Press(shortcut, held: false);
        return _speech.Said.Last().Text;
    }
}
