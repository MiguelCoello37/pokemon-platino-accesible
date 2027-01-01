namespace AccessiblePlatinum.Core;

/// <summary>Tells a press towards an end the selection is already at: the game moves nothing, and the option is said again.</summary>
internal static class PressPastAnEnd
{
    /// <summary>Whether one of the presses is towards an end the caller says the selection is at.</summary>
    public static bool In(Buttons pressed, bool up, bool down, bool left = false, bool right = false) =>
        (up && (pressed & Buttons.Up) != 0)
        || (down && (pressed & Buttons.Down) != 0)
        || (left && (pressed & Buttons.Left) != 0)
        || (right && (pressed & Buttons.Right) != 0);

    /// <summary>The same for a list whose four ends count.</summary>
    public static bool In(Buttons pressed, ListView list) =>
        In(pressed, list.IsAtEdge(Buttons.Up), list.IsAtEdge(Buttons.Down), list.IsAtEdge(Buttons.Left), list.IsAtEdge(Buttons.Right));
}
