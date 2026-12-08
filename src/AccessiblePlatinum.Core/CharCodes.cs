namespace AccessiblePlatinum.Core;

/// <summary>
/// The game's character codes that shape a text, as pret/pokeplatinum names them
/// (src/render_text.c, src/charcode.c, tools/msgenc/charmap.txt). The same in
/// every ROM version.
/// </summary>
internal static class CharCodes
{
    /// <summary>A line break.</summary>
    public const ushort NewLine = 0xE000;

    /// <summary>The stop where the game waits for A and clears the box (charmap `25BC`).</summary>
    public const ushort WaitClear = 0x25BC;

    /// <summary>The stop where the game waits for A and scrolls one line (charmap `25BD`).</summary>
    public const ushort WaitScroll = 0x25BD;

    /// <summary>The male and female symbols (charmap `01BB` and `01BC`), which a Pokémon's name may end with.</summary>
    public const ushort Male = 0x01BB;
    public const ushort Female = 0x01BC;

    /// <summary>Ends a text kept in a fixed room, such as a Pokémon's name.</summary>
    public const ushort End = 0xFFFF;

    /// <summary>Opens a format code: the marker, a type, a count and that many parameters.</summary>
    private const ushort FormatMarker = 0xFFFE;

    /// <summary>The type of the format code that moves the text (CHAR_CONTROL_MOVE).</summary>
    private const ushort MoveType = 0xFE06;

    /// <summary>The parameter of a move that waits for A and clears (`0xFE01`).</summary>
    private const ushort MoveWaitClear = 0xFE01;

    /// <summary>The parameter of a move that waits for A and scrolls (`0xFE00`).</summary>
    private const ushort MoveScroll = 0xFE00;

    private const int FormatHeaderLength = 3;

    /// <summary>How many characters the code at `index` takes: one, or the whole format code.</summary>
    public static int Length(ushort[] characters, int index)
    {
        if (characters[index] != FormatMarker || index + FormatHeaderLength > characters.Length)
        {
            return 1;
        }

        var length = FormatHeaderLength + characters[index + 2];
        return index + length > characters.Length ? characters.Length - index : length;
    }

    /// <summary>Whether the code at `index` is a stop: the game waits there for A.</summary>
    public static bool IsStop(ushort[] characters, int index)
    {
        var code = characters[index];
        if (code == WaitClear || code == WaitScroll)
        {
            return true;
        }

        return code == FormatMarker
            && index + FormatHeaderLength + 1 <= characters.Length
            && characters[index + 1] == MoveType
            && characters[index + 2] >= 1
            && (characters[index + 3] == MoveWaitClear || characters[index + 3] == MoveScroll);
    }
}
