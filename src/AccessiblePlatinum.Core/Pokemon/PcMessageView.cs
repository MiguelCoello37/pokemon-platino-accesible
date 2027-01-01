namespace AccessiblePlatinum.Core;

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
