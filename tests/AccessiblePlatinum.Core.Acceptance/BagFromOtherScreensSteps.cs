using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The Bag opened from the team, the PC, soft soil or to cook Poffins, and the team screen after giving an item.</summary>
[Binding]
public sealed class BagFromOtherScreensSteps
{
    private const string Purpose =
        "(give an item to a Pokémon of the team|give an item to a Pokémon of the PC|plant a berry|cook Poffins)";

    // The other answer of the Yes/No, after the one the scenarios say first.
    private static readonly string[] Answers = { "Vale", "Paso" };

    private readonly BagGame _bag;
    private readonly TeamGame _team;
    private readonly TextBoxGame _textBoxes;
    private readonly SaveData _save;
    private int _target;

    public BagFromOtherScreensSteps(BagGame bag, TeamGame team, TextBoxGame textBoxes, SaveData save)
    {
        _bag = bag;
        _team = team;
        _textBoxes = textBoxes;
        _save = save;
    }

    [Given(@"^the Bag opens to " + Purpose + @" on the pocket ""([^""]*)""$")]
    public void GivenTheBagOpens(string purpose, string pocket) =>
        _bag.OpenFor(For(purpose), BagGame.PocketNumber(pocket), selected: null);

    [When(@"^the Bag opens to " + Purpose + @" on the pocket ""([^""]*)"", with its first item selected$")]
    public void WhenTheBagOpensOnItsFirstItem(string purpose, string pocket) => GivenTheBagOpens(purpose, pocket);

    [Given(@"^the Bag opens to " + Purpose + @" on the pocket ""([^""]*)"", with ""([^""]*)"" selected$")]
    public void GivenTheBagOpensWithSelected(string purpose, string pocket, string option)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.OpenFor(For(purpose), number, _bag.IndexOf(number, option));
    }

    [Given(@"^the Bag opens to give an item to the (first|second) Pokémon on the pocket ""([^""]*)"", with ""([^""]*)"" selected$")]
    public void GivenTheBagOpensForOneOfTheTeam(string ordinal, string pocket, string option)
    {
        _target = ordinal == "first" ? 0 : 1;
        GivenTheBagOpensWithSelected("give an item to a Pokémon of the team", pocket, option);
    }

    [Given("the player has {int} Poffins")]
    public void GivenThePlayerHasPoffins(int count) => _save.SetPoffins(count);

    [Given("the {word} Pokémon already holds an item")]
    public void GivenAlreadyHoldsAnItem(string ordinal) => _team[ordinal == "first" ? 0 : 1].HeldItem = 149;

    [When(@"^the player presses (right|left) and the pocket doesn't change$")]
    public void WhenThePocketDoesntChange(string key) => _bag.PressAndStay(Pad.Button(key));

    [When("the player presses A and the Bag says {string}")]
    public void WhenTheBagRefuses(string message)
    {
        _bag.Refuse();
        _textBoxes.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        _textBoxes.FinishWriting();
    }

    [When("the player closes the message of the Bag")]
    public void WhenThePlayerClosesTheMessageOfTheBag()
    {
        _bag.CloseRefusal();
        _textBoxes.CloseTextBox();
    }

    [When("the player chooses {string} and the team screen says {string}")]
    public void WhenTheTeamScreenSays(string item, string message)
    {
        _bag.Close(Pad.A);
        _team.SayAfterGiving(_target, message);
    }

    [Given("the player chooses {string} and the team screen asks {string} with {string} selected")]
    [When("the player chooses {string} and the team screen asks {string} with {string} selected")]
    public void WhenTheTeamScreenAsks(string item, string question, string selected)
    {
        _bag.Close(Pad.A);
        _team.AskToSwap(_target, question, Answers, selected);
    }

    [Given("the player presses {word} and the team screen's answer {string} is selected")]
    [When("the player presses {word} and the team screen's answer {string} is selected")]
    public void WhenTheAnswerIsSelected(string key, string answer) => _team.PressInAnswer(Pad.Button(key), answer);

    [When("the player answers {string} and the team screen says {string}")]
    public void WhenThePlayerSwaps(string answer, string message) => _team.SwapAndSay(message);

    [When("the player answers {string} and the team screen goes back to choosing")]
    public void WhenThePlayerDoesntSwap(string answer) => _team.DontSwap();

    private static BagPurpose For(string purpose) => purpose switch
    {
        "give an item to a Pokémon of the team" => BagPurpose.GiveToTheTeam,
        "give an item to a Pokémon of the PC" => BagPurpose.GiveToThePc,
        "plant a berry" => BagPurpose.Plant,
        "cook Poffins" => BagPurpose.CookPoffins,
        _ => throw new ArgumentException($"The Bag doesn't open to {purpose}"),
    };
}
