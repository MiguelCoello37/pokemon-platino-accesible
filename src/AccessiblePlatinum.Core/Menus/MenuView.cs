namespace AccessiblePlatinum.Core;

/// <summary>What a `Menu` holds: where its options and window are, how many rows of options, in how many columns, and the selected one.</summary>
internal sealed class MenuView
{
    public MenuView(uint choices, uint window, int count, int cursorPos, int columns)
    {
        Choices = choices;
        Window = window;
        Count = count;
        CursorPos = cursorPos;
        Columns = columns;
    }

    /// <summary>The address of its options, a `StringList`.</summary>
    public uint Choices { get; }

    /// <summary>The address of the window it is drawn in.</summary>
    public uint Window { get; }

    /// <summary>How many options a column holds (the game's `ySize`); all the options when there is one column.</summary>
    public int Count { get; }

    /// <summary>The selected option, from 0, counted by column.</summary>
    public int CursorPos { get; }

    public int Columns { get; }
}
