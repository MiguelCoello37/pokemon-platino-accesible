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

    private string PressH()
    {
        _tool.Press(Shortcut.OpposingPokemon, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
