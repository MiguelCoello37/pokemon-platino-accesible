namespace AccessiblePlatinum.Core;

/// <summary>What tells an application of the game from the others: its overlay and its main function, both.</summary>
public sealed class GameApplication
{
    public GameApplication(uint overlay, uint main)
    {
        Overlay = overlay;
        Main = main;
    }

    public uint Overlay { get; }

    public uint Main { get; }
}
