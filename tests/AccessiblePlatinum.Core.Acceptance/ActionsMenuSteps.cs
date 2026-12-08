using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ActionsMenuSteps
{
    private readonly ActionsMenuGame _actionsMenu;
    private readonly FakeSpeech _speech;

    public ActionsMenuSteps(ActionsMenuGame actionsMenu, FakeSpeech speech)
    {
        _actionsMenu = actionsMenu;
        _speech = speech;
    }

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
    public void WhenAButtonMakesTheGameShowTheOption(string place) => _actionsMenu.Press(ListGame.ButtonDown, place);

    [When("the player presses {word} and {string} is selected in the actions menu")]
    public void WhenThePlayerMovesTheSelection(string key, string place) => _actionsMenu.Press(ListSteps.Button(key), place);

    [When("the player presses {word} and the selection doesn't move in the actions menu")]
    public void WhenThePlayerPressesAtAnEdge(string key) => _actionsMenu.Press(ListSteps.Button(key), _actionsMenu.Selected!);

    [Given("the player chooses the option and the actions menu closes")]
    [When("the player chooses the option and the actions menu closes")]
    public void WhenThePlayerChooses() => _actionsMenu.Choose();

    [Given("nothing is being spoken")]
    public void GivenNothingIsBeingSpoken() => EndSpeech();

    [Given("{string} is no longer being spoken")]
    [When("{string} is no longer being spoken")]
    public void WhenItIsNoLongerBeingSpoken(string text)
    {
        Assert.That(_speech.Said.Select(said => said.Text), Does.Contain(text));
        EndSpeech();
    }

    [Given("{string} is waiting to be heard")]
    public void GivenItIsWaitingToBeHeard(string text)
    {
        Assert.That(_speech.IsSpeaking, Is.True, "nothing to wait for");
        Assert.That(_speech.Said.Select(said => said.Text), Does.Not.Contain(text));
    }

    [Then("the player hears {string} once {string} ends")]
    public void ThenThePlayerHearsOnceItEnds(string later, string earlier)
    {
        Assert.That(_speech.Said.Last().Text, Is.EqualTo(earlier), "the last thing said before it ends");
        EndSpeech();
        Assert.That(_speech.Said.Last(), Is.EqualTo((later, false)), "the last thing said, and whether it interrupted");
    }

    private void EndSpeech()
    {
        _speech.IsSpeaking = false;
        _actionsMenu.Frame();
    }
}
