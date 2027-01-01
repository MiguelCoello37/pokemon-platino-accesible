using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What the player can do while the game asks for something; T repeats it, unlike a message (glossary: prompt).</summary>
public enum PromptId
{
    /// <summary>Arguments: the key.</summary>
    TouchBall,
}

/// <summary>The project's prompt text, one table per language.</summary>
public static class Prompts
{
    private static readonly Dictionary<string, Dictionary<PromptId, string>> Tables = new()
    {
        ["en"] = new()
        {
            [PromptId.TouchBall] = "Press {0} to touch the Poké Ball",
        },
        ["es"] = new()
        {
            [PromptId.TouchBall] = "Pulsa {0} para tocar la Poké Ball",
        },
    };

    /// <summary>The text of a prompt, with its arguments in place. `languageCode` is a two-letter code.</summary>
    public static string Text(PromptId prompt, string languageCode, params object[] arguments) =>
        Translations.Text(Tables, prompt, languageCode, arguments);
}
