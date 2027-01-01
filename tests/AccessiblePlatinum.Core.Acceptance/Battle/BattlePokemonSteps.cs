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
    public void GivenABattleAgainstATrainer(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Trainer, Opposing(opposing));

    [Given("a battle against a wild Pokémon where the opposing side shows:")]
    public void GivenABattleAgainstAWildPokemon(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Wild, Opposing(opposing));

    [Given("a battle in the Safari Zone where the opposing side shows:")]
    public void GivenABattleInTheSafariZone(DataTable opposing) => _battle.Start(BattlePokemonGame.Kind.Safari, Opposing(opposing));

    [Given("a battle where the player's side shows:")]
    [Given("the player's side shows:")]
    public void GivenThePlayersSide(DataTable side) => _battle.StartWithThePlayersSide(PlayersSide(side));

    [Given("a double battle where the second Pokémon of the side is the player's")]
    public void GivenADoubleBattleOfThePlayer() => _battle.ExpectADoubleBattle(partner: false);

    [Given("a double battle where the second Pokémon of the side is the partner's")]
    public void GivenADoubleBattleWithAPartner() => _battle.ExpectADoubleBattle(partner: true);

    [Given("a double battle where the player's own Pokémon is {string} and the partner's is {string}")]
    public void GivenADoubleBattleWithTheOwnAndThePartners(string own, string _) => _battle.ExpectADoubleBattle(partner: true, own);

    [Given("{string} is shown to the left of {string}")]
    public void GivenIsShownToTheLeft(string left, string _) => _battle.ExpectOnTheLeft(left);

    [Given("{string} has {int} of {int} HP, which the game doesn't show")]
    public void GivenTheHiddenHp(string name, int hp, int maximum) => _battle.SetHp(name, hp, maximum);

    [Given("the player has caught the species of {string}")]
    public void GivenThePlayerHasCaughtTheSpecies(string name) => _battle.SetCaught(name, caught: true);

    [Given("the player hasn't caught the species of {string}")]
    public void GivenThePlayerHasntCaughtTheSpecies(string name) => _battle.SetCaught(name, caught: false);

    [Given("the game has worked out a hit that will leave the HP bar of {string} at {int} pixels, and still shows {int}")]
    [Given("the game has worked out a hit that will leave {string} with {int} HP, and still shows {int}")]
    public void GivenTheGameHasWorkedOutAHit(string name, int hpLeft, int _) => _battle.WorkOutAHit(name, hpLeft);

    [Given("the game shows the HP bar of {string} at {int} pixels")]
    [Given("the game shows {string} with {int} HP")]
    public void GivenTheGameShowsTheHp(string name, int hp) => _battle.ShowAfterAHit(name, hp);

    [Given("{string} has fainted and left the battle")]
    public void GivenThePokemonHasFaintedAndLeft(string name) => _battle.FaintAndLeave(name);

    [Given("the player has opened the Bag from the battle")]
    [Given("the player has opened the screen to change Pokémon from the battle")]
    public void GivenThePlayerHasOpenedAScreen() => _battle.OpenAScreen();

    [Given("a battle has started and the opposing Pokémon hasn't come out yet")]
    public void GivenTheOpposingPokemonHasntComeOut() => _battle.StartBeforeTheOpposingPokemonComesOut();

    [Given("a battle has started and the player's Pokémon hasn't come out yet")]
    public void GivenThePlayersPokemonHasntComeOut() => _battle.StartBeforeThePlayersPokemonComesOut();

    [Given("the only opposing Pokémon in battle has fainted and left")]
    public void GivenTheOnlyOpposingPokemonHasLeft()
    {
        _battle.Start(BattlePokemonGame.Kind.Wild, new[] { new BattlePokemonGame.Shown("Pico", 3, "female", 0, "none") });
        _battle.FaintAndLeave("Pico");
    }

    [Given("the player's only Pokémon in battle has fainted and left")]
    public void GivenThePlayersOnlyPokemonHasLeft()
    {
        _battle.StartWithThePlayersSide(new[] { BattlePokemonGame.DefaultPlayer });
        _battle.FaintAndLeave(BattlePokemonGame.DefaultPlayer.Name);
    }

    // Its box is the Safari Zone's, with the data of a Pokémon filled in: only its type tells there is none.
    [Given("a battle in the Safari Zone, where the player has no Pokémon out")]
    public void GivenASafariBattle() =>
        _battle.Start(BattlePokemonGame.Kind.Safari, new[] { new BattlePokemonGame.Shown("Pico", 20, "female", BattlePokemonGame.BarPixels, "none") });

    [Given("a single battle where the experience bar of {string} is filled {int} of 96 steps")]
    [Given("a single battle where the experience bar of {string}, a nickname, is filled {int} of 96 steps")]
    public void GivenASingleBattleWithAnExperienceBar(string name, int filled)
    {
        _battle.StartWithThePlayersSide(new[] { BattlePokemonGame.DefaultPlayer with { Name = name } });
        _battle.SetExperience(name, filled);
    }

    [Given("the game has worked out an experience that will leave the bar of {string} filled {int} steps, and still shows {int}")]
    public void GivenTheGameHasWorkedOutAGain(string name, int stepsAfter, int _) => _battle.WorkOutAGain(name, stepsAfter);

    [Given("the game shows the bar of {string} filled {int} of 96 steps")]
    public void GivenTheGameShowsTheExperience(string name, int filled) => _battle.SetExperience(name, filled);

    [Given("{string} has leveled up and the game still shows its bar full")]
    public void GivenALevelUpIsShown(string name) => _battle.ShowALevelUp(name);

    [Given("a single battle where {string} is at level 100 and the game shows its experience bar empty")]
    public void GivenASingleBattleAtTheMaximumLevel(string name)
    {
        _battle.StartWithThePlayersSide(new[] { BattlePokemonGame.DefaultPlayer with { Name = name } });
        _battle.ReachTheMaximumLevel(name);
    }

    [Given("a double battle where the player's Pokémon is {string}")]
    public void GivenADoubleBattleWithThePlayersPokemon(string name)
    {
        _battle.ExpectADoubleBattle(partner: false);
        _battle.StartWithThePlayersSide(new[] { BattlePokemonGame.DefaultPlayer with { Name = name }, BattlePokemonGame.DefaultPlayer with { Name = "Bolita" } });
    }

    [Given("a battle where no Pokémon of the player's has come out yet")]
    public void GivenNoPokemonOfThePlayersHasComeOut() => _battle.StartBeforeThePlayersPokemonComesOut();

    [Given("the player presses Shift+E")]
    [When("the player presses Shift+E")]
    public void WhenThePlayerPressesShiftE() => Press(Shortcut.PlayerExperience, held: false);

    [When("the player holds Shift+E")]
    public void WhenThePlayerHoldsShiftE() => Hold(Shortcut.PlayerExperience);

    [Given("the player is in the overworld, with no battle")]
    public void GivenThePlayerIsInTheOverworld()
    {
        var map = GameDoors.Maps["TWINLEAF_TOWN"];
        _places.Show(map.Number, map.Doors, 110, 880);
    }

    [Given("the player presses H")]
    [When("the player presses H")]
    public void WhenThePlayerPressesH() => Press(Shortcut.OpposingPokemon, held: false);

    [When("the player holds H")]
    public void WhenThePlayerHoldsH() => Hold(Shortcut.OpposingPokemon);

    [Given("the player presses Shift+H")]
    [When("the player presses Shift+H")]
    public void WhenThePlayerPressesShiftH() => Press(Shortcut.PlayerPokemon, held: false);

    [When("the player holds Shift+H")]
    public void WhenThePlayerHoldsShiftH() => Hold(Shortcut.PlayerPokemon);

    private static BattlePokemonGame.Shown[] Opposing(DataTable opposing) =>
        opposing.Rows.Select(row => new BattlePokemonGame.Shown(
            row["name"],
            int.Parse(row["level"]),
            row["gender"],
            int.Parse(row["filled pixels of the HP bar"]),
            row["condition"])).ToArray();

    private static BattlePokemonGame.Shown[] PlayersSide(DataTable side) =>
        side.Rows.Select(row => new BattlePokemonGame.Shown(
            row["name"],
            int.Parse(row["level"]),
            row["gender"],
            int.Parse(row["HP"]),
            row["condition"],
            int.Parse(row["maximum HP"]))).ToArray();

    private void Hold(Shortcut shortcut)
    {
        Press(shortcut, held: false);
        Press(shortcut, held: true);
        Press(shortcut, held: true);
    }

    private void Press(Shortcut shortcut, bool held)
    {
        _tool.Press(shortcut, held);
    }
}
