namespace AccessiblePlatinum.Core;

/// <summary>What the start menu holds: the selected option, whether it is the trainer card, and its characters.</summary>
internal sealed class StartMenuView
{
    public StartMenuView(int selected, bool selectedIsTrainerCard, ushort[] selectedCharacters)
    {
        Selected = selected;
        SelectedIsTrainerCard = selectedIsTrainerCard;
        SelectedCharacters = selectedCharacters;
    }

    /// <summary>The selected option, from 0.</summary>
    public int Selected { get; }

    /// <summary>Whether the selected option opens the trainer card, whose text is only the player's name.</summary>
    public bool SelectedIsTrainerCard { get; }

    /// <summary>The selected option's text, in the game's characters.</summary>
    public ushort[] SelectedCharacters { get; }
}
