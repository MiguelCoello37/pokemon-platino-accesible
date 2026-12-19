using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class BattleSwitchSteps
{
    private readonly BattleSwitchGame _screen;

    public BattleSwitchSteps(BattleSwitchGame screen) => _screen = screen;

    [Given("the switch menu has no question and its buttons say {string}, {string}, {string} and {string}")]
    public void GivenTheButtonsSay(string change, string data, string moves, string goBack) => _screen.SetButtons(change, data, moves, goBack);

    [Given("the {word} Pokémon is fighting")]
    public void GivenIsFighting(string ordinal) => _screen.SetFighting(Slot(ordinal));

    [When("the game prints {string} at once, with no text printer, and the switch screen appears with the {word} Pokémon selected")]
    public void WhenTheGamePrintsAndTheScreenAppears(string question, string ordinal) => _screen.Appear(Slot(ordinal), question);

    [Given("the switch screen appears with the {word} Pokémon selected")]
    [When("the switch screen appears with the {word} Pokémon selected")]
    public void WhenTheScreenAppears(string ordinal) => _screen.Appear(Slot(ordinal));

    [Given("the switch screen appears with the {word} selected")]
    public void GivenTheScreenAppearsWith(string ordinal) => _screen.Appear(Slot(ordinal));

    [When(@"^the player presses (\w+) and the (first|second|third|go back button) is selected in the switch screen$")]
    public void WhenThePlayerMoves(string key, string target) =>
        _screen.Press(Pad.Button(key), target == "go back button" ? BattleSwitchGame.ListGoBack : Slot(target));

    [When("the player presses {word} and the selection doesn't move in the switch screen")]
    public void WhenThePlayerStays(string key) =>
        _screen.Press(Pad.Button(key), _screen.Cursor ?? throw new ArgumentException("A hidden cursor has no position to keep"));

    [When("the player chooses it and the switch menu appears with {string} selected")]
    public void WhenThePlayerChooses(string button) => OpenMenu(_screen.Cursor ?? 0, button);

    [Given("the switch menu of the {word} Pokémon appears with {string} selected")]
    public void GivenTheMenuAppears(string ordinal, string button)
    {
        _screen.Appear(Slot(ordinal));
        OpenMenu(Slot(ordinal), button);
    }

    [When("the player presses {word} and the game's button for its data is selected in the switch menu")]
    public void WhenThePlayerMovesToTheData(string key) => PressInMenu(key, "Datos");

    [When("the player presses {word} and the game's button for its moves is selected in the switch menu")]
    public void WhenThePlayerMovesToTheMoves(string key) => PressInMenu(key, "Movimientos");

    [When("the player presses {word} and {string} is selected in the switch menu")]
    public void WhenThePlayerMovesInTheMenu(string key, string button) => PressInMenu(key, button);

    [When("the player presses {word} and the selection doesn't move in the switch menu")]
    public void WhenThePlayerStaysInTheMenu(string key) =>
        _screen.Press(Pad.Button(key), _screen.Cursor ?? throw new ArgumentException("A hidden cursor has no position to keep"));

    [When("the player chooses it and the game writes {string}")]
    public void WhenTheGameWrites(string message) => _screen.Say(message);

    [When("the switch menu is back with {string} selected")]
    public void WhenTheMenuIsBack(string button) => _screen.CloseMessage(_screen.ButtonPosition(button));

    [When("the player chooses it and the switch screen is back with the {word} Pokémon selected")]
    public void WhenTheScreenIsBack(string ordinal) => _screen.GoBackToTheList(Slot(ordinal));

    [When("the switch screen closes")]
    public void WhenTheScreenCloses() => _screen.Close();

    private void OpenMenu(int slot, string button)
    {
        _screen.OpenMenu(slot, _screen.ButtonPosition(button));
    }

    private void PressInMenu(string key, string button) => _screen.Press(Pad.Button(key), _screen.ButtonPosition(button));

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        "third" => 2,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
