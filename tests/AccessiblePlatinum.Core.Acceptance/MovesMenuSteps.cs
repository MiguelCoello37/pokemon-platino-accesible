using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class MovesMenuSteps
{
    private readonly MovesMenuGame _movesMenu;

    public MovesMenuSteps(MovesMenuGame movesMenu) => _movesMenu = movesMenu;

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

    [When("the moves menu appears with {string} selected and {int} PP left")]
    public void WhenTheMovesMenuAppearsWithPpLeft(string option, int ppLeft)
    {
        _movesMenu.SetPpLeft(MovesMenuGame.Option(option), ppLeft);
        ((IMenuGame)_movesMenu).Appear(option, keepPage: false);
    }
}
