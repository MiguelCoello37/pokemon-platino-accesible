namespace AccessiblePlatinum.Core;

/// <summary>
/// The moves menu's words, read from the cartridge each time they are asked for
/// (plan core/st-20, D3): a move's name, its type's name and the button to go back.
/// Null when they can't be read, or decode to nothing.
/// </summary>
internal sealed class MoveWords
{
    // A move's data, 16 bytes: its type is byte 4, as the script over the user's ROM found (plan core/st-20, section 1).
    private const uint TypeOffset = 4;

    private readonly IRom _rom;
    private readonly RomTable _table;

    public MoveWords(IRom rom, RomTable table)
    {
        _rom = rom;
        _table = table;
    }

    public string? Name(int move) => Text(_table.MoveNamesBank, move);

    public string? TypeName(int move)
    {
        var type = new byte[1];
        if (!RomArchive.TryFindMember(_rom, _table.MoveDataFile, move, out var data, out var length)
            || length <= TypeOffset || !_rom.TryReadBytes(data + TypeOffset, type))
        {
            return null;
        }
        return Text(_table.TypeNamesBank, type[0]);
    }

    public string? GoBack() => Text(_table.BattleTextsBank, _table.GoBackText);

    private string? Text(int bank, int entry)
    {
        if (RomText.Read(_rom, _table.TextsFile, bank, entry) is not { } characters)
        {
            return null;
        }
        var text = GameText.Speech(characters, 0, characters.Length);
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }
}
