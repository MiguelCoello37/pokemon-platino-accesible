using System.Collections.Generic;
using System.Globalization;

namespace AccessiblePlatinum.Core;

/// <summary>How the project's texts are looked up in their tables, one per two-letter language.</summary>
internal static class Translations
{
    private const string Fallback = "en";

    /// <summary>A language without translation gets English.</summary>
    public static string Text<TId>(Dictionary<string, Dictionary<TId, string>> tables, TId id, string languageCode, object[] arguments)
        where TId : notnull
    {
        var table = tables.TryGetValue(languageCode.ToLowerInvariant(), out var found) ? found : tables[Fallback];
        return string.Format(CultureInfo.InvariantCulture, table[id], arguments);
    }
}
