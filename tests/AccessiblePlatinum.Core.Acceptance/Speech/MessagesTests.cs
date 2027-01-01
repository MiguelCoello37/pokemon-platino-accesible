using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: every message has a text in every language, with its arguments in place.</summary>
public sealed class MessagesTests
{
    private static IEnumerable<TestCaseData> EveryMessageInEveryLanguage()
    {
        foreach (MessageId message in Enum.GetValues(typeof(MessageId)))
        {
            foreach (var language in new[] { "es", "en", "fr" })
            {
                yield return new TestCaseData(message, language).SetName($"{message}_{language}");
            }
        }
    }

    [TestCaseSource(nameof(EveryMessageInEveryLanguage))]
    public void TheTextHasNoPlaceholderLeft(MessageId message, string language)
    {
        // Seven arguments are the most any message takes; one placeholder too many throws.
        var text = Messages.Text(message, language, "first", "second", "third", "fourth", "fifth", "sixth", "seventh");

        Assert.That(text, Is.Not.Empty);
        Assert.That(text, Does.Not.Contain("{"));
    }

    // The scenarios hear the categories in Spanish (ST-26, criteria 1, 3 and 5).
    [TestCase(MessageId.AllCategory, "All, 5")]
    [TestCase(MessageId.ConnectionsCategory, "Connections, 5")]
    [TestCase(MessageId.PlacesCategory, "Places, 5")]
    public void ACategoryInEnglish(MessageId category, string heard) =>
        Assert.That(Messages.Text(MessageId.Joined, "en", Messages.Text(category, "en"), 5), Is.EqualTo(heard));

    [Test]
    public void NoConnectionsInEnglish() =>
        Assert.That(Messages.Text(MessageId.NoConnections, "en"), Is.EqualTo("No connections"));

    // The scenarios hear the moves menu in Spanish; these are its two messages in English.
    [Test]
    public void AMoveInEnglish() =>
        Assert.That(Messages.Text(MessageId.Move, "en", "Tackle", "Normal", 35, 35), Is.EqualTo("Tackle, Normal, 35 of 35 PP"));

    [Test]
    public void AnEmptySlotInEnglish() =>
        Assert.That(Messages.Text(MessageId.EmptyMoveSlot, "en"), Is.EqualTo("Empty"));

    // The data screen's messages (ST-54), heard in Spanish by the scenarios.
    [TestCase(MessageId.DataPage, "5. 9. 7")]
    [TestCase(MessageId.Species, "species: 5")]
    [TestCase(MessageId.TypeOne, "type: 5")]
    [TestCase(MessageId.TypeTwo, "type: 5 and 9")]
    [TestCase(MessageId.Item, "item: 5")]
    [TestCase(MessageId.DexNumber, "No. 5")]
    [TestCase(MessageId.OriginalTrainer, "original trainer: 5")]
    [TestCase(MessageId.TrainerId, "ID number 5")]
    [TestCase(MessageId.ExperiencePoints, "experience points 5")]
    [TestCase(MessageId.ToNextLevel, "to the next level 5")]
    [TestCase(MessageId.Shiny, "shiny")]
    [TestCase(MessageId.Pokerus, "Pokérus")]
    [TestCase(MessageId.PokerusCured, "Pokérus cured")]
    [TestCase(MessageId.Markings, "markings: 5")]
    [TestCase(MessageId.MarkCircle, "circle")]
    [TestCase(MessageId.MarkTriangle, "triangle")]
    [TestCase(MessageId.MarkSquare, "square")]
    [TestCase(MessageId.MarkHeart, "heart")]
    [TestCase(MessageId.MarkStar, "star")]
    [TestCase(MessageId.MarkDiamond, "diamond")]
    public void ADataMessageInEnglish(MessageId message, string text) =>
        Assert.That(Messages.Text(message, "en", 5, 9, 7), Is.EqualTo(text));

