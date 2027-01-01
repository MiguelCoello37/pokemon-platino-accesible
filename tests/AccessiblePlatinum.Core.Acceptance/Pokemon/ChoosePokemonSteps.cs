using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The team screen opened by a person or from the Bag, to choose a Pokémon.</summary>
[Binding]
public sealed class ChoosePokemonSteps
{
    private const string Use = "(use an item|give an item|teach a move|use an evolution stone)";

    private const string AbleWord = "Vale";
    private const string UnableWord = "No vale";
    private const string LearnedWord = "Ya lo sabe";
    private const string WorksWord = "Sirve";
    private const string DoesntWorkWord = "No sirve";

    private static readonly string[] DayCareOptions = { "Dejar", "Datos", "Salir" };
    private static readonly string[] Moves = { "Soplido", "Pisotón", "Rugido", "Placaje" };

    private readonly TeamGame _team;

    public ChoosePokemonSteps(TeamGame team) => _team = team;

    [Given("a person opens the team screen, which asks {string}, with the {word} Pokémon selected")]
    [When("a person opens the team screen, which asks {string}, with the {word} Pokémon selected")]
    public void WhenAPersonAsks(string question, string ordinal) => _team.OpenFor(TeamUse.Person, question, TeamSteps.Slot(ordinal));

    [Given("the Day Care opens the team screen, which asks {string}, with the {word} Pokémon selected")]
    public void GivenTheDayCareAsks(string question, string ordinal) => _team.OpenFor(TeamUse.DayCare, question, TeamSteps.Slot(ordinal));

    [Given(@"^the team screen opens to " + Use + @", asking ""([^""]*)"", with the (\w+) Pokémon selected$")]
    [When(@"^the team screen opens to " + Use + @", asking ""([^""]*)"", with the (\w+) Pokémon selected$")]
    public void WhenTheScreenOpensTo(string use, string question, string ordinal) =>
        _team.OpenFor(For(use), question, TeamSteps.Slot(ordinal));

    [Given(@"^the screen to (?:teach a move|use an evolution stone) shows ""([^""]*)"" for the first Pokémon and ""([^""]*)"" for the second$")]
    public void GivenTheWords(string first, string second)
    {
        _team.SetPanelWords(AbleWord, UnableWord, LearnedWord, WorksWord, DoesntWorkWord);
        Show(first, 0);
        Show(second, 1);
    }

    [When("the Day Care's menu appears under {string} with {string} selected, of 3 options")]
    public void WhenTheDayCaresMenuAppears(string question, string selected) => _team.OpenMenu(question, DayCareOptions, selected);

    [When("the player presses {word} and the Day Care's menu selects {string}")]
    [When("the player presses {word} and the list of moves selects {string}")]
    public void WhenTheMenuSelects(string key, string selected) => _team.PressInMenu(Pad.Button(key), selected);

    [Given("the list of moves appears under {string} with {string} selected, of 4 moves")]
    [When("the list of moves appears under {string} with {string} selected, of 4 moves")]
    public void WhenTheListOfMovesAppears(string question, string selected) => _team.OpenMoves(question, Moves, selected);

    [When("the list of moves closes")]
    public void WhenTheListOfMovesCloses() => _team.CloseMenu();

    [When("the player presses A and the team screen says {string}")]
    public void WhenTheTeamScreenSays(string message) => _team.SayAfterUsing(message);

    [Given("the team screen's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    [When("the team screen's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    public void WhenTheYesNoAppears(string first, string second, string selected) =>
        _team.OpenYesNo(new[] { first, second }, selected);

    [When("the player presses A, the team screen's Yes\\/No closes and the game starts the page {string}")]
    public void WhenThePlayerAnswers(string page) => _team.AnswerAndSay(page);

    [Given("the team screen comes back from choosing the move to forget and says {string}")]
    public void GivenTheScreenComesBack(string message) => _team.ComeBackToTeach(message);

    // An egg's species could learn the move: the word comes from being an egg.
    private void Show(string word, int slot)
    {
        var member = _team[slot];
        member.LearnsTheMachine = word is AbleWord or LearnedWord || member.IsEgg;
        member.KnowsTheMove = word == LearnedWord;
        member.EvolvesWithTheStone = word == WorksWord;
    }

    private static TeamUse For(string use) => use switch
    {
        "use an item" => TeamUse.UseItem,
        "give an item" => TeamUse.GiveItem,
        "teach a move" => TeamUse.Teach,
        "use an evolution stone" => TeamUse.Stone,
        _ => throw new ArgumentException($"The team screen doesn't open to {use}"),
    };
}
