namespace AccessiblePlatinum.Core;

/// <summary>Where a page starts and ends in a text's characters: `End` is the stop, or the text's end, and isn't part of it.</summary>
public readonly struct PageSpan : System.IEquatable<PageSpan>
{
    public PageSpan(int start, int end)
    {
        Start = start;
        End = end;
    }

    public int Start { get; }

    public int End { get; }

    public bool Equals(PageSpan other) => Start == other.Start && End == other.End;

    public override bool Equals(object? obj) => obj is PageSpan other && Equals(other);

    public override int GetHashCode() => (Start * 397) ^ End;
}

/// <summary>Finds the page of a text that holds a character, by its stops.</summary>
public static class GamePage
{
    /// <summary>
    /// The page that holds the character at `index` (`characters.Length` for
    /// the end of the text). A timed pause isn't a stop.
    /// </summary>
    public static PageSpan Holding(ushort[] characters, int index)
    {
        var start = 0;
        var position = 0;
        while (position < index && position < characters.Length)
        {
            var length = CharCodes.Length(characters, position);
            if (CharCodes.IsStop(characters, position) && position + length <= index)
            {
                start = position + length;
            }

            position += length;
        }

        var end = position;
        while (end < characters.Length && !CharCodes.IsStop(characters, end))
        {
            end += CharCodes.Length(characters, end);
        }

        return new PageSpan(start, end);
    }
}
