namespace AccessiblePlatinum.Core;

/// <summary>The game's own words, read from the cartridge's texts each time they are asked for (plan core/st-20, D3).</summary>
internal sealed class RomWords
{
    private readonly IRom _rom;
    private readonly int _textsFile;

    public RomWords(IRom rom, int textsFile)
    {
        _rom = rom;
        _textsFile = textsFile;
    }

    /// <summary>A text of a bank, ready to say; null when it can't be read, or decodes to nothing.</summary>
    public string? Text(int bank, int entry)
    {
        if (RomText.Read(_rom, _textsFile, bank, entry) is not { } characters)
        {
            return null;
        }
        var text = GameText.Speech(characters, 0, characters.Length);
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }
}
