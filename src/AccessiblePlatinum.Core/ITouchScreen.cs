namespace AccessiblePlatinum.Core;

/// <summary>The DS's bottom screen, which the project can touch for the player. Implemented by the tool; the core knows no emulator.</summary>
public interface ITouchScreen
{
    /// <summary>Touches that point of the bottom screen once, in pixels from its top left corner, as soon as the game runs.</summary>
    void Touch(byte x, byte y);
}
