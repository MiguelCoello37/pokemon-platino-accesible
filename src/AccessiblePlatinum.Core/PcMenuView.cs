using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The menus the PC draws over the team window.</summary>
internal enum PcMenuKind
{
    /// <summary>The Pokémon's: store, summary, marks, release and cancel.</summary>
    Pokemon,
    Marks,
    YesNo,
}

/// <summary>A menu of the PC's menu graphics: what its items are, which is selected and the marks that are set.</summary>
internal sealed class PcMenuView
{
    public PcMenuView(PcMenuKind kind, IReadOnlyList<int> items, int selected, byte marks)
    {
        Kind = kind;
        Items = items;
        Selected = selected;
        Marks = marks;
    }

    public PcMenuKind Kind { get; }

    /// <summary>Each item's number in the game; its label is a text of the box menus, except the marks' pictures.</summary>
    public IReadOnlyList<int> Items { get; }

    public int Selected { get; }

    /// <summary>The marks of the Pokémon that are set, a bit for each, from the circle.</summary>
    public byte Marks { get; }

    public int SelectedItem => Items[Selected];

    public bool IsMarkSet(int mark) => (Marks & (1 << mark)) != 0;
}

/// <summary>A message the PC writes in its box: the game's id for it and the text already formatted with the names.</summary>
internal sealed class PcMessageView
{
    public PcMessageView(uint id, ushort[]? text)
    {
        Id = id;
        Text = text;
    }

    public uint Id { get; }

    /// <summary>The game's characters; null when they can't be read.</summary>
    public ushort[]? Text { get; }
}
