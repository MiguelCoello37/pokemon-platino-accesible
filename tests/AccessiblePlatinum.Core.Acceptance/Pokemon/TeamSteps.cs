using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class TeamSteps
{
    // What the game asks over each menu, when the scenario doesn't say.
    private const string Question = "¿Qué hacer?";
    private const string ItemQuestion = "¿Qué hacer con el objeto?";

    private readonly TeamGame _team;

    public TeamSteps(TeamGame party)
    {
        _team = party;
    }

    [Given("the player's team is:")]
    public void GivenTheTeam(DataTable team)
    {
        foreach (var row in team.Rows)
        {
            _team.Add(row["name"], int.Parse(row["level"]), row["gender"], int.Parse(row["hp"]), int.Parse(row["max hp"]));
        }
    }

    [Given("the {word} Pokémon is poisoned and holds an item")]
    public void GivenIsPoisonedWithAnItem(string ordinal)
    {
        _team.Poison(Slot(ordinal));
        _team[Slot(ordinal)].HeldItem = 149;
    }

    [Given("the {word} Pokémon is poisoned")]
    public void GivenIsPoisoned(string ordinal) => _team.Poison(Slot(ordinal));

    [Given("the {word} Pokémon has fainted")]
    public void GivenHasFainted(string ordinal) => _team.Faint(Slot(ordinal));

    [Given("the {word} Pokémon is an egg")]
    public void GivenIsAnEgg(string ordinal) => _team[Slot(ordinal)].IsEgg = true;

    [Given("the team screen appears with the {word} Pokémon selected")]
    [When("the team screen appears with the {word} Pokémon selected")]
    public void WhenTheScreenAppears(string ordinal) => _team.Appear(Slot(ordinal));

    [When("the player presses {word} and the team screen selects the {word} Pokémon")]
    public void WhenThePlayerMoves(string key, string ordinal) => _team.Press(Pad.Button(key), Slot(ordinal));

    [When("the player presses {word} and the team screen selects the button {string}")]
    public void WhenThePlayerMovesToTheButton(string key, string word)
    {
        _team.SetLeaveWord(word);
        _team.Press(Pad.Button(key), TeamGame.LeaveCursor);
    }

    [When("the team screen closes")]
    public void WhenTheScreenCloses() => _team.Close(Pad.B);

    [Given("the {word} Pokémon knows the field move {string}")]
    public void GivenKnowsTheFieldMove(string ordinal, string move) => _team.LearnFieldMove(Slot(ordinal), move);

    [Given("the menu of the {word} Pokémon appears with {string} selected")]
    public void GivenTheMenu(string ordinal, string selected)
    {
        _team.Appear(Slot(ordinal));
        _team.OpenMenu(Question, selected);
    }

    [Given("the menu of the item of the {word} Pokémon appears with {string} selected")]
    public void GivenTheItemMenu(string ordinal, string selected)
    {
        GivenTheMenu(ordinal, "Objeto");
        _team.OpenItemMenu(ItemQuestion, selected);
    }

    [When("the menu of the Pokémon appears under {string} with {string} selected")]
    public void WhenTheMenuAppears(string question, string selected) => _team.OpenMenu(question, selected);

    [When("the menu of the item appears under {string} with {string} selected")]
    public void WhenTheItemMenuAppears(string question, string selected) => _team.OpenItemMenu(question, selected);

    [When("the player presses {word} and the menu of the Pokémon selects {string}")]
    public void WhenTheMenuSelects(string key, string option) => _team.PressInMenu(Pad.Button(key), option);

    [When("the player presses {word} and the menu of the item stays on {string}")]
    public void WhenTheItemMenuStays(string key, string option) => _team.PressInMenu(Pad.Button(key), option);

    [When("the menu of the Pokémon closes")]
    public void WhenTheMenuCloses() => _team.CloseMenu();

    [When("the player chooses to change the order and the game asks {string}")]
    public void WhenThePlayerChoosesToMove(string question) => _team.ChooseToMove(question);

    [When("the player confirms and the two Pokémon change places")]
    public void WhenThePlayerConfirms() => _team.ConfirmMove(other: 0);

    [When("the player takes the item and the team screen says {string}")]
    public void WhenThePlayerTakesTheItem(string message) => _team.Say(message);

    [When("the player closes the message of the team screen")]
    public void WhenThePlayerClosesTheMessage() => _team.CloseMessage();

    internal static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        "third" => 2,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
