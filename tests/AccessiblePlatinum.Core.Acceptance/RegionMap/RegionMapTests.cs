using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: other screens, other squares and what can't be read.</summary>
public sealed class RegionMapTests
{
    private const string Unreadable = "No puedo leer la memoria del juego";
    private const string Home = "Ciudad Rocavelo, estás aquí";

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private RegionMapGame _map = null!;
    private readonly byte[] _graphics = new byte[4];

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        _map = new RegionMapGame(_tool.Memory, _tool.Rom, frames, new FieldSystem(_tool.Memory));
        _map.SetSquare(21, 18, new("Ciudad Rocavelo", "city", CanFly: true));
        _map.SetSquare(26, 24, new("Ciudad Marina", "city", CanFly: false));
        _map.Player = (21, 18);
        _tool.Start();
    }

    // The arguments the data point back to, a mode and a main state out of range.
    [TestCase(0x2Cu, 0x02199F00u)]
    [TestCase(0x00u, 3u)]
    [TestCase(0x08u, 0u)]
    [TestCase(0x08u, 1u)]
    [TestCase(0x08u, 6u)]
    public void NoMap(uint offset, uint value)
    {
        _map.SetQuestion("¿A qué ciudad vas?");
        _map.Tamper = (memory, application) => memory.WriteUInt32(application + offset, value);
        var heard = _speech.Said.Count;

        _map.Appear(RegionMapGame.BagMap);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [TestCase(Shortcut.Way)]
    [TestCase(Shortcut.Walk)]
    [TestCase(Shortcut.NextCategory)]
    public void ItHasNoWaysNorCategories(Shortcut shortcut)
    {
        _map.Appear(RegionMapGame.BagMap);

        _tool.Press(shortcut, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ahora no", true)));
    }

    [Test]
    public void WhileTheNameIsEmptyNothingIsSaidOrStopped()
    {
        _map.Appear(RegionMapGame.BagMap);
        var heard = _speech.Said.Count;
        var silences = _speech.Silences.Count;
        var empty = FakeStrings.Write(_tool.Memory, string.Empty);
        _map.Tamper = (memory, application) => memory.WriteUInt32(application + 0x88, empty);

        _map.Move(26, 24);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
        Assert.That(_speech.Silences, Has.Count.EqualTo(silences));
    }

    [Test]
    public void WhileTheCursorMovesNothingIsSaidEvenWithTheNameWritten()
    {
        _map.Appear(RegionMapGame.BagMap);
        var heard = _speech.Said.Count;
        _map.SetSquare(21, 18, new("Ciudad Corazón", "city", CanFly: true));
        _map.Player = (21, 17);

        _map.Stay(stage: 2);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    // The graphics manager's pointer and, in the fly destinations, a count over the game's twenty.
    [TestCase(false)]
    [TestCase(true)]
    public void AMapThatCantBeReadIsSaidOnceItCan(bool destinations)
    {
        _map.Tamper = (memory, application) =>
        {
            if (destinations)
            {
                var list = memory.Allocate(0x0C);
                memory.WriteUInt16(list, 21);
                memory.TryReadBytes(application + 0x34, _graphics);
                memory.WriteUInt32(System.BitConverter.ToUInt32(_graphics, 0) + 0x9C, list);
            }
            else
            {
                memory.WriteUInt32(application + 0x34, 0x02199F00);
            }
        };
        var heard = _speech.Said.Count;
        _map.Appear(RegionMapGame.BagMap);
        Assert.That(_speech.Said, Has.Count.EqualTo(heard));

        _map.Tamper = null;
        _map.Stay();

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Home));
    }

    [Test]
    public void ANameThatCanBeReadAgainIsSaid()
    {
        _map.Tamper = (memory, application) => memory.WriteUInt32(application + 0x88, 0x02199F00);
        _map.Appear(RegionMapGame.BagMap);

        _map.Tamper = null;
        _map.Stay();
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Home));
        Assert.That(_speech.Said.Count(said => said.Text == Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void PalParksSquareInTheBagsMapIsItsNameAlone()
    {
        _map.SetSquare(9, 28, new("Ruta 221", "route", CanFly: true));
        _map.Appear(RegionMapGame.BagMap);

        _map.Move(9, 28);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Ruta 221"));
    }

    [Test]
    public void OnPalParksSquareThePlayersEndingGoesLast()
    {
        _map.SetSquare(9, 28, new("Ruta 221", "route", CanFly: true));
        _map.SetQuestion("¿A qué ciudad vas?");
        _map.Player = (9, 28);

        _map.Appear(RegionMapGame.FlyMap);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("¿A qué ciudad vas? Ruta 221, puedes volar, estás aquí"));
    }

    [Test]
    public void EachSquareOfTheLeagueIsItsOwnDestination()
    {
        _map.SetSquare(26, 17, new("Liga Pokémon", "city", CanFly: false));
        _map.SetSquare(26, 18, new("Liga Pokémon", "city", CanFly: true));
        _map.Appear(RegionMapGame.BagMap);

        _map.Move(26, 18);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Liga Pokémon"));

        _map.Move(26, 17);
        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Liga Pokémon, sin visitar"));
    }

    [Test]
    public void FromASquareWithNoNameToAnotherNothingIsSaid()
    {
        _map.Appear(RegionMapGame.BagMap);
        _map.Move(21, 17);
        var heard = _speech.Said.Count;

        _map.Move(21, 16);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void ADiagonalMoveSaysTheNewSquare()
    {
        _map.SetSquare(20, 17, new("Ruta 214", "route", CanFly: false));
        _map.Appear(RegionMapGame.BagMap);

        _map.Move(20, 17);

        Assert.That(_speech.Said.Last(), Is.EqualTo(("Ruta 214", true)));
    }

    [Test]
    public void ANameThatCantBeReadIsSaidSo()
    {
        _map.Tamper = (memory, application) => memory.WriteUInt32(application + 0x88, 0x02199F00);

        _map.Appear(RegionMapGame.BagMap);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    [Test]
    public void AQuestionThatCantBeReadIsSaidSo()
    {
        _map.Appear(RegionMapGame.FlyMap);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    // The scenarios hear the map's messages in Spanish.
    [TestCase(MessageId.RegionMapNotVisited, "5, not visited")]
    [TestCase(MessageId.RegionMapCanFly, "5, you can fly")]
    [TestCase(MessageId.RegionMapYouAreHere, "5, you are here")]
    [TestCase(MessageId.RegionMapYouAreHereUnnamed, "You are here")]
    public void TheMessagesInEnglish(MessageId message, string heard) =>
        Assert.That(Messages.Text(message, "en", 5), Is.EqualTo(heard));
}
