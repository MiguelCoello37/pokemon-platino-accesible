using System.Collections.Generic;
using System.Globalization;

namespace AccessiblePlatinum.Core;

/// <summary>The project's own message text, one table per language.</summary>
public static class Messages
{
    private const string Fallback = "en";

    private static readonly Dictionary<string, Dictionary<MessageId, string>> Tables = new()
    {
        ["en"] = new()
        {
            [MessageId.MemoryUnreadable] = "Can't read the game's memory",
            [MessageId.SpeechUnavailable] = "Can't speak: no speech available",
            [MessageId.EmulatorMissing] = "BizHawk not found. Put BizHawk {0} in the {1} folder, next to the launcher",
            [MessageId.EmulatorWrongVersion] = "This is BizHawk {0}, and version {1} is needed",
            [MessageId.ChooseRom] = "Choose your Pokémon Platinum ROM",
            [MessageId.RomNotChosen] = "No ROM was chosen",
            [MessageId.EmulatorNotStarted] = "Can't open BizHawk. If it is already open, close it and try again",
            [MessageId.VersionReady] = "Ready. {0}, {1}",
            [MessageId.VersionUnsupported] = "Unsupported version: {0}, revision {1}",
            [MessageId.GamePlatinum] = "Platinum",
            [MessageId.LanguageSpanish] = "Spanish",
            [MessageId.ListOption] = "{0}, {1} of {2}",
            [MessageId.PromptTouchBall] = "Press {0} to touch the Poké Ball",
            [MessageId.NothingToTouch] = "Nothing to touch",
        },
        ["es"] = new()
        {
            [MessageId.MemoryUnreadable] = "No puedo leer la memoria del juego",
            [MessageId.SpeechUnavailable] = "No puedo hablar: falta la voz",
            [MessageId.EmulatorMissing] = "No encuentro BizHawk. Pon BizHawk {0} en la carpeta {1}, junto al lanzador",
            [MessageId.EmulatorWrongVersion] = "Este BizHawk es la versión {0} y hace falta la {1}",
            [MessageId.ChooseRom] = "Elige la ROM de Pokémon Platino",
            [MessageId.RomNotChosen] = "No has elegido ninguna ROM",
            [MessageId.EmulatorNotStarted] = "No puedo abrir BizHawk. Si ya está abierto, ciérralo y prueba otra vez",
            [MessageId.VersionReady] = "Listo. {0}, {1}",
            [MessageId.VersionUnsupported] = "Versión no compatible: {0}, revisión {1}",
            [MessageId.GamePlatinum] = "Platino",
            [MessageId.LanguageSpanish] = "español",
            [MessageId.ListOption] = "{0}, {1} de {2}",
            [MessageId.PromptTouchBall] = "Pulsa {0} para tocar la Poké Ball",
            [MessageId.NothingToTouch] = "Nada que tocar",
        },
    };

    /// <summary>Whether the project has its messages in this two-letter language.</summary>
    public static bool HasTranslation(string languageCode) => Tables.ContainsKey(languageCode.ToLowerInvariant());

    /// <summary>
    /// The text of a message, with its arguments in place. `languageCode` is a
    /// two-letter code; a language without translation gets English.
    /// </summary>
    public static string Text(MessageId message, string languageCode, params object[] arguments)
    {
        var table = Tables.TryGetValue(languageCode.ToLowerInvariant(), out var found) ? found : Tables[Fallback];
        return string.Format(CultureInfo.InvariantCulture, table[message], arguments);
    }
}
