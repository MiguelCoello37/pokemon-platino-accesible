using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class MainMenuSteps
{
    private readonly MainMenuGame _mainMenu;

    public MainMenuSteps(MainMenuGame mainMenu) => _mainMenu = mainMenu;

    [Given("the saved game has the player {string}, {int} hours and {int} minutes played, {int} badges and {int} Pokémon seen")]
    public void GivenTheSavedGame(string player, int hours, int minutes, int badges, int seen) =>
        _mainMenu.Save(player, hours, minutes, badges, seen);

    [Given("the main menu has the options {string}, {string}, {string} and {string}")]
    public void GivenTheOptions(string first, string second, string third, string fourth) =>
        _mainMenu.SetOptions(first, second, third, fourth);

    [Given("the main menu's warning is {string}")]
    public void GivenTheWarning(string warning) => _mainMenu.SetWarning(warning);

    [Given("the player of the saved game doesn't have the Pokédex")]
    public void GivenNoPokedex() => _mainMenu.HasPokedex = false;

    // The game keeps the options in its own order, so where it goes is only checked, not chosen.
    [Given("the main menu also has the option {string} after {string}")]
    public void GivenAnotherOption(string option, string before) => _mainMenu.Show(option);

    [Given("the player chooses {string} and the warning appears")]
    [When("the player chooses {string} and the warning appears")]
    public void WhenThePlayerChoosesAndTheWarningAppears(string option)
    {
        Assert.That(_mainMenu.Selected, Is.EqualTo(option), "the option selected when choosing");
        _mainMenu.ChooseAndShowWarning();
    }

    [When("the player presses B and the main menu is back")]
    public void WhenThePlayerGoesBack() => _mainMenu.GoBackFromWarning();

    [When("the player presses {word} and the selection of the main menu doesn't move")]
    public void WhenThePlayerPressesPastTheEnd(string key) =>
        _mainMenu.Press(Pad.Button(key), _mainMenu.Selected ?? throw new InvalidOperationException("Nothing is selected"));
}
