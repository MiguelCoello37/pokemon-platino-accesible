namespace AccessiblePlatinum.Core;

/// <summary>The word the actions menu shows in a place. Null when it can't be read, or decodes to nothing.</summary>
internal sealed class ActionWords
{
    private readonly RomWords _words;
    private readonly BattleTexts _texts;

    public ActionWords(RomWords words, BattleTexts texts)
    {
        _words = words;
        _texts = texts;
    }

    public string? Word(ActionsMenuView menu, ActionPlace place) => _words.Text(_texts.Bank, Entry(menu, place));

    private int Entry(ActionsMenuView menu, ActionPlace place) => place switch
    {
        ActionPlace.Top => menu.SafariZone ? _texts.Ball : _texts.Fight,
        ActionPlace.BottomLeft => menu.SafariZone ? _texts.Bait : _texts.Bag,
        ActionPlace.BottomRight => menu.SafariZone ? _texts.Mud : _texts.Pokemon,
        _ => menu.GoBackButton ? _texts.ActionsGoBack : _texts.Run,
    };
}
