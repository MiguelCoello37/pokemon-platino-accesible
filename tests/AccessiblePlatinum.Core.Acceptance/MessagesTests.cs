using System;
using System.Collections.Generic;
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
        // Four arguments are the most any message takes; one placeholder too many throws.
        var text = Messages.Text(message, language, "first", "second", "third", "fourth");

        Assert.That(text, Is.Not.Empty);
        Assert.That(text, Does.Not.Contain("{"));
    }

    // The scenarios hear the moves menu in Spanish; these are its two messages in English.
    [Test]
    public void AMoveInEnglish() =>
        Assert.That(Messages.Text(MessageId.Move, "en", "Tackle", "Normal", 35, 35), Is.EqualTo("Tackle, Normal, 35 of 35 PP"));

    [Test]
    public void AnEmptySlotInEnglish() =>
        Assert.That(Messages.Text(MessageId.EmptyMoveSlot, "en"), Is.EqualTo("Empty"));
}
