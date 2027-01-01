namespace AccessiblePlatinum.Core;

/// <summary>The battle Bag's own words, and the items' names and descriptions, read from the cartridge each time. Null when they can't be read.</summary>
internal sealed class BattleBagWords
{
    private readonly BattleBagTexts _texts;
    private readonly RomWords _words;
    private readonly ItemWords _itemWords;
    private readonly MoveWords _moveWords;

    public BattleBagWords(BattleBagTexts texts, RomWords words, ItemWords itemWords, MoveWords moveWords)
    {
        _texts = texts;
        _words = words;
        _itemWords = itemWords;
        _moveWords = moveWords;
    }

    public string? Use() => _words.Text(_texts.Bank, _texts.Use);

    public string? LastUsedLabel() => _words.Text(_texts.Bank, _texts.LastUsed);

    public string? GoBack() => _moveWords.GoBack();

    public string? ItemName(int item) => _itemWords.Name(item);

    public string? ItemDescription(int item) => _itemWords.Description(item);
}
