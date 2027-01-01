namespace AccessiblePlatinum.Core;

/// <summary>
/// How the switch screen is said: the question; a Pokémon of the list as the team screen says it, then
/// whether it fights, then its place; the word of the button to go back; and the buttons of a Pokémon's menu.
/// </summary>
internal sealed class BattleSwitchSentence
{
    private readonly TeamSentence _team;
    private readonly BattleSwitchWords _words;
    private readonly string _language;

    public BattleSwitchSentence(TeamSentence team, BattleSwitchWords words, string language)
    {
        _team = team;
        _words = words;
        _language = language;
    }

    public string Question() => _words.Question() ?? Unreadable();

    /// <summary>What the cursor is on, on the list: a Pokémon with its place, or the button to go back.</summary>
    public string Entry(BattleSwitchView view, int position)
    {
        if (position == BattleSwitchView.ListGoBackPosition)
        {
            return _words.GoBack() ?? Unreadable();
        }

        if (position >= view.Members.Count)
        {
            return Unreadable();
        }

        var member = view.Members[position];
        if (_team.MemberLine(member.View) is not { } line)
        {
            return Unreadable();
        }

        var sentence = member.IsFighting ? _team.Join(line, Messages.Text(MessageId.InBattle, _language)) : line;
        return Messages.Text(MessageId.ListOption, _language, sentence, position + 1, view.Members.Count);
    }

    /// <summary>The button of the menu the cursor is on.</summary>
    public string Button(int position) => _words.Button(position) ?? Unreadable();

    private string Unreadable() => Messages.Text(MessageId.MemoryUnreadable, _language);
}
