using System;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the criteria of the way through trees and rocks ask that no scenario shows (plan core/st-45, section 5).</summary>
public sealed partial class WayTests
{
    private const int RockLooks = 85;
    private const int RockScript = 10001;

    private const string OneRock = "#D#\n#R#\n#@#";

    [Test]
    public void AnObstacleAfterAJumpIsFacedAlready()
    {
        _map.Show("@\nv\n.\nT\nD", GameDoors.Maps["LAKE_VERITY"].Number, (0, 0), (170, 860));
        CanUse(SaveData.ForestBadge, SaveData.Cut);

        Assert.That(WayToTheCenter(), Is.EqualTo("salta abajo, corta el árbol, 2 abajo"));
    }

    [TestCase(".T.D\n.###\n@###", "2 arriba, corta el árbol a la derecha, 3 a la derecha", TestName = "A tree to the right is said to be there")]
    [TestCase("@.\n#T\n#D", "1 a la derecha, corta el árbol abajo, 2 abajo", TestName = "A tree below is said to be there")]
    public void WhereTheTreeIsIsSaid(string drawing, string heard)
    {
        Show(drawing);
        CanUse(SaveData.ForestBadge, SaveData.Cut);

        Assert.That(WayToTheCenter(), Is.EqualTo(heard));
    }

    [Test]
    public void TwoObstaclesInARowAreTwoStretchesEach()
    {
        Show("#D#\n#R#\n#R#\n#@#");
        CanUse(SaveData.CoalBadge, SaveData.RockSmash);

        Assert.That(WayToTheCenter(), Is.EqualTo("rompe la roca arriba, 1 arriba, rompe la roca, 2 arriba"));
    }

    [Test]
    public void AnEggThatKnowsTheMoveDoesntUseIt()
    {
        Show(OneRock);
        _save.SetBadge(SaveData.CoalBadge, true);
        _save.SetTeam(SaveData.Egg(SaveData.RockSmash));

        Assert.That(WayToTheCenter(), Is.EqualTo("No hay camino, hace falta la MO Golpe Roca"));
    }

    [Test]
    public void AFaintedPokemonAndSomeoneTravellingWithThePlayerDontMatter()
    {
        Show(OneRock);
        _save.SetBadge(SaveData.CoalBadge, true);
        _save.SetTeam(SaveData.Fainted(SaveData.RockSmash));
        _save.SetTravellingWithSomeone(true);

        Assert.That(WayToTheCenter(), Is.EqualTo("rompe la roca arriba, 2 arriba"));
    }

    [TestCase("the badge")]
    [TestCase("the team")]
    public void WhatTheMoveNeedsThatCantBeReadIsSaid(string unreadable)
    {
        Show(OneRock);
        CanUse(SaveData.CoalBadge, SaveData.RockSmash);
        Action forget = unreadable == "the badge" ? _save.ForgetTheBadges : _save.ForgetTheTeam;
        forget();

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void AMapWithNoObstaclesDoesntAskForTheTeam()
    {
        Show("D\n.\n@");
        _save.ForgetTheTeam();

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    [Test]
    public void ARockThatRunsNothingIsAWallAndNothingIsMissing()
    {
        Show("#D#\n#.#\n#@#");
        _places.AddObject(RockLooks, 170, 859, facing: 1);

        Assert.That(WayToTheCenter(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void FromTheWaterAnObstacleIsAWall()
    {
        Show(OneRock);
        CanUse(SaveData.CoalBadge, SaveData.RockSmash);
        _map.PutThePlayerSurfing();

        Assert.That(WayToTheCenter(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void TheWayToAnObstacleItselfEndsFacingIt()
    {
        Show("R\n.\n@");
        CanUse(SaveData.CoalBadge, SaveData.RockSmash);

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    [TestCase(true, "No hay camino, hacen falta la MO Corte, la medalla Bosque y la MO Golpe Roca",
        TestName = "Three things missing are listed")]
    [TestCase(false, "No hay camino, hacen falta la MO Corte, la medalla Bosque, la MO Golpe Roca y la medalla Lignito",
        TestName = "Four things missing are listed")]
    public void SeveralThingsMissing(bool hasTheCoalBadge, string heard)
    {
        Show("#D#\n#R#\n#T#\n#@#");
        _save.SetBadge(SaveData.CoalBadge, hasTheCoalBadge);

        Assert.That(WayToTheCenter(), Is.EqualTo(heard));
    }

    [Test]
    public void WhatIsMissingIsOfTheShortestWayNotOfTheOneThatLacksLeast()
    {
        Show("D...\nR##.\n.##T\n@...");
        // The long way lacks only Cut, the short one Rock Smash and its badge.
        _save.SetBadge(SaveData.ForestBadge, true);

        Assert.That(WayToTheCenter(), Is.EqualTo("No hay camino, hacen falta la MO Golpe Roca y la medalla Lignito"));
    }

    [Test]
    public void SomeoneOnTheSameTileKeepsItShut()
    {
        Show(OneRock);
        CanUse(SaveData.CoalBadge, SaveData.RockSmash);
        _places.AddObject(6, 170, 859, facing: 1);

        Assert.That(WayToTheCenter(), Is.EqualTo("No hay camino"));
    }

    private void CanUse(int badge, int move)
    {
        _save.SetBadge(badge, true);
        _save.Teach(move);
    }

    // The obstacles are places too, and may be nearer than the door the way goes to.
    private string WayToTheCenter()
    {
        for (var presses = 0; presses < 10; presses++)
        {
            if (Press(Shortcut.NextPlace).StartsWith("Centro Pokémon, ", StringComparison.Ordinal))
            {
                return PressG();
            }
        }

        Assert.Fail("the Pokémon Center is not among the places: " + _tool.Speech.Said.Last().Text);
        return string.Empty;
    }
}
