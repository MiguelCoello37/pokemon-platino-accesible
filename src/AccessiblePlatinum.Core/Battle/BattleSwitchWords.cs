namespace AccessiblePlatinum.Core;

/// <summary>The switch screen's own words, read from the cartridge each time. Null when they can't be read.</summary>
internal sealed class BattleSwitchWords
{
    private readonly BattleSwitchTexts _texts;
    private readonly RomWords _words;
    private readonly MoveWords _moveWords;

    public BattleSwitchWords(BattleSwitchTexts texts, RomWords words, MoveWords moveWords)
    {
        _texts = texts;
        _words = words;
        _moveWords = moveWords;
    }

    public string? Question() => _words.Text(_texts.Bank, _texts.Question);

    /// <summary>The word of a button of the menu, by its position; the arrow is the one the moves' screens use.</summary>
    public string? Button(int position) => position switch
    {
        BattleSwitchView.ChangeButton => _words.Text(_texts.Bank, _texts.Change),
        BattleSwitchView.DataButton => _words.Text(_texts.Bank, _texts.Data),
        BattleSwitchView.MovesButton => _words.Text(_texts.Bank, _texts.Moves),
        _ => _moveWords.GoBack(),
    };

    public string? GoBack() => _moveWords.GoBack();
}
