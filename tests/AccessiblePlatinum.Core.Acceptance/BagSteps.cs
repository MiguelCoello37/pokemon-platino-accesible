using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class BagSteps
{
    private readonly BagGame _bag;
    private readonly FakeSpeech _speech;
    private readonly ToolSession _tool;

    public BagSteps(BagGame bag, FakeSpeech speech, ToolSession tool)
    {
        _bag = bag;
        _speech = speech;
        _tool = tool;
    }

    [Given("the pocket {string} has:")]
    public void GivenThePocketHas(string pocket, DataTable items)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.Clear(number);
        foreach (var row in items.Rows)
        {
            _bag.AddItem(number, row["item"], int.Parse(row["quantity"]), row["description"]);
        }
    }

    [Given("the pocket {string} is empty")]
    public void GivenThePocketIsEmpty(string pocket) => _bag.Clear(BagGame.PocketNumber(pocket));

    [Given("the game's pocket number {int} is empty")]
    public void GivenThePocketNumberIsEmpty(int number) => _bag.Clear(number);

    [Given(@"^the pocket ""MT y MO"" has the TM (\d+) of the move ""([^""]*)"", (\d+) units?$")]
    public void GivenThePocketHasATm(int tm, string move, int units)
    {
        _bag.Clear(3);
        _bag.AddTm(tm, move, units);
    }

    [Given(@"^the pocket ""MT y MO"" has the TM (\d+) of the move ""([^""]*)"", (\d+) units?, and the HM (\d+) of the move ""([^""]*)""$")]
    public void GivenThePocketHasATmAndAnHm(int tm, string tmMove, int units, int hm, string hmMove)
    {
        GivenThePocketHasATm(tm, tmMove, units);
        _bag.AddHm(hm, hmMove);
    }

    [Given("the pocket {string} has {int} units of the berry number {int}, {string}")]
    public void GivenThePocketHasBerries(string pocket, int units, int number, string name)
    {
        _bag.Clear(BagGame.PocketNumber(pocket));
        _bag.AddBerry(number, name, units);
    }

    [Given("the pocket {string} has the key items {string} and {string}, with {string} assigned to the Y button")]
    public void GivenThePocketHasKeyItems(string pocket, string first, string second, string assigned)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.Clear(number);
        _bag.AddItem(number, first, 1, string.Empty);
        _bag.AddItem(number, second, 1, string.Empty);
        _bag.Register(assigned);
    }

    [Given("the Bag appears from the start menu on the pocket {string}")]
    [When("the Bag appears from the start menu on the pocket {string}")]
    public void WhenTheBagAppears(string pocket) => _bag.Appear(BagGame.PocketNumber(pocket), selected: null);

    [Given("the Bag appears from the start menu on the pocket {string}, with {string} selected")]
    [When("the Bag appears from the start menu on the pocket {string}, with {string} selected")]
    public void WhenTheBagAppearsWithSelected(string pocket, string option)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.Appear(number, _bag.IndexOf(number, option));
    }

    [Given("the Bag appears from the start menu on the pocket {string}, with the entry that closes it selected")]
    [When("the Bag appears from the start menu on the pocket {string}, with the entry that closes it selected")]
    public void WhenTheBagAppearsOnTheClosingEntry(string pocket)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.Appear(number, _bag.IndexOf(number, BagGame.CloseEntry));
    }

    [Given(@"^the Bag appears from the start menu on the pocket ""([^""]*)"", with the TM (\d+) selected$")]
    [When(@"^the Bag appears from the start menu on the pocket ""([^""]*)"", with the TM (\d+) selected$")]
    public void WhenTheBagAppearsOnATm(string pocket, int tm)
    {
        var number = BagGame.PocketNumber(pocket);
        _bag.Appear(number, _bag.IndexOfItem(number, BagGame.TmItem(tm)));
    }

    [Given("the Bag appears from the start menu on the game's pocket number {int}")]
    [When("the Bag appears from the start menu on the game's pocket number {int}")]
    public void WhenTheBagAppearsOnPocketNumber(int number) => _bag.Appear(number, selected: null);

    [When("the Bag opens another screen and comes back with {string} selected")]
    public void WhenTheBagOpensAnotherScreen(string option)
    {
        _bag.GoToAnotherScreen();
        _bag.Appear(_bag.Pocket, _bag.IndexOf(option));
    }

    [Given("the player is still hearing the pocket {string}")]
    public void GivenThePlayerIsStillHearingThePocket(string pocket)
    {
        Assert.That(_speech.Said.Last().Text, Does.StartWith(pocket), "the last thing said");
        Assert.That(_speech.IsSpeaking, Is.True, $"the pocket \"{pocket}\" has ended");
    }

    [When(@"^the player presses (right|left)$")]
    public void WhenThePlayerChangesPocket(string key) => _bag.PressToChangePocket(ListSteps.Button(key));

    [When(@"^the player presses right twice quickly and the Bag shows the pocket ""([^""]*)""$")]
    public void WhenThePlayerPassesPockets(string pocket)
    {
        _bag.PressToChangePocket(ListGame.ButtonRight);
        _bag.PressToChangePocket(ListGame.ButtonRight);
        _bag.ShowPocket(BagGame.PocketNumber(pocket));
    }

    [When("the Bag shows the pocket {string}")]
    public void WhenTheBagShowsThePocket(string pocket) => _bag.ShowPocket(BagGame.PocketNumber(pocket));

    [When("the player presses right and the Bag goes to the pocket {string}")]
    public void WhenThePlayerGoesToThePocket(string pocket)
    {
        _bag.PressToChangePocket(ListGame.ButtonRight);
        _bag.ShowPocket(BagGame.PocketNumber(pocket));
    }

    [Then("the pocket {string} stops being spoken")]
    public void ThenThePocketStopsBeingSpoken(string pocket) =>
        Assert.That(_speech.SilencedAfter(_speech.Said.Count - 1), Is.True, $"the pocket \"{pocket}\" wasn't stopped");

    [When(@"^the player presses (\w+) and the (TM|HM) (\d+) is selected$")]
    public void WhenThePlayerSelectsATmOrHm(string key, string kind, int number) =>
        _bag.Press(ListSteps.Button(key), _bag.IndexOfItem(kind == "TM" ? BagGame.TmItem(number) : BagGame.HmItem(number)));

    [When(@"^the player presses (\w+) and the entry that closes the Bag is selected$")]
    public void WhenThePlayerSelectsTheClosingEntry(string key) =>
        _bag.Press(ListSteps.Button(key), _bag.IndexOf(BagGame.CloseEntry));

    [When("the player goes down to the entry that closes the Bag")]
    public void WhenThePlayerGoesDownToTheClosingEntry() =>
        _bag.Press(ListGame.ButtonDown, _bag.IndexOf(BagGame.CloseEntry));

    [Given("the player presses A and the menu of {string} opens")]
    [When("the player presses A and the menu of {string} opens")]
    public void WhenThePlayerOpensTheItemMenu(string item) => _bag.PressA();

    [When("the menu closes with {int} units of {string} left")]
    public void WhenTheMenuCloses(int units, string item)
    {
        _bag.SetQuantity(units);
        _bag.ListComesBack();
    }

    [Given("the player presses Select to move {string}")]
    public void GivenThePlayerMovesAnItem(string item) => _bag.PressSelect();

    [When("the player presses B and the list comes back with {string} selected")]
    public void WhenTheListComesBack(string item) => _bag.ListComesBack();

    [Given("the player presses B and the Bag closes")]
    [When("the player presses B and the Bag closes")]
    public void WhenTheBagCloses() => _bag.Close(ListGame.ButtonB);
}
