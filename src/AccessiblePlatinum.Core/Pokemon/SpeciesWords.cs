namespace AccessiblePlatinum.Core;

/// <summary>The species' names, read from the cartridge's texts each time they are asked for (plan core/st-35, section 2).</summary>
internal sealed class SpeciesWords
{
    private readonly RomWords _words;
    private readonly int _bank;

    public SpeciesWords(RomWords words, int bank)
    {
        _words = words;
        _bank = bank;
    }

    /// <summary>The name of a species by its number; null when it can't be read.</summary>
    public string? Name(int species) => _words.Text(_bank, species);
}
