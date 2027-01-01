using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ShopSteps
{
    private readonly ShopGame _shop;
    private readonly ToolSession _tool;

    public ShopSteps(ShopGame shop, ToolSession tool)
    {
        _shop = shop;
        _tool = tool;
    }

    [Given("the player has {int} pokédollars")]
    public void GivenThePlayerHasMoney(int money) => _shop.Money = money;

    [Given("the shop sells:")]
    public void GivenTheShopSells(DataTable items)
    {
        _shop.ClearItems();
        foreach (var row in items.Rows)
        {
            _shop.AddItem(row["item"], int.Parse(row["price"]), row["description"]);
        }
    }

    [Given("the shop sells the TM {int} with the move {string} for {int}")]
    public void GivenTheShopSellsATm(int tm, string move, int price)
    {
        _shop.ClearItems();
        _shop.AddTm(tm, move, price);
    }

    [When("the player presses down and the clerk's menu selects {string}")]
    public void WhenTheClerksMenuSelects(string option) => _shop.Press(Pad.Down, option);

    [When("the player chooses in the clerk's menu")]
    public void WhenThePlayerChoosesInTheClerksMenu() => _shop.Close(Pad.A);

    [Given("the list of items on sale appears with {string} selected")]
    [When("the list of items on sale appears with {string} selected")]
    public void WhenTheListAppears(string item) => _shop.ShowList(item);

    [When("the list of items on sale appears with the TM selected")]
    public void WhenTheListAppearsOnTheTm() => _shop.ShowListOnTheTm();

    [When("the player presses down and the list selects {string}")]
    public void WhenTheListSelects(string item) => _shop.PressInList(Pad.Down, item);

    [When("the player presses up and the list does not move")]
    public void WhenTheListDoesNotMove() => _shop.PressInListAndStay(Pad.Up);

    [When("the player presses down and the list selects the entry that leaves it, {string}")]
    public void WhenTheListSelectsTheEntryThatLeaves(string text) => _shop.PressToTheLeaveEntry(Pad.Down, text);

    [When("the list of items on sale closes")]
    public void WhenTheListCloses() => _shop.CloseList();

    [Given("the player presses N")]
    [When("the player presses N")]
    public void WhenThePlayerPressesN() => _tool.Press(Shortcut.Money, held: false);
}
