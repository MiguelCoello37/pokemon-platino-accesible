using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class MovesMenuSteps
{
    private readonly MovesMenuGame _movesMenu;
    private readonly FakeSpeech _speech;

    public MovesMenuSteps(MovesMenuGame movesMenu, FakeSpeech speech)
    {
        _movesMenu = movesMenu;
        _speech = speech;
    }

    [Given("the player's Pokémon has these moves:")]
    public void GivenThePokemonHasTheseMoves(DataTable moves)
    {
        foreach (var row in moves.Rows)
        {
            var name = row["name"];
            _movesMenu.SetSlot(
                MovesMenuGame.Option(row["slot"]),
                name.Length == 0 ? null : name,
                name.Length == 0 ? null : row["type"],
                name.Length == 0 ? 0 : int.Parse(row["PP left"]),
                name.Length == 0 ? 0 : int.Parse(row["PP maximum"]));
        }
    }

    [Given("the button to go back says {string}")]
    public void GivenTheButtonToGoBackSays(string text) => _movesMenu.SetGoBack(text);

    [Given("the moves menu appears with {string} selected")]
    [When("the moves menu appears with {string} selected")]
    public void WhenTheMovesMenuAppears(string option) => _movesMenu.Appear(MovesMenuGame.Option(option), keepPage: false);

    [When("the moves menu appears with {string} selected and {int} PP left")]
    public void WhenTheMovesMenuAppearsWithPpLeft(string option, int ppLeft)
    {
        _movesMenu.SetPpLeft(MovesMenuGame.Option(option), ppLeft);
        _movesMenu.Appear(MovesMenuGame.Option(option), keepPage: false);
    }

    [Given("the moves menu appears with {string} selected and the page still on screen")]
    public void GivenTheMovesMenuAppearsOverThePage(string option) => _movesMenu.Appear(MovesMenuGame.Option(option), keepPage: true);

    [Given("the moves menu appears with nothing selected")]
    public void GivenTheMovesMenuAppearsWithNothingSelected() => _movesMenu.Appear(option: null, keepPage: false);

    [When("the player presses a button and the game shows {string} selected")]
    public void WhenAButtonMakesTheGameShowTheOption(string option) =>
        _movesMenu.Press(ListGame.ButtonDown, MovesMenuGame.Option(option));

    [When("the player presses {word} and {string} is selected in the moves menu")]
    public void WhenThePlayerMovesTheSelection(string key, string option) =>
        _movesMenu.Press(ListSteps.Button(key), MovesMenuGame.Option(option));

    [When("the player presses {word} and the selection doesn't move in the moves menu")]
    public void WhenThePlayerPressesAtAnEdge(string key) =>
        _movesMenu.Press(ListSteps.Button(key), _movesMenu.Selected!.Value);

    [Given("the player chooses the move and the moves menu closes")]
    public void GivenThePlayerChoosesTheMove() => _movesMenu.Close(ListGame.ButtonA);

    [When("the player presses {word} and the moves menu closes")]
    public void WhenThePlayerLeavesTheMovesMenu(string button) => _movesMenu.Close(ListSteps.Button(button));

    [Given("the player hasn't heard {string}")]
    [Then("the player hasn't heard {string}")]
    public void ThenThePlayerHasntHeard(string text) =>
        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain(text));
}
