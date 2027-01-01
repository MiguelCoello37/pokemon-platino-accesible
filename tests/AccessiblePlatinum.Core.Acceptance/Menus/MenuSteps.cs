using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>How any registered menu appears, moves its selection and closes; a new menu needs none of this again.</summary>
[Binding]
public sealed class MenuSteps
{
    private readonly Menus _menus;

    public MenuSteps(Menus menus) => _menus = menus;

    [StepArgumentTransformation(Menus.Pattern, Name = "menu")]
    public IMenuGame MenuNamed(string name) => _menus.Named(name);

    [Given("the {menu} appears with {string} selected")]
    [When("the {menu} appears with {string} selected")]
    public void WhenAMenuAppears(IMenuGame menu, string selected) => menu.Appear(selected, keepPage: false);

    [Given("the {menu} appears with {string} selected and the page still on screen")]
    public void GivenAMenuAppearsOverThePage(IMenuGame menu, string selected) => menu.Appear(selected, keepPage: true);

    [Given("the {menu} appears with nothing selected")]
    public void GivenAMenuAppearsWithNothingSelected(IMenuGame menu) => menu.Appear(selected: null, keepPage: false);

    [Given("the player presses {word} and {string} is selected")]
    [When("the player presses {word} and {string} is selected")]
    public void WhenThePlayerMovesTheSelection(string key, string selected) => MoveSelection(_menus.OnScreen, key, selected);

    [When("the player presses {word} and {string} is selected in the {menu}")]
    public void WhenThePlayerMovesTheSelectionIn(string key, string selected, IMenuGame menu) => MoveSelection(menu, key, selected);

    [When("the player presses a button and the game shows {string} selected")]
    public void WhenAButtonMakesTheGameShowTheOption(string selected) => MoveSelection(_menus.OnScreen, "down", selected);

    [When("the player presses a button and the game shows {string} selected in the {menu}")]
    public void WhenAButtonMakesTheGameShowTheOptionIn(string selected, IMenuGame menu) => MoveSelection(menu, "down", selected);

    [When("the player moves down and the game selects {string} in the {menu}")]
    public void WhenThePlayerMovesDown(string selected, IMenuGame menu) => MoveSelection(menu, "down", selected);

    [When("the player presses {word} and the selection doesn't move")]
    public void WhenThePlayerPressesPastTheEnd(string key) => StayPut(_menus.OnScreen, key);

    [When("the player presses {word} and the selection doesn't move in the {menu}")]
    public void WhenThePlayerPressesPastTheEndIn(string key, IMenuGame menu) => StayPut(menu, key);

    [Given("the player presses {word} and the {menu} closes")]
    [When("the player presses {word} and the {menu} closes")]
    public void WhenThePlayerLeaves(string key, IMenuGame menu) => menu.Close(Pad.Button(key));

    [Given("the player chooses the option and the {menu} closes")]
    [When("the player chooses the option and the {menu} closes")]
    [Given("the player chooses the move and the {menu} closes")]
    [When("the player chooses the move and the {menu} closes")]
    public void WhenThePlayerChooses(IMenuGame menu) => menu.Close(Pad.A);

    private static void MoveSelection(IMenuGame menu, string key, string selected) => menu.Press(Pad.Button(key), selected);

    private static void StayPut(IMenuGame menu, string key) =>
        menu.Press(Pad.Button(key), menu.Selected ?? throw new System.ArgumentException("A menu with nothing selected has no selection to keep"));
}
