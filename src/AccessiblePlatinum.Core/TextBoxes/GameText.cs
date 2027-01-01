using System.Collections.Generic;
using System.Text;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Turns the game's characters into text for speech. Only what speech can say is
/// kept: anything else, and every format code, is left out, so an unknown code
/// is never spoken as noise.
/// </summary>
public static class GameText
{
    // Codes from pret/pokeplatinum's tools/msgenc/charmap.txt, 0x0121 to 0x01E8.
    private const ushort FirstDigit = 0x0121;
    private const ushort FirstCapital = 0x012B;
    private const ushort FirstSmall = 0x0145;
    private const ushort FirstLatinOne = 0x015F; // À (U+00C0); the rest of Latin-1 follows in order, up to ÿ at 0x019E.
    private const ushort LastLatinOne = 0x019E;
    private const char FirstLatinOneLetter = 'À';
    private const char Multiplication = '×';
    private const char Division = '÷';

    private static readonly ushort[] Spaces = { 0x0001, 0x01DE, 0x01E2, CharCodes.NewLine };

    private static readonly Dictionary<ushort, char> Table = BuildTable();

    /// <summary>The text to say for the characters from `start` up to `end`, in one line.</summary>
    public static string Speech(ushort[] characters, int start, int end)
    {
        var text = new StringBuilder();
        var position = start;
        while (position < end && position < characters.Length)
        {
            var code = characters[position];
            position += CharCodes.Length(characters, position);
            if (System.Array.IndexOf(Spaces, code) >= 0)
            {
                AddSpace(text);
            }
            else if (Table.TryGetValue(code, out var letter))
            {
                text.Append(letter);
            }
        }

        return text.ToString().Trim();
    }

    /// <summary>Whether the code is one speech says as a space: a space or a line break.</summary>
    internal static bool IsSpace(ushort code) => System.Array.IndexOf(Spaces, code) >= 0;

    /// <summary>The letter, digit or sign a code stands for; false for any other code.</summary>
    internal static bool TryLetter(ushort code, out char letter) => Table.TryGetValue(code, out letter);

    private static void AddSpace(StringBuilder text)
    {
        if (text.Length > 0 && text[text.Length - 1] != ' ')
        {
            text.Append(' ');
        }
    }

    private static Dictionary<ushort, char> BuildTable()
    {
        var table = new Dictionary<ushort, char>();
        for (var i = 0; i < 10; i++)
        {
            table[(ushort)(FirstDigit + i)] = (char)('0' + i);
        }

        for (var i = 0; i < 26; i++)
        {
            table[(ushort)(FirstCapital + i)] = (char)('A' + i);
            table[(ushort)(FirstSmall + i)] = (char)('a' + i);
        }

        for (var code = FirstLatinOne; code <= LastLatinOne; code++)
        {
            var letter = (char)(FirstLatinOneLetter + (code - FirstLatinOne));
            if (letter != Multiplication && letter != Division)
            {
                table[(ushort)code] = letter;
            }
        }

        const string symbols = "ŒœŞşªº";
        for (var i = 0; i < symbols.Length; i++)
        {
            table[(ushort)(0x019F + i)] = symbols[i];
        }

        // 0x01A9 to 0x01C5, without 0x01A5 to 0x01A8 (¹ ² ³ $) and 0x01B7, 0x01B8 (《 》).
        AddRun(table, 0x01A9, "¡¿!?,.…·/‘’“”„");
        AddRun(table, 0x01B9, "()♂♀+-*#=&~:;");
        table[0x01D0] = '@';
        table[0x01D2] = '%';
        table[0x01E8] = '°';
        return table;
    }

    private static void AddRun(Dictionary<ushort, char> table, ushort first, string letters)
    {
        for (var i = 0; i < letters.Length; i++)
        {
            table[(ushort)(first + i)] = letters[i];
        }
    }
}
