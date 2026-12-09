namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A fake of a menu the player moves through. The steps of the suite that make a menu
/// appear, move its selection and close it act on any menu registered in <see cref="Menus"/>.
/// An option is the name the scenario says; each fake translates it to what it writes.
/// </summary>
public interface IMenuGame
{
    bool IsOnScreen { get; }

    /// <summary>The name of the selected option; null when none is.</summary>
    string? Selected { get; }

    /// <summary>
    /// The menu appears with that option selected, or none, over the page or not. A fake whose game
    /// can't appear so says it with <see cref="System.ArgumentException"/>: the scenario is wrong.
    /// </summary>
    void Appear(string? selected, bool keepPage);

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does, or stays where it was.</summary>
    void Press(ushort button, string selected);

    /// <summary>The player chooses with A or leaves with another button, and the menu closes.</summary>
    void Close(ushort button);
}
