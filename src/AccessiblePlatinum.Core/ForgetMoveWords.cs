namespace AccessiblePlatinum.Core;

/// <summary>The forget-move screen's own words, read from the cartridge each time. Null when they can't be read.</summary>
internal sealed class ForgetMoveWords
{
    private readonly ForgetMoveTexts _texts;
    private readonly RomWords _words;

    public ForgetMoveWords(ForgetMoveTexts texts, RomWords words)
    {
        _texts = texts;
        _words = words;
    }

    public string? ClassName(MoveClass moveClass) => moveClass switch
    {
        MoveClass.Physical => _words.Text(_texts.Bank, _texts.Physical),
        MoveClass.Special => _words.Text(_texts.Bank, _texts.Special),
        MoveClass.Status => _words.Text(_texts.Bank, _texts.Status),
        _ => null,
    };

    public string? Confirm(bool newMove) => _words.Text(_texts.Bank, newMove ? _texts.ConfirmNew : _texts.Confirm);

    public string? HmWarning() => _words.Text(_texts.Bank, _texts.HmWarning);
}
