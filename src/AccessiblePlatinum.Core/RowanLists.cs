namespace AccessiblePlatinum.Core;

/// <summary>Where Rowan's screen keeps its list: in his own structure.</summary>
internal static class RowanLists
{
    private const uint ListOpen = 1;

    /// <summary>
    /// The list Rowan's screen has open; null when there is none, or the running
    /// screen isn't his. His screen is told by its structure and its list pointing
    /// to each other: the list's window is the one inside the structure, and its
    /// options are the ones the structure points to (plan core/st-09, D2).
    /// </summary>
    public static ListView? Find(IMemory memory, AddressTable addresses)
    {
        if (!RowanScreen.TryRead(memory, addresses, out var screen) || screen is null || screen.ChoiceBoxState != ListOpen)
        {
            return null;
        }

        var list = ListMenus.Read(memory, screen.ListMenu);
        return list is not null
            && list.WindowAddress == screen.ChoiceBoxWindow
            && list.OptionsAddress == screen.Choices
            ? list
            : null;
    }
}
