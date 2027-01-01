using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How a Pokémon is first told, wherever the game shows one: its name, level and
/// gender (ST-23, ST-52).
/// </summary>
internal static class PokemonHeading
{
    /// <summary>The three together; null when the name says nothing.</summary>
    public static string? Of(ushort[] name, int level, PokemonGender gender, string language) =>
        Parts(name, level, gender, language)?.Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));

    /// <summary>Each of the three apart, the gender only when it is shown; null when the name says nothing.</summary>
    public static IReadOnlyList<string>? Parts(ushort[] name, int level, PokemonGender gender, string language)
    {
        // With no gender of its own the game shows the one in the name, as with a Nidoran without a nickname (plan core/st-24, D2).
        if (gender == PokemonGender.None && name.Length > 0 && name[name.Length - 1] is CharCodes.Male or CharCodes.Female)
        {
            gender = name[name.Length - 1] == CharCodes.Male ? PokemonGender.Male : PokemonGender.Female;
            name = name.Take(name.Length - 1).ToArray();
        }

        if (NameOf(name) is not { } spoken)
        {
            return null;
        }

        var parts = new List<string> { spoken, Messages.Text(MessageId.Level, language, level) };
        if (gender != PokemonGender.None)
        {
            parts.Add(Messages.Text(gender == PokemonGender.Male ? MessageId.Male : MessageId.Female, language));
        }

        return parts;
    }

    /// <summary>The name as the game shows it, gender symbol and all; null when it says nothing.</summary>
    public static string? NameOf(ushort[] name)
    {
        var spoken = GameText.Speech(name, 0, name.Length).Trim();
        return spoken.Length == 0 ? null : spoken;
    }
}
