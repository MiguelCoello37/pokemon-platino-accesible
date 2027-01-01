using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The sentence of when and where a Pokémon was met in the trainer's notes: which of the game's sixteen sentences it is,
/// how a message with values is made into one sentence, and the words it takes from the cartridge
/// (docs/implementation/pokemon-data-screen.md). Everything is heard through the notes, as the player does.
/// </summary>
public sealed class PokemonDataMetTests
{
    private const byte NotesPage = 1;
    private const string Unreadable = "No puedo leer la memoria del juego";

    private FakeSpeech _speech = null!;
    private PokemonDataGame _data = null!;

    [SetUp]
    public void StartTheTool()
    {
        var tool = ToolSession.WithNewFakes();
        _speech = tool.Speech;
        var frames = new GameFrames(tool.Memory, tool);
        var field = new FieldSystem(tool.Memory);
        var team = new TeamGame(tool.Memory, tool.Rom, frames, field, new TextBoxGame(tool.Memory, frames));
        _data = new PokemonDataGame(tool.Memory, tool.Rom, frames, field, team);
        team.Add("Turtwig", 5, "male", 17, 23);
        tool.Start();
    }

    // The origin from its conditions, as the game decides it, told apart by the words each sentence has in the fake.
    [TestCase(true, false, 0, 3, "Conocido el")]
    [TestCase(false, false, 0, 3, "Intercambiado, conocido el")]
    [TestCase(true, false, 0, PokemonDataGame.TradeLocation, "Llegado el")]
    [TestCase(false, false, 0, PokemonDataGame.TradeLocation, "Llegado el")]
    [TestCase(true, false, 0, PokemonDataGame.PalParkLocation, "Llegado nivel")]
    [TestCase(false, false, 0, PokemonDataGame.PalParkLocation, "Llegado nivel")]
    [TestCase(true, true, 0, 3, "Origen 7 el")]
    [TestCase(false, true, 0, 3, "Origen 8 el")]
    [TestCase(true, false, 3, 4, "Huevo recibido el")]
    [TestCase(false, false, 3, 4, "Origen 4. Huevo recibido el")]
    [TestCase(true, false, 2000, 4, "Origen 5. Huevo recibido el")]
    [TestCase(false, false, 2001, 4, "Origen 6. Huevo recibido el")]
    [TestCase(true, false, 2009, 4, "Origen 5. Huevo recibido el")]
    [TestCase(false, false, 2010, 4, "Origen 6. Huevo recibido el")]
    [TestCase(true, false, 2011, 4, "Origen 5. Huevo recibido el")]
    [TestCase(true, true, 3, 4, "Origen 9. Huevo recibido el")]
    [TestCase(false, true, 3, 4, "Origen 10. Huevo recibido el")]
    [TestCase(true, true, 3001, 4, "Origen 11. Huevo recibido el")]
    [TestCase(false, true, 3001, 4, "Origen 12. Huevo recibido el")]
    [TestCase(true, true, 2002, 4, "Origen 13. Huevo recibido el")]
    [TestCase(false, true, 2002, 4, "Origen 14. Huevo recibido el")]
    public void TheSentenceIsTheOneTheGameChoosesForItsOrigin(bool own, bool fateful, int eggPlace, int metPlace, string heard)
    {
        _data[0].Fateful = fateful;
        _data[0].EggLocation = eggPlace;
        _data[0].MetLocation = metPlace;
        if (!own)
        {
            _data[0].Trainer = "Otro";
        }

        Assert.That(NotesOf(0), Does.Contain(heard));
    }

    // The game's own comparison: the ID, the gender and the name all have to be the player's.
    [Test]
    public void ThePokemonOfAnotherIdIsNotTheirOwn()
    {
        _data[0].TrainerId += 1;

        Assert.That(NotesOf(0), Does.Contain("Intercambiado, conocido el"));
    }

    [Test]
    public void ThePokemonOfAnotherGenderIsNotTheirOwn()
    {
        _data.PlayerGender = 1;

        Assert.That(NotesOf(0), Does.Contain("Intercambiado, conocido el"));
    }

    [Test]
    public void ThePokemonOfAnotherNameIsNotTheirOwn()
    {
        _data.PlayerName = "Lucia";

        Assert.That(NotesOf(0), Does.Contain("Intercambiado, conocido el"));
    }

    // A Pokémon from another game says which, with its name from the special places.
    [TestCase(12, "Sinnoh")]
    [TestCase(10, "Sinnoh")]
    [TestCase(4, "Kanto")]
    [TestCase(7, "Johto")]
    [TestCase(3, "Hoenn")]
    [TestCase(15, "Tierra lejana")]
    [TestCase(0, "Sinnoh")]
    public void APokemonFromAnotherGameSaysWhichInPlaceOfTheNameOfAPlace(int game, string heard)
    {
        _data[0].MetLocation = PokemonDataGame.PalParkLocation;
        _data[0].OriginGame = (byte)game;

        Assert.That(NotesOf(0), Does.Contain(Between($"3 mayo 2009, {heard}, Llegado nivel 5.")));
    }

    // Names of places from each of the game's three banks, the mystery zone and a place with no name.
    [TestCase(PokemonDataGame.Route201, "en la Ruta 201, nivel 5.")]
    [TestCase(3005, "en la Evento de prueba, nivel 5.")]
    [TestCase(0, "en la Lugar misterioso, nivel 5.")]
    [TestCase(99, "en la Lugar lejano, nivel 5.")]
    public void ThePlaceIsNamedFromTheBankItsNumberFallsIn(int place, string heard)
    {
        _data[0].MetLocation = place;

        Assert.That(NotesOf(0), Does.Contain(heard));
    }

