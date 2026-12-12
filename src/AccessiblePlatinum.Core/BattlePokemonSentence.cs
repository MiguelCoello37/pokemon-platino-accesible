using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How a battle's box is said (ST-24, ST-23): the name, the level, the gender, the HP, the
/// status condition and the caught mark, in that order. The HP are the bar as a percentage
/// on the opposing side, and the numbers left and maximum on the player's.
/// </summary>
internal sealed class BattlePokemonSentence
{
    private readonly string _language;

    public BattlePokemonSentence(string language)
    {
        _language = language;
    }

    /// <summary>The whole sentence; null when the name says nothing.</summary>
    public string? Of(BattlePokemonView pokemon)
    {
        var name = pokemon.Name;
        var gender = pokemon.Gender;

        // A box with no gender of its own shows the one in the name, as with a Nidoran without a nickname (plan core/st-24, D2).
        if (gender == BoxGender.None && name.Length > 0 && name[name.Length - 1] is CharCodes.Male or CharCodes.Female)
        {
            gender = name[name.Length - 1] == CharCodes.Male ? BoxGender.Male : BoxGender.Female;
            name = name.Take(name.Length - 1).ToArray();
        }

        if (Spoken(name) is not { } spoken)
        {
            return null;
        }

        var parts = new List<string> { spoken, Messages.Text(MessageId.Level, _language, pokemon.Level) };
        if (gender != BoxGender.None)
        {
            parts.Add(Messages.Text(gender == BoxGender.Male ? MessageId.Male : MessageId.Female, _language));
        }

        parts.Add(pokemon.Side == BattleSide.Player
            ? Messages.Text(MessageId.HpOf, _language, pokemon.Hp, pokemon.MaximumHp)
            : Messages.Text(MessageId.Percent, _language, Gauge.Percent(pokemon.FilledPixels, HpBar.Pixels)));
        if (Condition(pokemon.Condition) is { } condition)
        {
            parts.Add(Messages.Text(condition, _language));
        }

        if (pokemon.Caught)
        {
            parts.Add(Messages.Text(MessageId.Caught, _language));
        }

        return parts.Aggregate((first, second) => Messages.Text(MessageId.Joined, _language, first, second));
    }

    /// <summary>The name as the box shows it, gender symbol and all; null when it says nothing.</summary>
    public string? NameOf(BattlePokemonView pokemon) => Spoken(pokemon.Name);

    private static string? Spoken(ushort[] name)
    {
        var spoken = GameText.Speech(name, 0, name.Length).Trim();
        return spoken.Length == 0 ? null : spoken;
    }

    private static MessageId? Condition(BoxCondition condition) => condition switch
    {
        BoxCondition.Asleep => MessageId.Asleep,
        BoxCondition.Poisoned => MessageId.Poisoned,
        BoxCondition.Burned => MessageId.Burned,
        BoxCondition.Frozen => MessageId.Frozen,
        BoxCondition.Paralyzed => MessageId.Paralyzed,
        _ => null,
    };
}
