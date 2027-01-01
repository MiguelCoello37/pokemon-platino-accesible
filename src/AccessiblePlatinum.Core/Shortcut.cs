namespace AccessiblePlatinum.Core;

/// <summary>
/// What the player can ask for with one of the project's keys, in the game's window; the tool chooses the keys.
/// What each one does is said here and nowhere else.
/// </summary>
public enum Shortcut
{
    /// <summary>
    /// Say again what the screen shown has selected, interrupting; with no screen of its own, the page, interrupting,
    /// and then the selected option and the prompt, without interrupting; with none, say nothing.
    /// </summary>
    RepeatPage,

    /// <summary>
    /// Touch the touch screen where the game waits for a touch, saying nothing; otherwise say why nothing was touched,
    /// interrupting.
    /// </summary>
    TouchScreen,

    /// <summary>
    /// Say the datum before the current one, on a screen whose data are said one by one; with none, select the place of
    /// the map before the selected one, nearer the player, and say it with its steps. It interrupts; outside the
    /// overworld it says it isn't the moment.
    /// </summary>
    PreviousPlace,

    /// <summary>As <see cref="PreviousPlace"/>, with the current datum or the selected place, with the steps from where the player is now.</summary>
    SelectedPlace,

    /// <summary>As <see cref="PreviousPlace"/>, with the datum or the place after, further from the player.</summary>
    NextPlace,

    /// <summary>
    /// Say the walking way to the selected place, turn by turn, selecting the nearest when none is, interrupting; outside
    /// the overworld, say it isn't the moment (ST-43).
    /// </summary>
    Way,

    /// <summary>
    /// Go to the category before the current one, and say its name and how many of the map's places it holds,
    /// interrupting; outside the overworld, change nothing and say it isn't the moment (ST-26).
    /// </summary>
    PreviousCategory,

    /// <summary>As <see cref="PreviousCategory"/>, with the current category, without changing it.</summary>
    CurrentCategory,

    /// <summary>As <see cref="PreviousCategory"/>, with the category after the current one.</summary>
    NextCategory,

    /// <summary>
    /// Say the opposing Pokémon in battle, as their boxes on the top screen show them, from left to right, interrupting;
    /// with none, say it isn't the moment (ST-24).
    /// </summary>
    OpposingPokemon,

    /// <summary>
    /// Say the player's Pokémon in battle, as their boxes on the top screen show them, the player's own first,
    /// interrupting; with none, say it isn't the moment (ST-23).
    /// </summary>
    PlayerPokemon,

    /// <summary>
    /// Say how much the player has of what the screen shows, interrupting: the money, in a shop's list of items on sale;
    /// the Poffins, in the Bag opened to cook them. Elsewhere, say nothing.
    /// </summary>
    Money,

    /// <summary>
    /// Say how full the experience bar of the player's Pokémon in battle is, interrupting; with no bar on screen, say it
    /// isn't the moment (ST-51).
    /// </summary>
    PlayerExperience,

    /// <summary>
    /// Walk to the selected place by the way, selecting the nearest when none is, and say where to; with a walk under way,
    /// stop it. It interrupts; with a task of the game's, outside the overworld, or moving in a way that isn't on foot, on
    /// the bike or surfing, it says it isn't the moment (ST-63).
    /// </summary>
    Walk,

    /// <summary>
    /// Say the next move of the gym's puzzle, interrupting: which punching bag to hit and which way in the Veilstone Gym,
    /// which button to step on in the Pastoria Gym. Elsewhere and while the puzzle moves, say it isn't the moment
    /// (ST-74, ST-79).
    /// </summary>
    Hint,
}