    [Test]
    public void APlaceOfASpecialBankIsNamedFromIt()
    {
        _data[0].MetLocation = PokemonDataGame.TradeLocation;

        Assert.That(NotesOf(0), Does.Contain("en la Intercambio, nivel 5."));
    }

    // The place of an event is where the game keeps the real one in its other block.
    [Test]
    public void ThePlaceBehindTheMarkerOfAnEventIsTheOneHeard()
    {
        _data[0].MetLocation = PokemonDataGame.FatefulLocation;
        _data[0].RealMetLocation = PokemonDataGame.JubilifeCity;

        Assert.That(NotesOf(0), Does.Contain("en la Ciudad Jubileo, nivel 5."));
    }

    // An event with no date: the game's zeros are January 2000.
    [Test]
    public void APokemonWithNoDateIsHeardAsTheGameWritesIt()
    {
        _data[0].MetDate = (0, 0, 0);

        Assert.That(NotesOf(0), Does.Contain("Conocido el 0 de enero de 2000 en la Ruta 201, nivel 5."));
    }

    [Test]
    public void ARealPokemonIsHeardWithItsDateAndPlace()
    {
        _data[0].Raw = PokemonDataNotesTests.Real;
        _data.PlayerName = "AA";
        _data.PlayerId = 0x4D28C0EA;

        Assert.That(NotesOf(0), Does.Contain("Conocido el 7 de diciembre de 2026 en la Lugar de prueba, nivel 5."));
    }

    [Test]
    public void AnEggsNotesStayTheTitleAlone()
    {
        _data[0].IsEgg = true;

        Assert.That(NotesOf(0), Is.EqualTo("Notas del entrenador"));
    }

    [Test]
    public void ASentenceTheCartridgeDoesNotHaveIsTheOnlyOneUnreadable()
    {
        Assert.That(NotesWith(origin: 0, PokemonDataGame.Template(string.Empty)), Does.Contain(Between(Unreadable)));
    }

    [Test]
    public void APlayerWhoseNameCannotBeReadMakesOnlyTheSentenceUnreadable()
    {
        _data.Tamper = (memory, arguments, _) => memory.WriteUInt32(arguments + 0x08, 0);

        Assert.That(NotesOf(0), Does.Contain(Between(Unreadable)));
    }

    // The game's line break is a comma after a line that ends in a value: a date, a place.
    [Test]
    public void ALineThatEndsInAValueIsFollowedByAComma()
    {
        var text = PokemonDataGame.Template(
            PokemonDataGame.Value(0x0133, 2), " ", PokemonDataGame.Value(0x014A, 1), PokemonDataGame.Break,
            PokemonDataGame.Value(0x0104, 4), PokemonDataGame.Break, "nivel ", PokemonDataGame.Value(0x0134, 3), ".");

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("3 mayo, Ruta 201, nivel 5.")));
    }

    [Test]
    public void AColourAfterAValueDoesNotTakeTheCommaAway()
    {
        var text = PokemonDataGame.Template(
            PokemonDataGame.Value(0xFF00, 2, count: 1), PokemonDataGame.Value(0x0104, 4), PokemonDataGame.Value(0xFF00, 0, count: 1),
            PokemonDataGame.Break, "nivel ", PokemonDataGame.Value(0x0134, 3), ".");

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("Ruta 201, nivel 5.")));
    }

    [Test]
    public void ALineThatEndsInAFullStopIsFollowedByASpace()
    {
        var text = PokemonDataGame.Template("Hola.", PokemonDataGame.Break, "Adiós.");

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("Hola. Adiós.")));
    }

    [Test]
    public void ALineBreakAfterWordsIsASpace()
    {
        var text = PokemonDataGame.Template("Llegó", PokemonDataGame.Break, "ayer.");

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("Llegó ayer.")));
    }

    [Test]
    public void ALineBreakAtTheEndSaysNothing()
    {
        var text = PokemonDataGame.Template("Fin", PokemonDataGame.Value(0x0133, 3), PokemonDataGame.Break);

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("Fin5")));
    }

    // Anything it doesn't know is left out, not spoken: a value with no text, another family of code, a colour.
    [Test]
    public void ACodeItDoesNotKnowIsLeftOut()
    {
        var text = PokemonDataGame.Template(
            "a", PokemonDataGame.Value(0x0133, 12), "b", PokemonDataGame.Value(0x0201, 0), "c", PokemonDataGame.Value(0xFF00, 2, count: 1), "d");

        Assert.That(NotesWith(origin: 0, text), Does.Contain(Between("abcd")));
    }

    // Where the sentence goes: after the nature and before the characteristic.
    private static string Between(string sentence) => $"Naturaleza alegre. {sentence} Le gusta correr.";

    private string NotesOf(int slot)
    {
        _data.Open(slot);
        _data.ChangePage(Pad.Right, NotesPage);
        return _speech.Said.Last().Text;
    }

    // The notes of the first Pokémon with a sentence of the game's changed once the data are open (which writes them).
    private string NotesWith(int origin, IReadOnlyList<ushort> sentence)
    {
        _data.Open(0);
        _data.SetMetSentence(origin, sentence);
        _data.ChangePage(Pad.Right, NotesPage);
        return _speech.Said.Last().Text;
    }
}
