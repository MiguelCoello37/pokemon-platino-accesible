using System.Collections.Generic;
using System.Text;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The text of a game message that has values in it, ready to say (`StringTemplate_Format`, pret/pokeplatinum,
/// src/string_template.c). A format code of the family the game uses for values holds the number of the value to put in
/// its place; every other code, and a value with no text, is left out, so nothing unknown is spoken as noise.
/// </summary>
internal static class GameTemplate
{
    /// <summary>The high byte of the type of every code that holds a value (`STRVAR_1`, whatever it prints).</summary>
    private const ushort ValueFamily = 0x0100;
    private const ushort FamilyMask = 0xFF00;
    private const int TypeOffset = 1;
    private const int FirstParameterOffset = 3;
    private const int FormatHeaderLength = 3;
    private const ushort FormatMarker = 0xFFFE;

    private const string CommaBreak = ", ";
    private const string SpaceBreak = " ";

    /// <summary>
    /// The text with the values in their places. A line break is a comma after a line that ends in a value (a date, a
    /// place), as the player asked, and a space after any other; one at the very end says nothing.
    /// </summary>
    public static string Format(ushort[] characters, IReadOnlyList<string?> values)
    {
        var text = new StringBuilder();
        string? pendingBreak = null;
        var endsInValue = false;
        var position = 0;
        while (position < characters.Length)
        {
            var code = characters[position];
            var length = CharCodes.Length(characters, position);
            if (code == CharCodes.NewLine)
            {
                pendingBreak = endsInValue ? CommaBreak : SpaceBreak;
            }
            else if (code == FormatMarker)
            {
                var value = ValueOf(characters, position, length, values);
                if (value is not null)
                {
                    Append(text, ref pendingBreak, value);
                    endsInValue = true;
                }
            }
            else if (GameText.IsSpace(code))
            {
                Append(text, ref pendingBreak, SpaceBreak);
                endsInValue = false;
            }
            else if (GameText.TryLetter(code, out var letter))
            {
                Append(text, ref pendingBreak, letter.ToString());
                endsInValue = false;
            }

            position += length;
        }

        return text.ToString().Trim();
    }

    private static string? ValueOf(ushort[] characters, int position, int length, IReadOnlyList<string?> values)
    {
        if (length <= FormatHeaderLength
            || (characters[position + TypeOffset] & FamilyMask) != ValueFamily)
        {
            return null;
        }

        var index = characters[position + FirstParameterOffset];
        return index < values.Count ? values[index] : null;
    }

    private static void Append(StringBuilder text, ref string? pendingBreak, string addition)
    {
        if (pendingBreak is not null)
        {
            AddSpaced(text, pendingBreak);
            pendingBreak = null;
        }

        AddSpaced(text, addition);
    }

    // A space after a space says nothing more.
    private static void AddSpaced(StringBuilder text, string addition)
    {
        if (addition == SpaceBreak && (text.Length == 0 || text[text.Length - 1] == ' '))
        {
            return;
        }

        text.Append(addition);
    }
}
