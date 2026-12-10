namespace AccessiblePlatinum.Core;

/// <summary>How a party gauge is said (ST-41): the side, its Pokémon, those standing and, if any, those with a status condition.</summary>
internal sealed class PartyGaugeSentence
{
    private readonly string _language;

    public PartyGaugeSentence(string language)
    {
        _language = language;
    }

    public string Of(PartyGaugeView gauge, BattleSide side)
    {
        var parts = Joined(
            Messages.Text(MessageId.PartyGaugePokemon, _language, gauge.Pokemon),
            Messages.Text(MessageId.PartyGaugeStanding, _language, gauge.Standing));
        if (gauge.WithCondition > 0)
        {
            parts = Joined(parts, Messages.Text(MessageId.PartyGaugeWithCondition, _language, gauge.WithCondition));
        }

        var message = side == BattleSide.Player ? MessageId.PartyGaugeOurs : MessageId.PartyGaugeTheirs;
        return Messages.Text(message, _language, parts);
    }

    private string Joined(string first, string second) => Messages.Text(MessageId.Joined, _language, first, second);
}
