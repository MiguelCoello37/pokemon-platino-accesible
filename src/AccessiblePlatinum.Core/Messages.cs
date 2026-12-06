using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The project's own message text, one table per language.</summary>
public static class Messages
{
    private const string Fallback = "en";

    private static readonly Dictionary<string, Dictionary<MessageId, string>> Tables = new()
    {
        ["en"] = new()
        {
            [MessageId.Ready] = "Ready",
            [MessageId.MemoryUnreadable] = "Can't read the game's memory",
            [MessageId.SpeechUnavailable] = "Can't speak: no speech available",
        },
        ["es"] = new()
        {
            [MessageId.Ready] = "Listo",
            [MessageId.MemoryUnreadable] = "No puedo leer la memoria del juego",
            [MessageId.SpeechUnavailable] = "No puedo hablar: falta la voz",
        },
    };

    /// <summary>
    /// The text of a message. `languageCode` is a two-letter code; a language
    /// without translation gets English.
    /// </summary>
    public static string Text(MessageId message, string languageCode)
    {
        var table = Tables.TryGetValue(languageCode.ToLowerInvariant(), out var found) ? found : Tables[Fallback];
        return table[message];
    }
}
