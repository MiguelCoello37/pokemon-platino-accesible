using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class LearnMoveSteps
{
    private const int LeaveEntry = LearnMoveGame.NewEntry;

    private readonly LearnMoveGame _page;

    public LearnMoveSteps(LearnMoveGame page) => _page = page;

    [Given("outside a battle the Pokémon knows these moves and wants to learn the last one:")]
    public void GivenThePokemonKnows(Table table)
    {
        foreach (var row in table.Rows)
        {
            var slot = row["place"] == "new" ? LearnMoveGame.NewEntry : int.Parse(row["place"]) - 1;
            _page.SetMove(slot, new FakeSheetMove(row["name"], row["type"], row["class"], Number(row["power"]), Number(row["accuracy"]),
                Number(row["PP left"]), Number(row["PP maximum"]), row["description"]));
        }
    }

    [Given("the pages of battle moves and contest moves are titled {string} and {string}")]
    public void GivenThePagesAreTitled(string battle, string contest) => _page.SetTitles(battle, contest);

    [Given(@"^the page to choose a move to forget appears (after an evolution|in the overworld) with ""([^""]*)"" selected$")]
    [When(@"^the page to choose a move to forget appears (after an evolution|in the overworld) with ""([^""]*)"" selected$")]
    public void WhenThePageAppears(string where, string move) =>
        _page.Appear(where == "after an evolution", wantsToLearn: true, _page.SlotOf(move));

    [Given("the page to choose a move to forget appears in the overworld with no move to learn and {string} selected")]
    public void GivenThePageAppearsWithNoMoveToLearn(string move) =>
        _page.Appear(evolved: false, wantsToLearn: false, _page.SlotOf(move));

    [When("the player presses down and {string} is selected to be forgotten")]
    public void WhenThePlayerMoves(string move) => _page.MoveSelection(Pad.Down, _page.SlotOf(move));

    [When("the player presses down and the entry to leave is selected")]
    public void WhenThePlayerMovesToLeave() => _page.MoveSelection(Pad.Down, LeaveEntry);

    [When("the player presses A and the page warns {string}")]
    public void WhenThePageWarns(string warning) => _page.Warn(warning);

    [When("the player presses A and the warning goes away")]
    public void WhenTheWarningGoesAway() => _page.DismissWarning();

    [Given("the player presses right and the contest moves page appears")]
    [When("the player presses right and the contest moves page appears")]
    public void WhenTheContestPageAppears() => _page.ChangePage(Pad.Right, LearnMoveGame.ContestMovesPage);

    [When("the player presses left and the battle moves page appears")]
    public void WhenTheBattlePageAppears() => _page.ChangePage(Pad.Left, LearnMoveGame.BattleMovesPage);

    [When("the page to choose a move to forget closes")]
    public void WhenThePageCloses() => _page.Close();

    private static int Number(string cell) => cell.Length == 0 ? 0 : int.Parse(cell);
}
