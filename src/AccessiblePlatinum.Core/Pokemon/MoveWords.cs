namespace AccessiblePlatinum.Core;

/// <summary>
/// A move as the cartridge tells it, read each time it is asked for (plan core/st-20, D3): its name, its type's
/// name, its data and description, and the moves menu's button to go back. Null when they can't be read, or
/// decode to nothing.
/// </summary>
internal sealed class MoveWords
{
    // A move's data, 16 bytes (`MoveTable` in pret/pokeplatinum, commit 79f40c4: include/move_table.h); the type at 4
    // was also found by a script over the user's ROM (plan core/st-20, section 1).
    private const uint FieldsOffset = 2;
    private const int ClassIndex = 0;
    private const int PowerIndex = 1;
    private const int TypeIndex = 2;
    private const int AccuracyIndex = 3;
    private const int PpIndex = 4;

    // From the class to the PP: class, power, type, accuracy, PP.
    private const int FieldsLength = 5;

    private readonly IRom _rom;
    private readonly RomTable _table;
    private readonly RomWords _words;

    public MoveWords(IRom rom, RomTable table, RomWords words)
    {
        _rom = rom;
        _table = table;
        _words = words;
    }

    public string? Name(int move) => _words.Text(_table.MoveNamesBank, move);

    public string? TypeName(int move) => Fields(move) is { } fields ? _words.Text(_table.TypeNamesBank, fields[TypeIndex]) : null;

    public MoveData? Data(int move) => Fields(move) is { } fields
        ? new MoveData((MoveClass)fields[ClassIndex], fields[PowerIndex], fields[AccuracyIndex], fields[PpIndex])
        : null;

    public string? Description(int move) => _words.Text(_table.MoveDescriptionsBank, move);

    public string? ClassName(MoveClass moveClass) => moveClass switch
    {
        MoveClass.Physical => _words.Text(_table.ForgetMoveTexts.Bank, _table.ForgetMoveTexts.Physical),
        MoveClass.Special => _words.Text(_table.ForgetMoveTexts.Bank, _table.ForgetMoveTexts.Special),
        MoveClass.Status => _words.Text(_table.ForgetMoveTexts.Bank, _table.ForgetMoveTexts.Status),
        _ => null,
    };

    public string? GoBack() => _words.Text(_table.BattleTexts.Bank, _table.BattleTexts.MovesGoBack);

    private byte[]? Fields(int move)
    {
        var fields = new byte[FieldsLength];
        return RomArchive.TryFindMember(_rom, _table.MoveDataFile, move, out var data, out var length)
            && length >= FieldsOffset + FieldsLength && _rom.TryReadBytes(data + FieldsOffset, fields)
            ? fields
            : null;
    }
}
