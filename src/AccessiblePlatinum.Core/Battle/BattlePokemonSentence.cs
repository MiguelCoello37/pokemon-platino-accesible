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
        if (PokemonHeading.Of(pokemon.Name, pokemon.Level, pokemon.Gender, _language) is not { } heading)
        {
            return null;
        }

        var parts = new List<string> { heading };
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
