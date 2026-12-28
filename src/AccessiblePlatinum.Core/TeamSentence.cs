using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How the team screen is said: the selected entry (ST-52), a Pokémon's name, level, gender, HP,
/// condition, held item and position, or with a word in the place of the HP (ST-87); an egg and its position; or the word of the button that leaves;
/// and the menus of a Pokémon with the game's question (ST-53).
/// </summary>
internal sealed class TeamSentence
{
    private readonly RomWords _words;
    private readonly TeamTexts _texts;
    private readonly PanelWords _panelWords;
    private readonly string _language;

    public TeamSentence(RomWords words, TeamTexts texts, PanelWords panelWords, string language)
    {
        _words = words;
        _texts = texts;
        _panelWords = panelWords;
        _language = language;
    }

    public string Entry(TeamScreenView view)
    {
        if (view.OnLeaveButton)
        {
            return _words.Text(_texts.Bank, _texts.LeaveEntry) ?? Messages.Text(MessageId.MemoryUnreadable, _language);
        }

        var member = view.Members[view.Cursor];
        if ((view.Panel is { } panel ? Worded(member, panel) : MemberLine(member)) is not { } line)
        {
            return Messages.Text(MessageId.MemoryUnreadable, _language);
        }

        return Messages.Text(MessageId.ListOption, _language, WithItem(line, member), view.Cursor + 1, view.Members.Count);
    }

    /// <summary>The selected option of the open menu with its position.</summary>
    public string Option(ListView menu) =>
        Messages.Text(MessageId.ListOption, _language, Read(menu.SelectedCharacters), menu.Selected + 1, menu.Count);

    /// <summary>The game's question and then the selected option of its menu.</summary>
    public string Asked(ushort[] question, ListView menu) => Messages.Text(MessageId.Asked, _language, Read(question), Option(menu));

    /// <summary>What the game asks a Pokémon for, and then the selected entry.</summary>
    public string AskedEntry(ushort[] question, TeamScreenView view) => Messages.Text(MessageId.Asked, _language, Read(question), Entry(view));

    public string Question(ushort[] question) => Read(question);

    private static string Read(ushort[] characters) => GameText.Speech(characters, 0, characters.Length);

    /// <summary>
    /// What both screens say of a member: its heading, HP and condition, or the word for an egg. Null when its
    /// name can't be read. The screen of the team adds its item.
    /// </summary>
    public string? MemberLine(TeamMemberView member)
    {
        if (member.IsEgg)
        {
            return Messages.Text(MessageId.Egg, _language);
        }

        if (member.Name is not { } name || PokemonHeading.Of(name, member.Level, member.Gender, _language) is not { } heading)
        {
            return null;
        }

        return WithCondition(Join(heading, Messages.Text(MessageId.HpOf, _language, member.Hp, member.MaximumHp)), member);
    }

    public string Join(string first, string second) => Messages.Text(MessageId.Joined, _language, first, second);

    // The word goes right after the name, or after the egg's. Without it the player could take the Pokémon for able: null (plan core/st-87, D3).
    private string? Worded(TeamMemberView member, WordedPanel panel)
    {
        if (_panelWords.Of(panel) is not { } word)
        {
            return null;
        }

        if (member.IsEgg)
        {
            return Join(Messages.Text(MessageId.Egg, _language), word);
        }

        return member.Name is { } name && PokemonHeading.Parts(name, member.Level, member.Gender, _language) is { } parts
            ? WithCondition(new[] { parts[0], word }.Concat(parts.Skip(1)).Aggregate(Join), member)
            : null;
    }

    private string WithCondition(string line, TeamMemberView member) =>
        Condition(member.Condition) is { } condition ? Join(line, Messages.Text(condition, _language)) : line;

    private string WithItem(string line, TeamMemberView member) =>
        member.HoldsItem && !member.IsEgg ? Join(line, Messages.Text(MessageId.HoldsItem, _language)) : line;

    public static MessageId? Condition(TeamCondition condition) => condition switch
    {
        TeamCondition.Paralyzed => MessageId.Paralyzed,
        TeamCondition.Frozen => MessageId.Frozen,
        TeamCondition.Asleep => MessageId.Asleep,
        TeamCondition.Poisoned => MessageId.Poisoned,
        TeamCondition.Burned => MessageId.Burned,
        TeamCondition.Fainted => MessageId.Fainted,
        _ => null,
    };
}
