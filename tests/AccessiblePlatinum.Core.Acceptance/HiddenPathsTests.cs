using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the game may hold that the scenarios don't show: on a map with a hidden path, land
/// that can't be read (plan core/st-25, section 2; review R14).
/// </summary>
public sealed class HiddenPathsTests
{
    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private PlacesGame _places = null!;

    [SetUp]
    public void StartTheToolOnRoute214()
    {
        var memory = new FakeMemory();
        memory.WriteRomHeader("CPUS", 0);
        _speech = new FakeSpeech();
        _tool = new ToolSession();
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory));
        _tool.Game = GameSession.Start(memory, new FakeRom(), _speech, new FakeTouchScreen(), "C", "es");
        var route214 = GameDoors.Maps["ROUTE_214"];
        _places.Show(route214.Number, route214.Doors, 730, 737);
    }

    [Test]
    public void LandThatCantBeReadIsSaidAndTheSelectionStays()
    {
        // The second place, so a lost selection, which starts again at the nearest, can't pass.
        Press(Shortcut.NextPlace);
        Press(Shortcut.NextPlace);
        var selected = _speech.Said.Last().Text;

        _places.SetMapMatrixReadable(false);
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _places.SetMapMatrixReadable(true);
        Press(Shortcut.SelectedPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(selected));
    }

    [Test]
    public void DoorsThatCantBeReadAreSaidAndTheSelectionStays()
    {
        Press(Shortcut.NextPlace);
        Press(Shortcut.NextPlace);
        var selected = _speech.Said.Last().Text;

        _places.SetDoorsReadable(false);
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _places.SetDoorsReadable(true);
        Press(Shortcut.SelectedPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(selected));
    }

    private void Press(Shortcut shortcut) => _tool.Game!.Press(shortcut, held: false);
}
