namespace AccessiblePlatinum.Core;

/// <summary>
/// The names and descriptions of items and of the entry that closes the Bag, read from the cartridge each time it is asked
/// for (plan core/st-20, D3).
/// Null when it can't be read, or decodes to nothing.
/// </summary>
internal sealed class ItemWords
{
    private readonly RomWords _words;
    private readonly ItemTexts _texts;

    public ItemWords(RomWords words, ItemTexts texts)
    {
        _words = words;
        _texts = texts;
    }

    public string? Name(int item) => _words.Text(_texts.NamesBank, item);

    public string? Description(int item) => _words.Text(_texts.DescriptionsBank, item);

    public string? CloseBagDescription() => _words.Text(_texts.BagBank, _texts.CloseBagEntry);
}
