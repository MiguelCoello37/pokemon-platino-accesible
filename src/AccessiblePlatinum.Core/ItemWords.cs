namespace AccessiblePlatinum.Core;

/// <summary>
/// The Bag's description of its selected entry, read from the cartridge each time it is asked
/// for (plan core/st-20, D3): an item's, or what the game shows for the entry that closes the Bag.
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

    public string? Description(BagList list) => list.ClosesTheBag
        ? _words.Text(_texts.BagBank, _texts.CloseBagEntry)
        : _words.Text(_texts.DescriptionsBank, list.Item);
}
