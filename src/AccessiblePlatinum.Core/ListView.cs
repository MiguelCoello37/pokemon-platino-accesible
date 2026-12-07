namespace AccessiblePlatinum.Core;

/// <summary>What a list holds: where its window and options are, how many options, the selected one and its characters.</summary>
internal sealed class ListView
{
    public ListView(uint windowAddress, uint optionsAddress, int count, int selected, ushort[] selectedCharacters)
    {
        WindowAddress = windowAddress;
        OptionsAddress = optionsAddress;
        Count = count;
        Selected = selected;
        SelectedCharacters = selectedCharacters;
    }

    /// <summary>The address of the window the list is drawn in.</summary>
    public uint WindowAddress { get; }

    /// <summary>The address of its options.</summary>
    public uint OptionsAddress { get; }

    public int Count { get; }

    /// <summary>The selected option, from 0.</summary>
    public int Selected { get; }

    /// <summary>The selected option's text, in the game's characters.</summary>
    public ushort[] SelectedCharacters { get; }

    public bool SelectedIsFirst => Selected == 0;

    public bool SelectedIsLast => Selected == Count - 1;
}
