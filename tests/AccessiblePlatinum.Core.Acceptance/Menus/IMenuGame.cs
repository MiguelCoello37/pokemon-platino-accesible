namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A fake of a menu the player moves through. The steps of the suite that make a menu
/// appear, move its selection and close it act on any menu registered in <see cref="Menus"/>.
/// An option is the name the scenario says; each fake translates it to what it writes.
/// </summary>
public interface IMenuGame
{
    bool IsOnScreen { get; }

    string? Selected { get; }

    /// <summary>
    /// The menu appears with that option selected, or none, over the page or not. A fake whose game
    /// can't appear so says it with <see cref="System.ArgumentException"/>: the scenario is wrong.
    /// The lists, the Yes/No and the Bag refuse both variants; the start menu ignores the page
    /// because its fake only keeps it when asked; the battle's menus accept both.
    /// </summary>
    void Appear(string? selected, bool keepPage);

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does, or stays where it was.</summary>
    void Press(ushort button, string selected);

    void Close(ushort button);
}

/// <summary>The fakes whose game never shows its menu over a page or with nothing selected refuse a scenario that says so.</summary>
internal static class MenuAppearance
{
    public static string RequireOption(string? selected, bool keepPage, string menu) =>
        keepPage || selected is null
            ? throw new System.ArgumentException($"The {menu} appears over no page and with an option selected")
            : selected;
}
