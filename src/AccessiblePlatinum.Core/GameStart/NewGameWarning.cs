using System.Collections.Generic;
using System.Text;

namespace AccessiblePlatinum.Core;

/// <summary>New Game's warning, ready to say, from the game's characters (plan core/st-13, D3 and D4).</summary>
public static class NewGameWarning
{
    /// <summary>The drawing of the D-pad, the first of the warning's `+`; the others join buttons.</summary>
    private const char DPad = '+';

    /// <summary>
    /// A line break is a space, or a full stop and a space when the line before ends in a letter or a digit and the
    /// next one starts with a capital; the first `+` is left out. Empty when nothing decodes.
    /// </summary>
    public static string Speech(ushort[] characters)
    {
        var text = new StringBuilder();
        foreach (var line in Lines(characters))
        {
            if (text.Length > 0)
            {
                var stops = char.IsLetterOrDigit(text[text.Length - 1]) && char.IsUpper(line[0]);
                text.Append(stops ? ". " : " ");
            }

            text.Append(line);
        }

        var spoken = text.ToString();
        var pad = spoken.IndexOf(DPad);
        return pad < 0 ? spoken : spoken.Remove(pad, 1).Replace("  ", " ").Trim();
    }

    private static IEnumerable<string> Lines(ushort[] characters)
    {
        var start = 0;
        for (var i = 0; i <= characters.Length; i++)
        {
            if (i < characters.Length && characters[i] != CharCodes.NewLine)
            {
                continue;
            }

            var line = GameText.Speech(characters, start, i);
            start = i + 1;
            if (line.Length > 0)
            {
                yield return line;
            }
        }
    }
}
