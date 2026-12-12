using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How a Pokémon is first told, wherever the game shows one: its name, level and
/// gender (ST-23, ST-52).
/// </summary>
internal static class PokemonHeading
{
    /// <summary>The three together; null when the name says nothing.</summary>
    public static string? Of(ushort[] name, int level, PokemonGender gender, string language)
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

        var heading = Messages.Text(MessageId.Joined, language, spoken, Messages.Text(MessageId.Level, language, level));
        return gender == PokemonGender.None
            ? heading
            : Messages.Text(MessageId.Joined, language, heading, Messages.Text(gender == PokemonGender.Male ? MessageId.Male : MessageId.Female, language));
    }

    /// <summary>The name as the game shows it, gender symbol and all; null when it says nothing.</summary>
    public static string? NameOf(ushort[] name)
    {
        var spoken = GameText.Speech(name, 0, name.Length).Trim();
        return spoken.Length == 0 ? null : spoken;
    }
}

/// <summary>The gender of a Pokémon, numbered as the game keeps it.</summary>
internal enum PokemonGender
{
    Male = 0,
    Female = 1,
    None = 2,
}
