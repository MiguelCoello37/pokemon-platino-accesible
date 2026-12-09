using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class BattleTextSteps
{
    private readonly BattleSubscreenGame _subscreen;
    private readonly ActionsMenuGame _actionsMenu;
    private readonly MovesMenuGame _movesMenu;
    private readonly TextBoxGame _textBox;

    public BattleTextSteps(BattleSubscreenGame subscreen, ActionsMenuGame actionsMenu, MovesMenuGame movesMenu, TextBoxGame textBox)
    {
        _subscreen = subscreen;
        _actionsMenu = actionsMenu;
        _movesMenu = movesMenu;
        _textBox = textBox;
    }

    [Given("the game asks {string} and the actions menu appears with {string} selected")]
    [When("the game asks {string} and the actions menu appears with {string} selected")]
    public void WhenTheGameAsks(string question, string place)
    {
        _subscreen.EndPrinter();
        _subscreen.WriteQuestion(TextBoxGame.Page(question));
        _actionsMenu.Appear(place, keepPage: false);
    }

    [Given("the player chooses the option and the moves menu appears with {string} selected")]
    public void GivenThePlayerChoosesAndTheMovesMenuAppears(string option)
    {
        _actionsMenu.Choose();
        _movesMenu.Appear(MovesMenuGame.Option(option), keepPage: false);
    }

    [When("the player goes back to the actions menu")]
    public void WhenThePlayerGoesBack()
    {
        _movesMenu.Close(ListGame.ButtonB);
        _actionsMenu.GoBack();
    }

    // The turn goes up when the game starts working out what the Pokémon do.
    [Given("the player chooses a move and the game starts the page {string}")]
    public void GivenThePlayerChoosesAMove(string page)
    {
        _actionsMenu.Choose();
        _subscreen.NextTurn();
        _textBox.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [When("the player moves down and the game selects {string} in the actions menu")]
    public void WhenThePlayerMovesDown(string place) => _actionsMenu.Press(ListGame.ButtonDown, place);

    [When("the player chooses the option and the game starts the page {string}")]
    public void WhenThePlayerChoosesAndTheGameStarts(string page)
    {
        _actionsMenu.Choose();
        _textBox.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [Given("the battle has started")]
    public void GivenTheBattleHasStarted() => _subscreen.StartAnimating();

    [When("the player presses A during an animation")]
    public void WhenThePlayerPressesDuringAnAnimation()
    {
        _subscreen.EndPrinter();
        _textBox.PressA();
    }
}
