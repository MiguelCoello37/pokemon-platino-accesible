using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a hidden cursor, a task that isn't the screen, and names and words that can't be read.</summary>
public sealed class BattleSwitchTests
{
    private const string Question = "Elige un Pokémon.";
    private const string FirstEntry = "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3";
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private TeamGame _team = null!;
    private BattleSwitchGame _screen = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        var textBox = new TextBoxGame(_tool.Memory, _frames);
        _team = new TeamGame(_tool.Memory, _tool.Rom, _frames, new FieldSystem(_tool.Memory), textBox);
        _team.Add("Starly", 20, "female", 13, 56);
        _team.Add("Turtwig", 25, "male", 68, 75);
        _team.Add("Shinx", 14, "female", 37, 37);
        var battle = new BattleSystem(_tool.Memory);
        var subscreen = new BattleSubscreenGame(_tool.Memory, textBox, _frames, battle);
        _screen = new BattleSwitchGame(_tool.Memory, _tool.Rom, subscreen, battle, textBox, _frames, _team);
        _screen.SetFighting(0);
        _tool.Start();
    }

    [Test]
    public void AHiddenCursorSaysOnlyTheQuestionAndTheKeyThatShowsItSaysTheEntry()
    {
        _screen.Appear(position: null);
        var withTheCursorHidden = _tool.Speech.Said.Select(said => said.Text).ToList();
        _screen.Press(Pad.Down, 0);

        Assert.That(withTheCursorHidden, Does.Contain(Question).And.Not.Contain(FirstEntry));
        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo((FirstEntry, false)));
    }

    [Test]
    public void TheListFollowsThePartyAndTheFightingOneIsTheOneTheContextNames()
    {
        // The Pokémon that fights is the third of the party, as after a swap with a fainted one.
        _screen.SetFighting(2);
        _screen.Appear(position: 2);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Shinx, nivel 14, hembra, 37 de 37 PS, en combate, 3 de 3"));
    }

    [Test]
    public void TheMenuComingBackFromAMessageOfItsOwnSaysTheButtonAgain()
    {
        _screen.Appear(position: 0);
        _screen.OpenMenu(slot: 0, button: 0);
        _screen.WriteState(state: 15, next: 2, screen: 1);
        _screen.WriteState(state: 2, next: 2, screen: 1);

        Assert.That(Heard("Cambiar"), Is.EqualTo(2));
    }

    [Test]
    public void TheMenuComingBackFromTheDataOfThePokemonSaysTheButtonAgain()
    {
        _screen.Appear(position: 0);
        _screen.OpenMenu(slot: 0, button: 1);
        _screen.WriteState(state: 30, next: 30, screen: 1);
        _screen.WriteState(state: 2, next: 2, screen: 1);

        Assert.That(Heard("Datos"), Is.EqualTo(2));
    }

    [Test]
    public void AFrameThatCantBeReadNeitherStopsNorRepeatsAnything()
    {
        _screen.Appear(position: 0);
        var silences = _tool.Speech.Silences.Count;
        _screen.Press(Pad.Down, 5);
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(Question), Is.EqualTo(1));
        Assert.That(Heard(FirstEntry), Is.EqualTo(1));
        Assert.That(_tool.Speech.Silences, Has.Count.EqualTo(silences));
    }

    [Test]
    public void BetweenTheListAndTheMenuTSaysNothingOfTheScreen()
    {
        _screen.Appear(position: 0);
        _screen.WriteState(state: 30, next: 30, screen: 0);
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard(FirstEntry), Is.EqualTo(1));
    }

    [Test]
    public void TheQuestionIsNotSaidAgainWhenTheListComesBackFromTheMenu()
    {
        _screen.Appear(position: 1);
        _screen.OpenMenu(slot: 1, button: 0);
        _screen.GoBackToTheList(slot: 1);

        Assert.That(Heard(Question), Is.EqualTo(1));
    }

    [TestCase(1, "paralizado")]
    [TestCase(2, "congelado")]
    [TestCase(3, "dormido")]
    [TestCase(5, "quemado")]
    public void EachStatusIconIsHeardAsItsCondition(int icon, string condition)
    {
        _team[1].Status = (ushort)icon;
        _screen.Appear(position: 1);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo($"Turtwig, nivel 25, macho, 68 de 75 PS, {condition}, 2 de 3"));
    }

    [Test]
    public void ThePokemonOfThePartnerIsHeardAsFightingToo()
    {
        _screen.SetPartner(1);
        _screen.Appear(position: 1);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Turtwig, nivel 25, macho, 68 de 75 PS, en combate, 2 de 3"));
    }

    [Test]
    public void ThePokemonWhoseGenderTheScreenHidesIsHeardWithoutIt()
    {
        _team[1].HidesGender = true;
        _screen.Appear(position: 1);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Turtwig, nivel 25, 68 de 75 PS, 2 de 3"));
    }

    [Test]
    public void NothingOfAScreenThatUsesAnItem()
    {
        _screen.Appear(position: null);
        _screen.WriteMode(2);
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstEntry), Is.Zero);
    }

    [Test]
    public void NothingOfATaskOfAnotherBattle()
    {
        _screen.Appear(position: null);
        _screen.WriteAnotherBattle();
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstEntry), Is.Zero);
    }

    [Test]
    public void NothingWhileTheStateIsOutOfTheTable()
    {
        _screen.Appear(position: null);
        _screen.WriteState(state: 30, next: 30, screen: 0);
        _screen.Press(Pad.Down, 0);

        Assert.That(Heard(FirstEntry), Is.Zero);
    }

    [Test]
    public void ACursorBeyondTheListIsNoScreen()
    {
        _screen.Appear(position: null);
        _screen.Press(Pad.Down, 4);

        Assert.That(Heard(FirstEntry), Is.Zero);
    }

    [Test]
    public void ClosingStopsItOnceWhateverFollows()
    {
        _screen.Appear(position: 0);
        var before = _tool.Speech.Silences.Count;
        _screen.Close();
        _frames.Frame();
        _frames.Frame();

        Assert.That(_tool.Speech.Silences.Count, Is.EqualTo(before + 1));
    }

    [Test]
    public void TOverAMessageSaysItsPage()
    {
        _screen.Appear(position: 0);
        _screen.OpenMenu(slot: 0, button: 0);
        _screen.Say("Starly ya está en combate.");
        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("Starly ya está en combate.", true)));
    }

    [Test]
    public void ANameThatCantBeReadIsSaidSoOnce()
    {
        _screen.Appear(position: null);
        _screen.WriteNoNames();
        _screen.Press(Pad.Down, 0);
        _frames.Frame();

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void AWordThatCantBeReadIsSaidSo()
    {
        _tool.Rom.Readable = false;
        _screen.Appear(position: null);

        Assert.That(Heard(Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void TheFightingPokemonIsSaidInEnglishToo() =>
        Assert.That(Messages.Text(MessageId.InBattle, "en"), Is.EqualTo("in battle"));

    private int Heard(string text) => _tool.Speech.Said.Count(said => said.Text == text);
}
