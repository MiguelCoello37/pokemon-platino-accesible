using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the map's obstacles may do that the scenarios don't show: which objects are heard, and how the numbers behave
/// (plan core/st-37, section 5; D1).
/// </summary>
public sealed class ObstacleTests
{
    // Where the player stands on Lake Verity, with no doors on the map: only the objects are heard.
    private const int X = 46;
    private const int Z = 40;

    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private PlacesGame _places = null!;

    [SetUp]
    public void StartTheToolOnLakeVerity()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        _speech = _tool.Speech;
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory), new SaveData(memory));
        _tool.Start();
        _places.Show(GameDoors.Maps["LAKE_VERITY"].Number, System.Array.Empty<GameDoor>(), X, Z);
    }

    [Test]
    public void AnObstacleTheGameDoesntShowOrUseIsntHeard()
    {
        _places.AddObject(ObstacleSteps.RockToBreak, X, Z - 2, 1, shown: false);
        var gone = _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 3, 1);
        _places.RemoveObject(gone);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo(Messages.Text(MessageId.NoPlaces, "es")));
    }

    [Test]
    public void EachNameIsNumberedOnItsOwn()
    {
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 1, 1);
        _places.AddObject(ObstacleSteps.RockToPush, X, Z - 2, 1);
        _places.AddObject(ObstacleSteps.RockToPush, X, Z - 3, 1);
        Assert.That(
            new[] { Press(Shortcut.NextPlace), Press(Shortcut.NextPlace), Press(Shortcut.NextPlace) },
            Is.EqualTo(new[] { "Árbol para cortar, 1 arriba", "Roca para empujar 2, 2 arriba", "Roca para empujar 1, 3 arriba" }));
    }

    // Cut before any key: the frames already saw it.
    [Test]
    public void ATreeCutBeforeTheFirstPressStillCounts()
    {
        var near = _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 1, 1);
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 5, 1);
        _places.PickUpObject(near);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Árbol para cortar 1, 5 arriba"));
    }

    [Test]
    public void ObjectsThatCantBeReadAreSaidAndTheSelectionStays()
    {
        _places.AddObject(ObstacleSteps.RockToBreak, X, Z - 2, 1);
        var selected = Press(Shortcut.NextPlace);

        _places.SetObjectsReadable(false);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _places.SetObjectsReadable(true);
        Assert.That(Press(Shortcut.SelectedPlace), Is.EqualTo(selected));
    }

    [Test]
    public void ARockPushedPastAnotherKeepsItsNumber()
    {
        var left = _places.AddObject(ObstacleSteps.RockToPush, X, Z - 1, 1);
        _places.AddObject(ObstacleSteps.RockToPush, X + 2, Z - 5, 1);
        Press(Shortcut.NextPlace);
        _places.WalkObject(left, 3, 0);
        Assert.That(Press(Shortcut.SelectedPlace), Is.EqualTo("Roca para empujar 1, 3 a la derecha, 1 arriba"));
    }

    [Test]
    public void AfterTheSelectedOneIsBrokenTheNearestOfTheRestIsSaid()
    {
        var near = _places.AddObject(ObstacleSteps.RockToBreak, X, Z - 1, 1);
        _places.AddObject(ObstacleSteps.RockToBreak, X, Z - 9, 1);
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 5, 1);
        Press(Shortcut.NextPlace);
        _places.PickUpObject(near);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Árbol para cortar, 5 arriba"));
    }

    [Test]
    public void TheNumbersStartAgainOnAnotherMap()
    {
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 1, 1);
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 5, 1);
        _places.GoTo(GameDoors.Maps["ROUTE_205_SOUTH"].Number, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(ObstacleSteps.TreeToCut, X, Z - 2, 1);
        Assert.That(Press(Shortcut.NextPlace), Is.EqualTo("Árbol para cortar, 2 arriba"));
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _speech.Said.Last().Text;
    }
}
