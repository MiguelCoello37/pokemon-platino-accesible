using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the map's objects may hold that the scenarios don't show: things that aren't people, and objects that can't
/// be read (plan core/st-35, section 5; D3, D6).
/// </summary>
public sealed class PeopleTests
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

    // A signpost, a Poké Ball, a boulder, a mailbox, a berry sprout and the invisible looks: things.
    [TestCase(91)]
    [TestCase(87)]
    [TestCase(84)]
    [TestCase(92)]
    [TestCase(4096)]
    [TestCase(8192)]
    public void AThingIsntAPerson(int looks)
    {
        _places.AddObject(looks, X, Z - 2, 1);
        Assert.That(PeopleCount(), Is.EqualTo(0));
    }

    // A girl, a person with no reviewed name, the assistant either way and a Pokémon: people.
    [TestCase(6)]
    [TestCase(27)]
    [TestCase(97)]
    [TestCase(0)]
    public void ALooksOfAPersonIsAPerson(int looks)
    {
        _places.AddObject(looks, X, Z - 2, 1);
        Assert.That(PeopleCount(), Is.EqualTo(1));
    }

    [Test]
    public void AnObjectTheGameDoesntShowOrUseIsntHeard()
    {
        _places.AddObject(6, X, Z - 2, 1, shown: false);
        var gone = _places.AddObject(6, X, Z - 3, 1);
        _places.RemoveObject(gone);
        Assert.That(PeopleCount(), Is.EqualTo(0));
    }

    [Test]
    public void ObjectsThatCantBeReadAreSaidAndTheSelectionStays()
    {
        _places.AddObject(6, X, Z - 2, 1);
        _places.AddObject(29, X, Z - 5, 1);
        Choose(MessageId.PeopleCategory);
        Press(Shortcut.NextPlace);
        Press(Shortcut.NextPlace);
        var selected = _speech.Said.Last().Text;

        _places.SetObjectsReadable(false);
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _places.SetObjectsReadable(true);
        Press(Shortcut.SelectedPlace);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(selected));
    }

    // Looks 0 to 275 are all the game's, generated/object_events_gfx.txt (criterion 3 of ST-47).
    [Test]
    public void EveryLooksOfAPersonHasAName()
    {
        var unnamed = new System.Collections.Generic.List<int>();
        var heard = 0;
        var person = PersonNames.Text(PersonNameId.Person, "es");
        for (var looks = 0; looks <= 275; looks++)
        {
            _places.Show(GameDoors.Maps["LAKE_VERITY"].Number, System.Array.Empty<GameDoor>(), X, Z);
            _places.AddObject(looks, X, Z - 2, 1);
            if (PeopleCount() == 1)
            {
                heard++;
                Press(Shortcut.NextPlace);
                if (_speech.Said.Last().Text.StartsWith(person + ",", System.StringComparison.Ordinal))
                {
                    unnamed.Add(looks);
                }
            }
        }

        Assert.That(unnamed, Is.Empty);
        // Every looks but the things: a person left out as a thing would lower the count.
        Assert.That(heard, Is.EqualTo(177), "looks heard");
    }

    // Map number, localID and looks of each character who shares their looks with ordinary people.
    [TestCase(115, 0, 7, "Tecla")]
    [TestCase(86, 32, 35, "Telma")]
    [TestCase(117, 6, 35, "Telma")]
    [TestCase(86, 6, 44, "Sr. Curiosidades")]
    [TestCase(370, 1, 62, "Fortuny")]
    [TestCase(205, 4, 62, "Sr. Fuego")]
    [TestCase(33, 16, 56, "Ruperto")]
    [TestCase(44, 2, 56, "Ruperto")]
    [TestCase(375, 0, 19, "Dr. Pisada")]
    [TestCase(170, 1, 13, "Regla")]
    [TestCase(158, 0, 13, "Olga")]
    [TestCase(364, 0, 18, "Abuela Ela")]
    [TestCase(499, 0, 20, "Meister")]
    [TestCase(11, 0, 13, "Felicity")]
    [TestCase(118, 0, 36, "Salomón")]
    [TestCase(422, 2, 30, "Roseanne")]
    [TestCase(54, 1, 8, "Amanda")]
    [TestCase(76, 0, 1, "Alfio")]
    public void ACharacterWhoSharesTheirLooksIsHeardByName(int map, int localId, int looks, string name)
    {
        _places.Show(map, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(looks, X, Z - 2, 1, localId: localId);
        Assert.That(FirstPerson(), Does.StartWith(name + ", "));
    }

    [Test]
    public void AnOrdinaryPersonOfTheSameLooksKeepsTheLooksNameAndIsNumberedWithoutTheNamed()
    {
        _places.Show(115, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(7, X, Z - 2, 1, localId: 0);
        _places.AddObject(7, X, Z - 5, 1, localId: 3);
        FirstPerson();
        Press(Shortcut.NextPlace);
        Assert.That(_speech.Said.Last().Text, Does.StartWith("Luchadora, "));
    }

    [Test]
    public void AThingWithTheLocalIdOfANamedPersonIsntHeard()
    {
        _places.Show(115, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(87, X, Z - 2, 1, localId: 0);
        Assert.That(PeopleCount(), Is.EqualTo(0));
    }

    [Test]
    public void APokemonWithTheLocalIdOfANamedPersonIsHeardByItsSpecies()
    {
        _tool.Rom.AddText(379, 412, 54, "Psyduck");
        _places.Show(115, System.Array.Empty<GameDoor>(), X, Z);
        _places.AddObject(74, X, Z - 2, 1, localId: 0);
        Assert.That(FirstPerson(), Does.StartWith("Psyduck, "));
    }

    private string FirstPerson()
    {
        Choose(MessageId.PeopleCategory);
        Press(Shortcut.NextPlace);
        return _speech.Said.Last().Text;
    }

    private int PeopleCount()
    {
        Choose(MessageId.PeopleCategory);
        return int.Parse(_speech.Said.Last().Text.Split(", ").Last());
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
