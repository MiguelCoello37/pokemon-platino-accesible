using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ActionsMenuSteps
{
    private readonly ActionsMenuGame _actionsMenu;

    public ActionsMenuSteps(ActionsMenuGame actionsMenu) => _actionsMenu = actionsMenu;

    [Given("the actions menu has these options:")]
    public void GivenTheActionsMenuHasTheseOptions(DataTable options)
    {
        foreach (var row in options.Rows)
        {
            _actionsMenu.SetWord(row["place"], row["word"]);
        }
    }

    [Given("the actions menu shows {string} in {string}")]
    public void GivenTheActionsMenuShows(string word, string place) => _actionsMenu.ShowInstead(place, word);

    [Given("the actions menu appears with {string} selected")]
    [When("the actions menu appears with {string} selected")]
    public void WhenTheActionsMenuAppears(string place) => _actionsMenu.Appear(place, keepPage: false);

    [Given("the actions menu appears with {string} selected and the page still on screen")]
    public void GivenTheActionsMenuAppearsOverThePage(string place) => _actionsMenu.Appear(place, keepPage: true);

    [Given("the actions menu appears with nothing selected")]
    public void GivenTheActionsMenuAppearsWithNothingSelected() => _actionsMenu.AppearWithNothingSelected();

    [When("the player presses a button and the game shows {string} selected in the actions menu")]
    public void WhenAButtonMakesTheGameShowTheOption(string place) => _actionsMenu.Press(Pad.Down, place);

    [When("the player presses {word} and {string} is selected in the actions menu")]
    public void WhenThePlayerMovesTheSelection(string key, string place) => _actionsMenu.Press(Pad.Button(key), place);

    [When("the player presses {word} and the selection doesn't move in the actions menu")]
    public void WhenThePlayerPressesAtAnEdge(string key) => _actionsMenu.Press(Pad.Button(key), _actionsMenu.Selected!);

    [Given("the player chooses the option and the actions menu closes")]
    [When("the player chooses the option and the actions menu closes")]
    public void WhenThePlayerChooses() => _actionsMenu.Choose();
}
