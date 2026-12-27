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

    /// <summary>Say the walking way to the selected place, turn by turn, selecting the nearest when none is.</summary>
    Way,

    /// <summary>Go to the category before the current one, and say its name and how many of the map's places it holds.</summary>
    PreviousCategory,

    /// <summary>Say the current category and how many of the map's places it holds, without changing it.</summary>
    CurrentCategory,

    /// <summary>Go to the category after the current one, and say its name and how many of the map's places it holds.</summary>
    NextCategory,

    /// <summary>Say the opposing Pokémon in battle, as their boxes on the top screen show them.</summary>
    OpposingPokemon,

    /// <summary>Say the player's Pokémon in battle, as their boxes on the top screen show them.</summary>
    PlayerPokemon,

    /// <summary>Say the money the player has, where the screen shows it: a shop's list of items on sale; in the Bag opened to cook Poffins, the Poffins.</summary>
    Money,

    /// <summary>Say how full the experience bar of the player's Pokémon in battle is.</summary>
    PlayerExperience,

    /// <summary>Walk to the selected place by the way, selecting the nearest when none is; with a walk under way, stop it.</summary>
    Walk,

    /// <summary>Say the next move of the puzzle of the Veilstone or the Pastoria Gym.</summary>
    Hint,
}
