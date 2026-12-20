using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class BattleBagSteps
{
    private readonly BattleBagGame _bag;

    public BattleBagSteps(BattleBagGame bag) => _bag = bag;

    [Given(@"^the battle pocket ""([^""]+)"" holds \d+ items?:$")]
    public void GivenThePocketHolds(string pocket, Table items)
    {
        foreach (var row in items.Rows)
        {
            _bag.AddItem(pocket, row["item"], int.Parse(row["quantity"]));
        }
    }

    [Given("the battle pocket {string} holds no items")]
    public void GivenThePocketIsEmpty(string pocket) => BattleBagGame.PocketNumber(pocket);

    [Given("the item {string} is described as {string}")]
    public void GivenTheItemIsDescribed(string item, string description) => _bag.Describe(item, description);

    [Given("no item has been used in this battle")]
    public void GivenNoItemHasBeenUsed() => _bag.SetLastUsed(null);

    [Given("the item used last in this battle is {string}")]
    public void GivenTheItemUsedLast(string item) => _bag.SetLastUsed(item);

    [Given(@"^the battle Bag appears with (the pocket ""[^""]+""|the button of the item used last) selected$")]
    [When(@"^the battle Bag appears with (the pocket ""[^""]+""|the button of the item used last) selected$")]
    public void WhenTheBagAppears(string button) => _bag.AppearFirst(FirstScreenPosition(button));

    [When(@"^the player presses (\w+) and (the pocket ""[^""]+""|the button of the item used last|the go back button) is selected in the battle Bag$")]
    public void WhenThePlayerMoves(string key, string button) => _bag.Press(Pad.Button(key), FirstScreenPosition(button));

    [When("the player presses {word} and the selection doesn't move in the battle Bag")]
    public void WhenThePlayerStays(string key) => _bag.Press(Pad.Button(key), _bag.Cursor);

    [When("the player chooses it and the pocket appears on page {int} with {string} selected")]
    public void WhenThePlayerChoosesAPocket(int page, string item)
    {
        var pocket = _bag.Cursor;
        _bag.OpenPocket(pocket, page - 1, _bag.PlaceOf(item));
    }

    [Given(@"^the pocket ""([^""]+)"" appears on page (\d+) with ""([^""]+)"" selected$")]
    [When(@"^the pocket ""([^""]+)"" appears on page (\d+) with ""([^""]+)"" selected$")]
    public void WhenThePocketAppears(string pocket, int page, string item) =>
        _bag.AppearPocket(BattleBagGame.PocketNumber(pocket), page - 1, _bag.PlaceOf(item));

    [Given(@"^the pocket ""([^""]+)"" appears on page (\d+) with the (previous|next) page button selected$")]
    [When(@"^the pocket ""([^""]+)"" appears on page (\d+) with the (previous|next) page button selected$")]
    public void WhenThePocketAppearsOnAPageButton(string pocket, int page, string button) =>
        _bag.AppearPocket(BattleBagGame.PocketNumber(pocket), page - 1, PageButton(button));

    [When(@"^the pocket ""([^""]+)"" appears on page (\d+) with its first place selected$")]
    public void WhenThePocketAppearsOnItsFirstPlace(string pocket, int page) =>
        _bag.AppearPocket(BattleBagGame.PocketNumber(pocket), page - 1, 0);

    [When(@"^the player presses (\w+) and (.+) is selected in the pocket$")]
    public void WhenThePlayerMovesInThePocket(string key, string target) => _bag.Press(Pad.Button(key), PocketPosition(target));

    [When("the player presses {word} and the selection doesn't move in the pocket")]
    public void WhenThePlayerStaysInThePocket(string key) => _bag.Press(Pad.Button(key), _bag.Cursor);

    [When(@"^the player chooses it and the page changes to page (\d+) with the (previous|next) page button selected$")]
    public void WhenThePageChanges(int page, string button)
    {
        Assert(_bag.Cursor == PageButton(button), $"The cursor isn't on the {button} page button");
        _bag.ChangePage(page - 1);
    }

    [When("the player chooses it and the page doesn't change")]
    public void WhenThePageDoesNotChange() => _bag.PressNothing();

    [Given("the player chooses it and the sheet of {string} appears with {string} selected")]
    [When("the player chooses it and the sheet of {string} appears with {string} selected")]
    public void WhenThePlayerChoosesASheet(string item, string button) => _bag.OpenSheet(item, SheetPosition(button));

    [Given("the sheet of {string} appears with {string} selected")]
    public void GivenTheSheetAppears(string item, string button) => _bag.AppearSheet(item, SheetPosition(button));

    [When(@"^the player presses (\w+) and the (go back button|""Usar"") is selected on the sheet$")]
    public void WhenThePlayerMovesOnTheSheet(string key, string button) =>
        _bag.Press(Pad.Button(key), button == "go back button" ? BattleBagGame.SheetGoBack : BattleBagGame.UseButton);

    [When("the player presses {word} and the selection doesn't move on the sheet")]
    public void WhenThePlayerStaysOnTheSheet(string key) => _bag.Press(Pad.Button(key), _bag.Cursor);

    [When("the sheet is back with {string} selected")]
    public void WhenTheSheetIsBack(string button) => _bag.CloseMessage(SheetPosition(button));

    [When(@"^the player goes back and the pocket (?:""[^""]+"" appears|is back) on page (\d+) with ""([^""]+)"" selected$")]
    public void WhenThePocketIsBack(int page, string item)
    {
        _bag.GoBackToThePocket(_bag.PlaceOf(item));
        Assert(_bag.Page == page - 1, $"The pocket isn't back on page {page}");
    }

    [When(@"^the player goes back and the battle Bag is back with the pocket ""([^""]+)"" selected$")]
    public void WhenTheFirstScreenIsBack(string pocket) => _bag.GoBackToTheFirstScreen(BattleBagGame.PocketNumber(pocket));

    [When("the player chooses it and the battle Bag closes")]
    public void WhenAnItemIsUsed() => _bag.Close(Pad.A);

    [When("the player goes back and the battle Bag closes")]
    public void WhenThePlayerGoesBack() => _bag.Close(Pad.B);

    private static int FirstScreenPosition(string button) => button switch
    {
        "the button of the item used last" => BattleBagGame.LastUsedButton,
        "the go back button" => BattleBagGame.FirstScreenGoBack,
        _ => BattleBagGame.PocketNumber(button["the pocket \"".Length..^1]),
    };

    private int PocketPosition(string target) => target switch
    {
        "its third place" => 2,
        "the previous page button" => BattleBagGame.PreviousPageButton,
        "the next page button" => BattleBagGame.NextPageButton,
        "the go back button" => BattleBagGame.PocketGoBack,
        _ => _bag.PlaceOf(target.Trim('"')),
    };

    private static int PageButton(string button) => button == "previous" ? BattleBagGame.PreviousPageButton : BattleBagGame.NextPageButton;

    private static int SheetPosition(string button) => button switch
    {
        "Usar" => BattleBagGame.UseButton,
        "Volver" => BattleBagGame.SheetGoBack,
        _ => throw new ArgumentException($"The sheet has no button \"{button}\""),
    };

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
