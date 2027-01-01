using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a fainted Pokémon still on screen, a box that isn't one, a half percentage.</summary>
public sealed class BattlePokemonTests
{
    private ToolSession _tool = null!;
    private BattlePokemonGame _battle = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _battle = new BattlePokemonGame(_tool.Memory, new BattleSystem(_tool.Memory));
        _tool.Start();
    }

    // Until its box starts to slide out (plan core/st-24, D1).
    [Test]
    public void AFaintedPokemonIsHeardUntilItsBoxLeaves()
    {
        Start(pixels: 0);

        Assert.That(PressH(), Is.EqualTo("Brasa, nivel 5, macho, 0 por ciento"));
    }

    [Test]
    public void ABoxThatDoesntPointBackToTheBattleIsNoBox()
    {
        Start(pixels: 24);
        _battle.PointBoxElsewhere("Brasa");

        Assert.That(PressH(), Is.EqualTo("Ahora no"));
    }

    [Test]
    public void ABattlerTooNearTheEndOfMainRamIsNoBox()
    {
        Start(pixels: 24);
        _battle.PointBattlerToTheEndOfMainRam("Brasa");

        Assert.That(PressH(), Is.EqualTo("Ahora no"));
    }

    // 6 of 48 pixels are 12.5 percent.
    [Test]
    public void HalfAPercentGoesUp()
    {
        Start(pixels: 6);

        Assert.That(PressH(), Is.EqualTo("Brasa, nivel 5, macho, 13 por ciento"));
    }

    // A level up (ST-51, criterion 3): the box already holds the next level's experience and the screen the full bar.
    [TestCase(7)]
    [TestCase(3)]
    public void TheBarIsFullWhileALevelUpIsShown(int step)
    {
        StartTheExperienceBar(command: 38);
        _battle.RunTheExperienceTask(step, partySlot: 0);

        Assert.That(PressShiftE(), Is.EqualTo("Hojas, experiencia 100 por ciento"));
    }

    [Test]
    public void TheLevelUpIsOfTheBoxsOwnPartySlot()
    {
        StartTheExperienceBar(command: 38, partySlot: 2);
        _battle.RunTheExperienceTask(step: 7, partySlot: 2);

        Assert.That(PressShiftE(), Is.EqualTo("Hojas, experiencia 100 por ciento"));
    }

    [Test]
    public void ReachingTheLastLevelTheFullBarIsSaidWhileTheLevelUpIsShown()
    {
        StartTheExperienceBar(command: 38);
        _battle.ReachTheMaximumLevel(BattlePokemonGame.DefaultPlayer.Name);
        _battle.RunTheExperienceTask(step: 7, partySlot: 0);

        Assert.That(PressShiftE(), Is.EqualTo("Hojas, experiencia 100 por ciento"));
    }

    [TestCase(7, 1, 38, TestName = "A level up of a Pokémon that isn't out leaves the bar current")]
    [TestCase(2, 0, 38, TestName = "Before the active Pokémon gets its experience the bar is current")]
    [TestCase(7, 0, 25, TestName = "Once the gauge is drawn the bar is the box's")]
    public void OutsideALevelUpTheBarIsTheBoxs(int step, int partySlot, int command)
    {
        StartTheExperienceBar((byte)command);
        _battle.RunTheExperienceTask(step, partySlot);

        Assert.That(PressShiftE(), Is.EqualTo("Hojas, experiencia 50 por ciento"));
    }

    [Test]
    public void ARefreshWithNoTaskLeavesTheBarCurrent()
    {
        StartTheExperienceBar(command: 38);

        Assert.That(PressShiftE(), Is.EqualTo("Hojas, experiencia 50 por ciento"));
    }

    [Test]
    public void ATaskThatCantBeReadIsUnreadableMemory()
    {
        StartTheExperienceBar(command: 38);
        _battle.RunTheExperienceTask(step: 7, partySlot: 0);
        _battle.ForgetTheExperienceTask();

        Assert.That(PressShiftE(), Is.EqualTo("No puedo leer la memoria del juego"));
    }

    // The player's box has the caught mark set, as on the user's ROM; a wild battle would let it through (plan core/st-23, section 1).
    [Test]
    public void ThePlayersPokemonIsNeverHeardAsCaught()
    {
        _battle.Start(BattlePokemonGame.Kind.Wild, new[] { new BattlePokemonGame.Shown("Pico", 3, "female", 24, "none") });

        _tool.Press(Shortcut.PlayerPokemon, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Hojas, nivel 9, hembra, 30 de 30 PS"));
    }

    // Without a partner the game doesn't tell the player's own apart, so the screen's order is said, not the battlers' (plan core/st-23, D1).
    [Test]
    public void WithoutAPartnerThePlayersSideIsHeardFromLeftToRight()
    {
        _battle.ExpectADoubleBattle(partner: false);
        _battle.ExpectOnTheLeft("Bolita");
        _battle.StartWithThePlayersSide(new[]
        {
            new BattlePokemonGame.Shown("Hojas", 15, "male", 17, "none", 43),
            new BattlePokemonGame.Shown("Bolita", 14, "female", 40, "none", 40),
        });

        _tool.Press(Shortcut.PlayerPokemon, held: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Bolita, nivel 14, hembra, 40 de 40 PS. Hojas, nivel 15, macho, 17 de 43 PS"));
    }

    private void Start(int pixels) =>
        _battle.Start(BattlePokemonGame.Kind.Trainer, new[] { new BattlePokemonGame.Shown("Brasa", 5, "male", pixels, "none") });

    private void StartTheExperienceBar(byte command, byte partySlot = 0)
    {
        _battle.StartWithThePlayersSide(new[] { BattlePokemonGame.DefaultPlayer });
        _battle.SetExperience(BattlePokemonGame.DefaultPlayer.Name, 48);
        _battle.SetCommand(BattlePokemonGame.DefaultPlayer.Name, command, partySlot);
    }

    private string PressShiftE()
    {
        _tool.Press(Shortcut.PlayerExperience, held: false);
        return _tool.Speech.Said.Last().Text;
    }

    private string PressH()
    {
        _tool.Press(Shortcut.OpposingPokemon, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
