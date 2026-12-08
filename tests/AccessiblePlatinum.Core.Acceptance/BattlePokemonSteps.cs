using System.Linq;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class BattlePokemonSteps
{
    private readonly BattlePokemonGame _battle;
    private readonly PlacesGame _places;
    private readonly ToolSession _tool;

    public BattlePokemonSteps(BattlePokemonGame battle, PlacesGame places, ToolSession tool)
    {
        _battle = battle;
        _places = places;
        _tool = tool;
    }

    [Given("a battle against a trainer where the opposing side shows:")]
    [Given("a double battle against a trainer where the opposing side shows, from left to right:")]
    public void GivenABattleAgainstATrainer(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Trainer, Shown(opposing));

    [Given("a battle against a wild Pokémon where the opposing side shows:")]
    public void GivenABattleAgainstAWildPokemon(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Wild, Shown(opposing));

    [Given("a battle in the Safari Zone where the opposing side shows:")]
    public void GivenABattleInTheSafariZone(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Safari, Shown(opposing));

    [Given("{string} has {int} of {int} HP, which the game doesn't show")]
    public void GivenTheHiddenHp(string name, int hp, int maximum) => _battle.SetHp(name, hp, maximum);

    [Given("the player has caught the species of {string}")]
    public void GivenThePlayerHasCaughtTheSpecies(string name) => _battle.SetCaught(name, caught: true);

    [Given("the player hasn't caught the species of {string}")]
    public void GivenThePlayerHasntCaughtTheSpecies(string name) => _battle.SetCaught(name, caught: false);

    [Given("the game has worked out a hit that will leave the HP bar of {string} at {int} pixels, and still shows {int}")]
    public void GivenTheGameHasWorkedOutAHit(string name, int pixelsLeft, int _) => _battle.WorkOutAHit(name, pixelsLeft);

    [Given("the game shows the HP bar of {string} at {int} pixels")]
    public void GivenTheGameShowsTheBar(string name, int pixels) => _battle.ShowAfterAHit(name, pixels);

    [Given("{string} has fainted and left the battle")]
    public void GivenThePokemonHasFaintedAndLeft(string name) => _battle.FaintAndLeave(name);

    [Given("the player has opened the Bag from the battle")]
    [Given("the player has opened the screen to change Pokémon from the battle")]
    public void GivenThePlayerHasOpenedAScreen() => _battle.OpenAScreen();

    [Given("a battle has started and the opposing Pokémon hasn't come out yet")]
    public void GivenTheOpposingPokemonHasntComeOut() => _battle.StartBeforeTheOpposingPokemonComesOut();

    [Given("the only opposing Pokémon in battle has fainted and left")]
    public void GivenTheOnlyOpposingPokemonHasLeft()
    {
        _battle.Start(BattlePokemonGame.Kind.Wild, new[] { new BattlePokemonGame.Shown("Pico", 3, "female", 0, "none") });
        _battle.FaintAndLeave("Pico");
    }

    [Given("the player is in the overworld, with no battle")]
    public void GivenThePlayerIsInTheOverworld()
    {
        var map = GameDoors.Maps["TWINLEAF_TOWN"];
        _places.Show(map.Number, map.Doors, 110, 880);
    }

    [Given("the player presses H")]
    [When("the player presses H")]
    public void WhenThePlayerPressesH() => Press(held: false);

    [When("the player holds H")]
    public void WhenThePlayerHoldsH()
    {
        Press(held: false);
        Press(held: true);
        Press(held: true);
    }

    private static BattlePokemonGame.Shown[] Shown(DataTable opposing) =>
        opposing.Rows.Select(row => new BattlePokemonGame.Shown(
            row["name"],
            int.Parse(row["level"]),
            row["gender"],
            int.Parse(row["filled pixels of the HP bar"]),
            row["condition"])).ToArray();

    private void Press(bool held)
    {
        _tool.Game!.Press(Shortcut.OpposingPokemon, held);
        _tool.WindowText = _tool.Game.WindowText;
    }
}
