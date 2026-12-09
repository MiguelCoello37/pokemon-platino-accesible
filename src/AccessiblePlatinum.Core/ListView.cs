using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What a list holds: where its window and options are, how many options, the selected one and its characters,
/// and how the options lie: in how many columns (numbered by column, as the game's `Menu` does) and whether
/// left and right turn a page.
/// </summary>
internal sealed class ListView
{
    public ListView(uint windowAddress, uint optionsAddress, int count, int selected, ushort[] selectedCharacters, int columns = 1, bool turnsPages = false)
    {
        WindowAddress = windowAddress;
        OptionsAddress = optionsAddress;
        Count = count;
        Selected = selected;
        SelectedCharacters = selectedCharacters;
        Columns = columns;
        TurnsPages = turnsPages;
    }

    /// <summary>The address of the window the list is drawn in.</summary>
    public uint WindowAddress { get; }

    /// <summary>The address of its options.</summary>
    public uint OptionsAddress { get; }

    public int Count { get; }

    /// <summary>The selected option, from 0.</summary>
    public int Selected { get; }

    /// <summary>The selected option's text, in the game's characters.</summary>
    public ushort[] SelectedCharacters { get; }

    public int Columns { get; }

    /// <summary>Whether left and right turn a page of the list: then they press past its first and last option.</summary>
    public bool TurnsPages { get; }

    public int Rows => Math.Max(1, Count / Math.Max(1, Columns));

    /// <summary>The selected option's row, from 1.</summary>
    public int Row => (Selected % Rows) + 1;

    /// <summary>The selected option's column, from 1.</summary>
    public int Column => (Selected / Rows) + 1;

    /// <summary>The same list, whose left and right turn a page of it.</summary>
    public ListView TurningPages() => new(WindowAddress, OptionsAddress, Count, Selected, SelectedCharacters, Columns, turnsPages: true);

    public bool SelectedIsFirst => Selected == 0;

    public bool SelectedIsLast => Selected == Count - 1;

    /// <summary>Whether the selection is where the game doesn't move it when the player presses towards `direction`.</summary>
    public bool IsAtEdge(Buttons direction) => direction switch
    {
        Buttons.Up => Row == 1,
        Buttons.Down => Row == Rows,
        Buttons.Left => Columns > 1 ? Column == 1 : TurnsPages && SelectedIsFirst,
        Buttons.Right => Columns > 1 ? Column == Columns : TurnsPages && SelectedIsLast,
        _ => false,
    };
}
