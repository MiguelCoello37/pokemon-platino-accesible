using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the main menu and the title screen may hold that the scenarios don't show.</summary>
public sealed class MainMenuTests
{
    private const string NewGame = "Partida nueva, 2 de 4";

    private FakeMemory _memory = null!;
    private FakeRom _rom = null!;
    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private ApplicationManager _application = null!;
    private MainMenuGame _menu = null!;
    private TitleScreenGame _title = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _memory = _tool.Memory;
        _rom = _tool.Rom;
        _speech = _tool.Speech;
        _frames = new GameFrames(_memory, _tool);
        _application = new ApplicationManager(_memory);
        _menu = new MainMenuGame(_memory, _rom, _frames, _application);
        _title = new TitleScreenGame(_memory, _frames, _application);
        _menu.Save("Luz", 11, 7, 3, 94);
        _menu.SetOptions("CONTINUAR", "PARTIDA NUEVA", "CONFIG. DE LA CWF DE NINTENDO", "CONFIGURACIÓN DE MENSAJES DE Wii");
        _tool.Start();
    }

    [TestCase(97u, 0x0222C000u, TestName = "AnotherApplicationWithTheMainMenusOverlayIsNoMenu")]
    [TestCase(77u, 0x021D2F71u, TestName = "TheOpeningIsNoTitleScreen")]
    public void AnotherApplicationIsNoScreen(uint overlay, uint main)
    {
        _application.Run(overlay, main, overlay == 77u ? 3u : 5u, _menu.DataAddress);
        _frames.Frame();

        Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));
    }

    [Test]
    public void ANoticeOverTheMenuSaysNothingAndStopsNothing()
    {
        _menu.Appear("PARTIDA NUEVA", keepPage: false);

        _menu.ShowNotice();

        Assert.That(Heard(NewGame), Is.EqualTo(1));
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.False);
    }

    [Test]
    public void AnOptionThatAppearsAboveIsNotAMove()
    {
        _menu.Appear("CONFIG. DE LA CWF DE NINTENDO", keepPage: false);
        var heard = _speech.Said.Count;

        _menu.Show("REGALO MISTERIOSO");
        _menu.Refresh();

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void APressInTheMiddleThatMovesNothingSaysNothing()
    {
        _menu.Appear("PARTIDA NUEVA", keepPage: false);

        _menu.Press(Pad.Down, "PARTIDA NUEVA");

        Assert.That(Heard(NewGame), Is.EqualTo(1));
    }

    [TestCase(Pad.Left, "CONTINUAR")]
    [TestCase(Pad.Right, "CONTINUAR")]
    [TestCase(Pad.Left, "CONFIGURACIÓN DE MENSAJES DE Wii")]
    [TestCase(Pad.Right, "CONFIGURACIÓN DE MENSAJES DE Wii")]
    public void LeftAndRightOnAnEndSayNothing(ushort button, string option)
    {
        _menu.Appear(option, keepPage: false);
        var heard = _speech.Said.Count;

        _menu.Press(button, option);

        Assert.That(_speech.Said, Has.Count.EqualTo(heard));
    }

    [Test]
    public void TheHoursGoOver99AndTheMinutesHaveTwoDigits()
    {
        _menu.Save("Luz", 120, 5, 8, 10);

        _menu.Appear("CONTINUAR", keepPage: false);

        Assert.That(_speech.Said.Last().Text, Does.Contain("tiempo de juego 120:05, medallas 8, Pokédex 10."));
    }

    [Test]
    public void WithTheNationalPokedexContinueCountsEverySeenSpecies()
    {
        _menu.GiveNationalPokedex();

        _menu.Appear("CONTINUAR", keepPage: false);

        // The 94 of Sinnoh and the one seen outside it.
        Assert.That(_speech.Said.Last().Text, Does.Contain("Pokédex 95."));
    }

    [TestCase(1u, "Transferir desde Rubí, 3 de 5")]
    [TestCase(2u, "Transferir desde Zafiro, 3 de 5")]
    [TestCase(3u, "Transferir desde Verde Hoja, 3 de 5")]
    [TestCase(4u, "Transferir desde Rojo Fuego, 3 de 5")]
    [TestCase(5u, "Transferir desde Esmeralda, 3 de 5")]
    public void EachGameBoyAdvanceGameIsNamed(uint game, string heard)
    {
        _menu.AdvanceGame = game;
        _menu.Show("TRANSFERIR");

        _menu.Appear("TRANSFERIR", keepPage: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(heard));
    }

    [TestCase("CONECTAR CON RANGER", "Conectar con Ranger, 3 de 5")]
    [TestCase("CONECTAR CON Wii", "Conectar con Wii, 3 de 5")]
    public void TheOtherOptionalOptionsAreNamed(string option, string heard)
    {
        _menu.Show(option);

        _menu.Appear(option, keepPage: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(heard));
    }

    [Test]
    public void AnUnreadableNameSaysTheMemoryCantBeRead()
    {
        _memory.Forget(_menu.TrainerAddress);

        _menu.Appear("CONTINUAR", keepPage: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    [Test]
    public void AnUnreadableNumberTableSaysTheMemoryCantBeRead()
    {
        _rom.Readable = false;

        _menu.Appear("CONTINUAR", keepPage: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Unreadable));
    }

    [Test]
    public void TheTitleScreenIsHeardAgainFromTheMainMenu()
    {
        _title.Appear();
        _title.Close(Pad.Start);
        _menu.Appear("PARTIDA NUEVA", keepPage: false);
        _menu.Close(Pad.B);

        _title.Appear();

        Assert.That(Heard("Pulsa Start"), Is.EqualTo(2));
    }

    private static string Unreadable => Messages.Text(MessageId.MemoryUnreadable, "es");

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
