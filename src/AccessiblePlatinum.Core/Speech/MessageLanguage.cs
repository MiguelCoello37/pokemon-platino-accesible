namespace AccessiblePlatinum.Core;

/// <summary>The language the project's messages are said in (vision principle 5).</summary>
public static class MessageLanguage
{
    private const string Fallback = "en";

    /// <summary>
    /// The first of the ROM's language and the display language that has a
    /// translation; English when neither has.
    /// </summary>
    public static string Choose(string? romLanguage, string displayLanguage)
    {
        if (romLanguage is not null && Messages.HasTranslation(romLanguage))
        {
            return romLanguage;
        }

        return Messages.HasTranslation(displayLanguage) ? displayLanguage : Fallback;
    }
}
