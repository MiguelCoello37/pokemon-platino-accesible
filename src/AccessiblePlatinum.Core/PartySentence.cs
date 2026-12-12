namespace AccessiblePlatinum.Core;

/// <summary>
/// How the selected entry of the team screen is said (ST-52): a Pokémon's name, level, gender, HP,
/// condition, held item and position; an egg and its position; or the word of the button that leaves.
/// </summary>
internal sealed class PartySentence
{
    private readonly RomWords _words;
    private readonly PartyTexts _texts;
    private readonly string _language;

    public PartySentence(RomWords words, PartyTexts texts, string language)
    {
        _words = words;
        _texts = texts;
        _language = language;
    }

    public string Entry(PartyScreenView view)
    {
        if (view.OnLeaveButton)
        {
            return _words.Text(_texts.Bank, _texts.LeaveEntry) ?? Messages.Text(MessageId.MemoryUnreadable, _language);
        }

        var member = view.Members[view.Cursor];
        if (Of(member) is not { } sentence)
        {
            return Messages.Text(MessageId.MemoryUnreadable, _language);
        }

        return Messages.Text(MessageId.ListOption, _language, sentence, view.Cursor + 1, view.Members.Count);
    }

    private string? Of(PartyMemberView member)
    {
        if (member.IsEgg)
        {
            return Messages.Text(MessageId.Egg, _language);
        }

        if (member.Name is not { } name || PokemonHeading.Of(name, member.Level, member.Gender, _language) is not { } heading)
        {
            return null;
        }

        var sentence = Join(heading, Messages.Text(MessageId.HpOf, _language, member.Hp, member.MaximumHp));
        if (Condition(member.Condition) is { } condition)
        {
            sentence = Join(sentence, Messages.Text(condition, _language));
        }

        return member.HoldsItem ? Join(sentence, Messages.Text(MessageId.HoldsItem, _language)) : sentence;
    }

    private string Join(string first, string second) => Messages.Text(MessageId.Joined, _language, first, second);

    private static MessageId? Condition(PartyCondition condition) => condition switch
    {
        PartyCondition.Paralyzed => MessageId.Paralyzed,
        PartyCondition.Frozen => MessageId.Frozen,
        PartyCondition.Asleep => MessageId.Asleep,
        PartyCondition.Poisoned => MessageId.Poisoned,
        PartyCondition.Burned => MessageId.Burned,
        PartyCondition.Fainted => MessageId.Fainted,
        _ => null,
    };
}
