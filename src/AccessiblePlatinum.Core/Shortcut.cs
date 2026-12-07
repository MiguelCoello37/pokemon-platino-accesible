namespace AccessiblePlatinum.Core;

/// <summary>What the player can ask for with one of the project's keys, in the game's window.</summary>
public enum Shortcut
{
    /// <summary>Say again the page on screen, the selected option and the prompt.</summary>
    RepeatPage,

    /// <summary>Touch the screen where the game waits for a touch.</summary>
    TouchScreen,
}

/// <summary>
/// The letter of each shortcut's key: the tool binds it, and a prompt names it, so
/// both say the same key.
/// </summary>
public static class ShortcutLetters
{
    public const char RepeatPage = 'T';

    /// <summary>C and not P: P alone is BizHawk's "Quick Load" (plan tool/st-10, D1).</summary>
    public const char TouchScreen = 'C';
}
