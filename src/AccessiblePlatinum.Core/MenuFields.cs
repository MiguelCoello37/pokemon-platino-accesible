namespace AccessiblePlatinum.Core;

/// <summary>What a `Menu` holds: where its options and window are, how many options, and the selected one.</summary>
internal sealed class MenuFields
{
    public MenuFields(uint choices, uint window, int count, int cursorPos)
    {
        Choices = choices;
        Window = window;
        Count = count;
        CursorPos = cursorPos;
    }

    /// <summary>The address of its options, a `StringList`.</summary>
    public uint Choices { get; }

    /// <summary>The address of the window it is drawn in.</summary>
    public uint Window { get; }

    public int Count { get; }

    /// <summary>The selected option, from 0.</summary>
    public int CursorPos { get; }
}