    // The forget-move screen's messages (ST-62), heard in Spanish by the scenarios.
    [TestCase(MessageId.NewMove, "New: 5")]
    [TestCase(MessageId.MovePp, "5 of 9 PP")]
    [TestCase(MessageId.MovePower, "power 5")]
    [TestCase(MessageId.MoveAccuracy, "accuracy 5")]
    [TestCase(MessageId.NoPower, "no power")]
    [TestCase(MessageId.NoAccuracy, "no accuracy")]
    public void AForgetMoveMessageInEnglish(MessageId message, string text) =>
        Assert.That(Messages.Text(message, "en", 5, 9), Is.EqualTo(text));

    [Test]
    public void TheExperienceBarInEnglish()
    {
        Assert.That(Messages.Text(MessageId.ExperiencePercent, "en", 67), Is.EqualTo("experience 67 percent"));
        Assert.That(Messages.Text(MessageId.MaximumLevel, "en"), Is.EqualTo("maximum level"));
    }

    // The scenarios hear the opposing Pokémon in Spanish; this is one whole sentence's messages in English.
    [Test]
    public void AnOpposingPokemonInEnglish()
    {
        var parts = new[]
        {
            "Brasa",
            Messages.Text(MessageId.Level, "en", 5),
            Messages.Text(MessageId.Female, "en"),
            Messages.Text(MessageId.Percent, "en", 83),
            Messages.Text(MessageId.Poisoned, "en"),
            Messages.Text(MessageId.Caught, "en"),
        };
        var sentence = parts.Aggregate((first, second) => Messages.Text(MessageId.Joined, "en", first, second));

        Assert.That(
            Messages.Text(MessageId.Sentences, "en", sentence, Messages.Text(MessageId.Male, "en")),
            Is.EqualTo("Brasa, level 5, female, 83 percent, poisoned, caught. male"));
    }

    // The scenarios hear the player's Pokémon in Spanish.
    [Test]
    public void ThePlayersHpInEnglish() =>
        Assert.That(Messages.Text(MessageId.HpOf, "en", 17, 23), Is.EqualTo("17 of 23 HP"));

    // The scenarios hear the Bag in Spanish; these are its messages in English.
    [TestCase(MessageId.BagItemsCount, "Medicine, 8 items")]
    [TestCase(MessageId.BagOneItem, "Medicine, 1 item")]
    public void ABagsPocketInEnglish(MessageId message, string heard) =>
        Assert.That(Messages.Text(message, "en", "Medicine", 8), Is.EqualTo(heard));

    [Test]
    public void ATmBelowTenInEnglishKeepsTheZero() =>
        Assert.That(Messages.Text(MessageId.BagTm, "en", 1, "Roar"), Is.EqualTo("TM01 Roar"));

    [Test]
    public void AnHmInEnglishHasNoZero() =>
        Assert.That(Messages.Text(MessageId.BagHm, "en", 1, "Cut"), Is.EqualTo("HM1 Cut"));

    [TestCase(MessageId.BagOneUnit, "1 unit")]
    [TestCase(MessageId.BagClose, "Close Bag")]
    [TestCase(MessageId.BagRegistered, "registered")]
    [TestCase(MessageId.PocketTmsAndHms, "TMs and HMs")]
    public void TheBagsWordsInEnglish(MessageId message, string heard) =>
        Assert.That(Messages.Text(message, "en"), Is.EqualTo(heard));

    [TestCase(MessageId.PartyGaugeTheirs, "Rival: 3")]
    [TestCase(MessageId.PartyGaugeOurs, "Your team: 3")]
    [TestCase(MessageId.PartyGaugePokemon, "3 Pokémon")]
    [TestCase(MessageId.PartyGaugeStanding, "3 standing")]
    [TestCase(MessageId.PartyGaugeWithCondition, "3 with a status condition")]
    public void ThePartyGaugeInEnglish(MessageId message, string heard) =>
        Assert.That(Messages.Text(message, "en", 3), Is.EqualTo(heard));

    [Test]
    public void SentencesThatEndInTheirOwnStopAreJoinedWithASpace() =>
        Assert.That(Messages.Text(MessageId.StoppedSentences, "en", "Jolly nature.", "Likes to run."), Is.EqualTo("Jolly nature. Likes to run."));
}
