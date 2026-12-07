using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class StartMenuSteps
{
    // The options a scenario names, numbered as the game numbers the Pokédex, the Bag, the
    // options and the exit: none of them the trainer card.
    private static readonly byte[] OptionsOtherThanTheCard = { 0, 2, 5, 6 };

    private readonly StartMenuGame _startMenu;
    private string _playerName = "Dawn";

    public StartMenuSteps(StartMenuGame startMenu)
    {
        _startMenu = startMenu;
    }

    [Given("the start menu appears with the options {string}, {string}, {string} and {string}, with {string} selected")]
    [When("the start menu appears with the options {string}, {string}, {string} and {string}, with {string} selected")]
    public void WhenTheStartMenuAppears(string first, string second, string third, string fourth, string selected) =>
        Appear(new[] { first, second, third, fourth }, selected, keepPage: false);

    [Given("the start menu appears with {string} selected and the page still on screen")]
    public void GivenTheStartMenuAppearsOverThePage(string selected) =>
        Appear(new[] { "Mapa", "Mochila", "Ajustes", "Volver" }, selected, keepPage: true);

    [Given("the player's name is {string}")]
    public void GivenThePlayersName(string name) => _playerName = name;

    [When("the start menu appears with the trainer card selected")]
    public void WhenTheStartMenuAppearsWithTheCardSelected()
    {
        var options = new (string, byte)[] { ("Mapa", 0), (_playerName, StartMenuGame.TrainerCard), ("Ajustes", 5), ("Volver", 6) };
        _startMenu.Appear(options, 1, keepPage: false);
    }

    [Given("the player chooses {string} and the game goes to another screen")]
    [When("the player chooses {string} and the game goes to another screen")]
    public void WhenThePlayerChoosesAndTheGameGoesToAnotherScreen(string option)
    {
        Assert.That(_startMenu.Selected, Is.EqualTo(option), "the option selected when choosing");
        _startMenu.ChooseAndGoToAnotherScreen();
    }

    [When("the player leaves that screen and the start menu appears again with {string} selected")]
    public void WhenThePlayerComesBack(string selected) => _startMenu.ComeBack(_startMenu.IndexOf(selected));

    [Given("the player presses {word} and the start menu closes")]
    [When("the player presses {word} and the start menu closes")]
    public void WhenThePlayerClosesTheStartMenu(string key) => _startMenu.Close(key switch
    {
        "X" => StartMenuGame.ButtonX,
        "B" => ListGame.ButtonB,
        "A" => ListGame.ButtonA,
        _ => throw new ArgumentException($"The test has no button \"{key}\" that closes the start menu"),
    });

    private void Appear(string[] texts, string selected, bool keepPage)
    {
        var options = new (string, byte)[texts.Length];
        for (var i = 0; i < texts.Length; i++)
        {
            options[i] = (texts[i], OptionsOtherThanTheCard[i]);
        }

        var index = Array.IndexOf(texts, selected);
        Assert.That(index, Is.GreaterThanOrEqualTo(0), $"\"{selected}\" isn't one of the start menu's options");
        _startMenu.Appear(options, index, keepPage);
    }
}
