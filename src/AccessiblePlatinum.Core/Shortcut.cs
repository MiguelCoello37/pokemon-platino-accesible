namespace AccessiblePlatinum.Core;

/// <summary>What the player can ask for with one of the project's keys, in the game's window; the tool chooses the keys.</summary>
public enum Shortcut
{
    /// <summary>Say again the page on screen, the selected option and the prompt.</summary>
    RepeatPage,

    /// <summary>Touch the touch screen where the game waits for a touch.</summary>
    TouchScreen,

    /// <summary>Select the place before the selected one, nearer the player, and say it.</summary>
    PreviousPlace,

    /// <summary>Say the selected place again, with the steps from where the player is now.</summary>
    SelectedPlace,

    /// <summary>Select the place after the selected one, further from the player, and say it.</summary>
    NextPlace,

    /// <summary>Say the opposing Pokémon in battle, as their boxes on the top screen show them.</summary>
    OpposingPokemon,

    /// <summary>Say the player's Pokémon in battle, as their boxes on the top screen show them.</summary>
    PlayerPokemon,
}
