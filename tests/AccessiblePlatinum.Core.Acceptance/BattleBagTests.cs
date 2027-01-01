using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a hidden cursor, a screen that isn't the Bag, a frame in between, and words that can't be read.</summary>
public sealed class BattleBagTests
{
    private const string Unreadable = "No puedo leer la memoria del juego";
    private const string Restore = "Restaurar PS/PP";

    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private BattleBagGame _bag = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        var textBox = new TextBoxGame(_tool.Memory, _frames);
        var battle = new BattleSystem(_tool.Memory);
        var subscreen = new BattleSubscreenGame(_tool.Memory, textBox, _frames, battle);
        _bag = new BattleBagGame(_tool.Memory, _tool.Rom, subscreen, battle, textBox, _frames);
        foreach (var (item, quantity) in new[] { ("Poción", 3), ("Superpoción", 2), ("Hiperpoción", 1), ("Éter", 4), ("Revivir", 2), ("Limonada", 5), ("Agua Fresca", 6) })
        {
            _bag.AddItem(Restore, item, quantity);
        }

        _bag.AddItem("Obj. combate", "Ataque X", 2);
        _bag.Describe("Poción", "Cura 20 PS de un Pokémon.");
        _tool.Start();
    }

    [Test]
    public void NothingOfABagOfAnotherBattle()
    {
        _bag.AppearFirst(0);
        var said = _tool.Speech.Said.Count;
        _bag.WriteAnotherBattle();
        _bag.Press(Pad.Right, 2);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void ABagInThePlaceOfTheSubscreenIsReadToo()
    {
        _bag.TakesTheSubscreensPlace = true;
        _bag.AppearFirst(0);

        Assert.That(Heard("Restaurar PS y PP"), Is.EqualTo(1));
    }

    [Test]
    public void AnotherTaskThatReachesTheBattleThroughItsSubscreenIsNotTheBag()
    {
        _bag.AppearFirst(0);
        _bag.BecomeATaskOfTheSubscreen();
        _bag.Press(Pad.Right, 2);

        Assert.That(Heard("Poké Balls"), Is.Zero);
    }

    [Test]
    public void NothingWhileTheStateIsOutOfTheTable()
    {
        _bag.AppearFirst(0);
        var said = _tool.Speech.Said.Count;
        _bag.WriteState(state: 30, next: 30, screen: 0);
        _bag.Press(Pad.Right, 2);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void ACursorBeyondTheScreenIsNoScreen()
    {
        _bag.AppearFirst(0);
        var said = _tool.Speech.Said.Count;
        _bag.Press(Pad.Down, 6);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void APocketNumberBeyondTheBattlePocketsIsNoScreen()
    {
        _bag.AppearPocket(0, 0, 0);
        var said = _tool.Speech.Said.Count;
        _bag.WritePocket(4);
        _bag.Press(Pad.Down, 1);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void APageBeingChangedSaysNothingUntilItIsShown()
    {
        _bag.AppearPocket(0, 0, BattleBagGame.NextPageButton);
        var said = _tool.Speech.Said.Count;
        _bag.ChangePage(1);

        Assert.That(_tool.Speech.Said.Skip(said).Select(heard => heard.Text), Is.EqualTo(new[] { "Página 2 de 2" }));
    }

    [Test]
    public void AHiddenCursorSaysTheFirstScreenNothingAndTheKeyThatShowsItSaysTheButton()
    {
        _bag.AppearFirst(null);
        var withTheCursorHidden = _tool.Speech.Said.Count;
        _bag.ShowCursor();

        Assert.That(withTheCursorHidden, Is.EqualTo(1));
        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Restaurar PS y PP", true)));
    }

    [Test]
    public void AHiddenCursorSaysThePocketWithoutItsEntryAndTheKeyThatShowsItSaysTheEntry()
    {
        _bag.AppearPocket(0, 0, null);
        var heading = _tool.Speech.Said.Last().Text;
        _bag.ShowCursor();

        Assert.That(heading, Is.EqualTo("Restaurar PS y PP, 7 objetos"));
        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Poción, 3 unidades, 1 de 7", true)));
    }

    [Test]
    public void AHiddenCursorSaysTheSheetWithoutItsButtonAndTheKeyThatShowsItSaysTheButton()
    {
        _bag.AppearSheet("Poción", null);
        var sheet = _tool.Speech.Said.Last().Text;
        _bag.ShowCursor();

        Assert.That(sheet, Is.EqualTo("Poción, 3 unidades. Cura 20 PS de un Pokémon."));
        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Usar", true)));
    }

    [Test]
    public void ABagGoneIsStoppedOnceAndAFrameAfterItSaysNothing()
    {
        _bag.AppearFirst(0);
        var silences = _tool.Speech.Silences.Count;
        _bag.BecomeTheSubscreen();
        _frames.Frame();

        Assert.That(_tool.Speech.Silences, Has.Count.EqualTo(silences + 1));
    }

    [Test]
    public void ClosingStopsItOnceWhateverFollows()
    {
        _bag.AppearFirst(0);
        var before = _tool.Speech.Silences.Count;
        _bag.Close(Pad.B);
        _frames.Frame();
        _frames.Frame();

        Assert.That(_tool.Speech.Silences.Count, Is.EqualTo(before + 1));
    }

    [Test]
    public void AFrameBetweenTheScreensNeitherStopsNorRepeatsAnything()
    {
        _bag.AppearFirst(0);
        var silences = _tool.Speech.Silences.Count;
        _bag.OpenPocket(pocket: 0, page: 0, position: 0);
        _frames.Frame();

        Assert.That(Heard("Restaurar PS y PP, 7 objetos. Poción, 3 unidades, 1 de 7"), Is.EqualTo(1));
        Assert.That(_tool.Speech.Silences, Has.Count.EqualTo(silences));
    }

    [Test]
    public void BetweenTheScreensTSaysNothingOfTheBag()
    {
        _bag.AppearFirst(0);
        _bag.WriteState(state: 4, next: 4, screen: 0);
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard("Restaurar PS y PP"), Is.EqualTo(1));
    }

    [Test]
    public void TOverAMessageSaysItsPage()
    {
        _bag.AppearSheet("Ataque X", BattleBagGame.UseButton);
        _bag.Say("Eso no serviría de nada ahora.");
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Eso no serviría de nada ahora.", true)));
    }

    [Test]
    public void ANameThatCantBeReadIsSaidSo()
    {
        _bag.AppearPocket(0, 0, null);
        _bag.WriteNoNames();
        _bag.ShowCursor();

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(Unreadable));
    }

    [Test]
    public void AWordThatCantBeReadIsSaidSo()
    {
        _tool.Rom.Readable = false;
        _bag.AppearSheet("Poción", BattleBagGame.SheetGoBack);

        Assert.That(_tool.Speech.Said.Last().Text, Does.Contain(Unreadable));
    }

    [TestCase(MessageId.BattlePocketRecoverHpPp, "HP and PP restore")]
    [TestCase(MessageId.PageOfPages, "Page 2 of 3")]
    [TestCase(MessageId.Unavailable, "Next page, unavailable")]
    [TestCase(MessageId.BattleBagEmptyPlace, "Empty")]
    public void TheNewMessagesAreSaidInEnglishToo(MessageId message, string text)
    {
        var arguments = message switch
        {
            MessageId.PageOfPages => new object[] { 2, 3 },
            MessageId.Unavailable => ["Next page"],
            _ => [],
        };

        Assert.That(Messages.Text(message, "en", arguments), Is.EqualTo(text));
    }

    private int Heard(string text) => _tool.Speech.Said.Count(said => said.Text == text);
}
