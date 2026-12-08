namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A fake of a menu the player moves through: the start menu, Rowan's lists, the
/// overworld's Yes/No. The steps that move a selection act on whichever is on screen.
/// </summary>
public interface IMenuGame
{
    bool IsOnScreen { get; }

    /// <summary>The text of the selected option.</summary>
    string Selected { get; }

    int IndexOf(string option);

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does.</summary>
    void Press(ushort button, int selected);
}
