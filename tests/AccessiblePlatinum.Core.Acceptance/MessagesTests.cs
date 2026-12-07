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
        // Three arguments are the most any message takes; one placeholder too many throws.
        var text = Messages.Text(message, language, "first", "second", "third");

        Assert.That(text, Is.Not.Empty);
        Assert.That(text, Does.Not.Contain("{"));
    }
}
