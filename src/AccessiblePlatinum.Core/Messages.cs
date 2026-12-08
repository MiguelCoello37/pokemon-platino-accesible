using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The project's own message text, one table per language.</summary>
public static class Messages
{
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
            [MessageId.TrainerCardOption] = "{0}, trainer card",
            [MessageId.NothingToTouch] = "Nothing to touch",
            [MessageId.Joined] = "{0}, {1}",
            [MessageId.PlaceNumbered] = "{0} {1}",
            [MessageId.AccessNumbered] = "{0}, access {1}",
            [MessageId.StepsLeft] = "{0} left",
            [MessageId.StepsRight] = "{0} right",
            [MessageId.StepsUp] = "{0} up",
            [MessageId.StepsDown] = "{0} down",
            [MessageId.Here] = "here",
            [MessageId.NoPlaces] = "No places",
            [MessageId.NoConnections] = "No connections",
            [MessageId.AllCategory] = "All",
            [MessageId.ConnectionsCategory] = "Connections",
            [MessageId.PlacesCategory] = "Places",
            [MessageId.NotNow] = "Not now",
            [MessageId.Move] = "{0}, {1}, {2} of {3} PP",
            [MessageId.EmptyMoveSlot] = "Empty",
            [MessageId.Level] = "level {0}",
            [MessageId.Male] = "male",
            [MessageId.Female] = "female",
            [MessageId.Percent] = "{0} percent",
            [MessageId.HpOf] = "{0} of {1} HP",
            [MessageId.Asleep] = "asleep",
            [MessageId.Poisoned] = "poisoned",
            [MessageId.Burned] = "burned",
            [MessageId.Frozen] = "frozen",
            [MessageId.Paralyzed] = "paralyzed",
            [MessageId.Caught] = "caught",
            [MessageId.Sentences] = "{0}. {1}",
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
            [MessageId.TrainerCardOption] = "{0}, ficha de entrenador",
            [MessageId.NothingToTouch] = "Nada que tocar",
            [MessageId.Joined] = "{0}, {1}",
            [MessageId.PlaceNumbered] = "{0} {1}",
            [MessageId.AccessNumbered] = "{0}, acceso {1}",
            [MessageId.StepsLeft] = "{0} a la izquierda",
            [MessageId.StepsRight] = "{0} a la derecha",
            [MessageId.StepsUp] = "{0} arriba",
            [MessageId.StepsDown] = "{0} abajo",
            [MessageId.Here] = "aquí",
            [MessageId.NoPlaces] = "No hay lugares",
            [MessageId.NoConnections] = "No hay conexiones",
            [MessageId.AllCategory] = "Todos",
            [MessageId.ConnectionsCategory] = "Conexiones",
            [MessageId.PlacesCategory] = "Lugares",
            [MessageId.NotNow] = "Ahora no",
            [MessageId.Move] = "{0}, {1}, {2} de {3} PP",
            [MessageId.EmptyMoveSlot] = "Vacío",
            [MessageId.Level] = "nivel {0}",
            [MessageId.Male] = "macho",
            [MessageId.Female] = "hembra",
            [MessageId.Percent] = "{0} por ciento",
            [MessageId.HpOf] = "{0} de {1} PS",
            [MessageId.Asleep] = "dormido",
            [MessageId.Poisoned] = "envenenado",
            [MessageId.Burned] = "quemado",
            [MessageId.Frozen] = "congelado",
            [MessageId.Paralyzed] = "paralizado",
            [MessageId.Caught] = "capturado",
            [MessageId.Sentences] = "{0}. {1}",
        },
    };

    /// <summary>Whether the project has its messages in this two-letter language.</summary>
    public static bool HasTranslation(string languageCode) => Tables.ContainsKey(languageCode.ToLowerInvariant());

    /// <summary>
    /// The text of a message, with its arguments in place. `languageCode` is a
    /// two-letter code; a language without translation gets English.
    /// </summary>
    public static string Text(MessageId message, string languageCode, params object[] arguments) =>
        Translations.Text(Tables, message, languageCode, arguments);
}
