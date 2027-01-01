using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic with many cases: every prompt has a text in every language, with its arguments in place.</summary>
public sealed class PromptsTests
{
    private static IEnumerable<TestCaseData> EveryPromptInEveryLanguage()
    {
        foreach (PromptId prompt in Enum.GetValues(typeof(PromptId)))
        {
            foreach (var language in new[] { "es", "en", "fr" })
            {
                yield return new TestCaseData(prompt, language).SetName($"{prompt}_{language}");
            }
        }
    }

    [TestCaseSource(nameof(EveryPromptInEveryLanguage))]
    public void TheTextHasNoPlaceholderLeft(PromptId prompt, string language)
    {
        // One argument is the most any prompt takes; one placeholder too many throws.
        var text = Prompts.Text(prompt, language, "first");

        Assert.That(text, Is.Not.Empty);
        Assert.That(text, Does.Not.Contain("{"));
    }
}
