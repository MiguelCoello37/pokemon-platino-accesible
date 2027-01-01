using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a hidden cursor, a task that isn't the screen, and words that can't be read.</summary>
public sealed class ForgetMoveTests
{
    private const string Question = "¿Cuál se olvida?";
    private const string FirstMove = "Soplido, Viento, 35 de 35 PP";

    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private ForgetMoveGame _screen = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        var battle = new BattleSystem(_tool.Memory);
        var textBox = new TextBoxGame(_tool.Memory, _frames);
        var subscreen = new BattleSubscreenGame(_tool.Memory, textBox, _frames, battle);
        _screen = new ForgetMoveGame(_tool.Memory, _tool.Rom, subscreen, battle, textBox, _frames);
        _screen.SetMove(0, new FakeSheetMove("Soplido", "Viento", "especial", 1, 100, 35, 35, "Sopla muy fuerte."));
        _screen.SetMove(ForgetMoveGame.NewMove, new FakeSheetMove("Chispa", "Trueno", "físico", 55, 95, 25, 25, "Suelta chispas."));
        _tool.Start();
        _screen.Ask(Question);
    }

    [Test]
    public void TheKeyThatShowsTheCursorSaysTheFirstMoveWithoutCuttingTheQuestion()
    {
        _screen.Appear(position: null);
        var withTheCursorHidden = Heard(FirstMove);
        _screen.Press(Pad.Down, 0);

        Assert.That(withTheCursorHidden, Is.Zero);
        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo((FirstMove, false)));
    }

    [Test]
    public void APowerOfOneIsNoPower()
    {
        _screen.OpenSheet(0);

        Assert.That(_tool.Speech.Said.Last().Text, Does.Contain(", sin potencia, "));
    }

    [Test]
    public void JBeforeAnyOtherPressSaysTheDescription()
    {
        _screen.OpenSheet(0);
        _tool.Press(Shortcut.PreviousPlace, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Sopla muy fuerte.", true)));
    }

    [Test]
    public void JOnTheListIsLeftToThePlaces()
    {
        _screen.Appear(position: 0);

        _tool.Press(Shortcut.PreviousPlace, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Ahora no", true)));
    }

    [TestCase(Shortcut.PreviousPlace)]
    [TestCase(Shortcut.SelectedPlace)]
    [TestCase(Shortcut.NextPlace)]
    public void AfterTheScreenClosesTheKeysSayNothingOfTheSheet(Shortcut shortcut)
    {
        _screen.OpenSheet(0);
        _screen.Close();
        _tool.Press(shortcut, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Ahora no"));
    }

    [Test]
    public void NothingOfATaskThatIsntLearningAMove()
    {
        _screen.Appear(position: null);
        _screen.WriteMode(0);
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstMove), Is.Zero);
    }

    [Test]
    public void NothingOfATaskOfAnotherBattle()
    {
        _screen.Appear(position: null);
        _screen.WriteAnotherBattle();
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstMove), Is.Zero);
    }

    [Test]
    public void ATaskListThatDoesntEndIsLeft()
    {
        _screen.Appear(position: null);
        _screen.LoopTheTasksBeforeTheScreen();
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstMove), Is.Zero);
    }

    [Test]
    public void WordsThatCantBeReadAreSaidSoOnce()
    {
        _screen.Appear(position: null);
        _tool.Rom.Readable = false;
        _screen.Press(Pad.Down, 0);
        _frames.Frame();

        Assert.That(Heard("No puedo leer la memoria del juego"), Is.EqualTo(1));
    }

    [Test]
    public void TheWarningIsSaidOnceForEachConfirm()
    {
        _screen.OpenSheet(0);
        _screen.Refuse("Eso no se olvida.");
        _screen.Refuse("Eso no se olvida.");

        Assert.That(Heard("Eso no se olvida."), Is.EqualTo(2));
    }

    [Test]
    public void AnotherSheetStartsAgainFromTheName()
    {
        _screen.OpenSheet(0);
        _tool.Press(Shortcut.NextPlace, held: false);
        _tool.Press(Shortcut.NextPlace, held: false);
        _screen.GoBackToTheList();
        _screen.OpenSheet(ForgetMoveGame.NewMove);
        _tool.Press(Shortcut.SelectedPlace, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Chispa", true)));
    }

    private int Heard(string text) => _tool.Speech.Said.Count(said => said.Text == text);
}
