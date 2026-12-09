using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the map's Poké Balls may do that the scenarios don't show: which objects are heard, and how the numbers behave
/// (plan core/st-36, section 5; D1).
/// </summary>
public sealed class MapItemTests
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
        Choose(MessageId.MapItemsCategory);
    }

    [Test]
    public void APokeBallTheGameDoesntShowOrUseIsntHeard()
    {
        _places.AddObject(MapItemSteps.PokeBall, X, Z - 2, 1, shown: false);
        var gone = _places.AddObject(MapItemSteps.PokeBall, X, Z - 3, 1);
        _places.RemoveObject(gone);
        Assert.That(Count(), Is.EqualTo(0));
    }

    [Test]
    public void APersonIsntAMapItem()
    {
        _places.AddObject(6, X, Z - 2, 1);
        Assert.That(Count(), Is.EqualTo(0));
    }

    [Test]
    public void TheyAreNumberedFromLeftToRightAndInTheSameColumnFromTopToBottom()
    {
        _places.AddObject(MapItemSteps.PokeBall, X + 5, Z - 2, 1);
        _places.AddObject(MapItemSteps.PokeBall, X - 3, Z - 8, 1);
        _places.AddObject(MapItemSteps.PokeBall, X - 3, Z - 4, 1);
        Assert.That(GoThrough(3), Is.EqualTo(new[]
        {
            "Poké Ball 3, 5 a la derecha, 2 arriba",
            "Poké Ball 2, 3 a la izquierda, 4 arriba",
            "Poké Ball 1, 3 a la izquierda, 8 arriba",
        }));
    }

    [Test]
    public void OneSeenAfterTheOthersTakesItsPlaceAmongThem()
    {
        _places.AddObject(MapItemSteps.PokeBall, X - 3, Z - 4, 1);
        _places.AddObject(MapItemSteps.PokeBall, X + 5, Z - 2, 1);
        _places.AddObject(MapItemSteps.PokeBall, X, Z - 6, 1);
        Assert.That(GoThrough(3), Is.EqualTo(new[]
        {
            "Poké Ball 2, 6 arriba",
            "Poké Ball 1, 3 a la izquierda, 4 arriba",
            "Poké Ball 3, 5 a la derecha, 2 arriba",
        }));
    }

    [Test]
    public void TheNumbersStartAgainOnAnotherMap()
    {
        _places.AddObject(MapItemSteps.PokeBall, X - 3, Z - 4, 1);
        _places.AddObject(MapItemSteps.PokeBall, X + 5, Z - 2, 1);
        _places.GoTo(GameDoors.Maps["ROUTE_205_SOUTH"].Number, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(MapItemSteps.PokeBall, X + 5, Z - 2, 1);
        Assert.That(GoThrough(1), Is.EqualTo(new[] { "Poké Ball, 5 a la derecha, 2 arriba" }));
    }

    [Test]
    public void ObjectsThatCantBeReadAreSaidAndTheSelectionStays()
    {
        _places.AddObject(MapItemSteps.PokeBall, X, Z - 2, 1);
        Press(Shortcut.NextPlace);
        var selected = _speech.Said.Last().Text;

        _places.SetObjectsReadable(false);
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _places.SetObjectsReadable(true);
        Press(Shortcut.SelectedPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(selected));
    }

    [TestCase(Shortcut.PreviousPlace)]
    [TestCase(Shortcut.SelectedPlace)]
    [TestCase(Shortcut.NextPlace)]
    public void WhateverKeyFollowsAPickedUpSelectedPokeBallSaysTheNearest(Shortcut key)
    {
        var near = _places.AddObject(MapItemSteps.PokeBall, X, Z - 1, 1);
        _places.AddObject(MapItemSteps.PokeBall, X, Z - 5, 1);
        Press(Shortcut.NextPlace);
        _places.PickUpObject(near);
        Press(key);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Poké Ball 1, 5 arriba"));
    }

    [Test]
    public void OneThatAppearsLaterTakesItsPlaceAmongTheOthers()
    {
        _places.AddObject(MapItemSteps.PokeBall, X - 3, Z - 4, 1);
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Poké Ball, 3 a la izquierda, 4 arriba"));

        _places.AddObject(MapItemSteps.PokeBall, X + 5, Z - 2, 1);
        Press(Shortcut.SelectedPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Poké Ball 1, 3 a la izquierda, 4 arriba"));
    }

    private int Count()
    {
        Choose(MessageId.MapItemsCategory);
        return int.Parse(_speech.Said.Last().Text.Split(", ").Last());
    }

    private string[] GoThrough(int times)
    {
        var heard = new string[times];
        for (var each = 0; each < times; each++)
        {
            Press(Shortcut.NextPlace);
            heard[each] = _speech.Said.Last().Text;
        }

        return heard;
    }

    private void Choose(MessageId category)
    {
        var name = Messages.Text(category, "es");
        for (var presses = 0; presses < 10 && !_speech.Said.LastOrDefault().Text?.StartsWith(name + ", ", System.StringComparison.Ordinal) == true; presses++)
        {
            Press(Shortcut.NextCategory);
        }

        Press(Shortcut.CurrentCategory);
    }

    private void Press(Shortcut shortcut) => _tool.Press(shortcut, held: false);
}
