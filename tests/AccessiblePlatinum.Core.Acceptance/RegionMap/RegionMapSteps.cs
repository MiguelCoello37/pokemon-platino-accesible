using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class RegionMapSteps
{
    private const string Map = "(Fly's map|the Map of the Bag|the map on the wall)";
    private const string Square = @"(\d+), (\d+)";

    private readonly RegionMapGame _map;

    public RegionMapSteps(RegionMapGame map)
    {
        _map = map;
    }

    [Given("the region map has these squares:")]
    [Given("the region map also has these squares:")]
    public void GivenTheRegionMapHasTheseSquares(DataTable squares)
    {
        foreach (var row in squares.Rows)
        {
            _map.SetSquare(int.Parse(row["column"]), int.Parse(row["row"]),
                new RegionMapGame.Square(row["name"], row["kind"], row["can be flown to"] == "yes"));
        }
    }

    [Given(@"^the region map also has the square " + Square + @" of ""([^""]*)"", which the game hasn't put on the map yet$")]
    public void GivenAPlaceNotOnTheMapYet(int column, int row, string name) =>
        _map.SetSquare(column, row, new RegionMapGame.Square(name, "other", CanFly: false, Revealed: false));

    [Given("the game's question in Fly's map is {string}")]
    public void GivenTheQuestion(string question) => _map.SetQuestion(question);

    [Given(@"^the player is in the square " + Square + "$")]
    public void GivenThePlayerIsInTheSquare(int column, int row) => _map.Player = (column, row);

    [Given("^" + Map + " appears$")]
    [When("^" + Map + " appears$")]
    public void WhenTheMapAppears(string map) => _map.Appear(map switch
    {
        "Fly's map" => RegionMapGame.FlyMap,
        "the Map of the Bag" => RegionMapGame.BagMap,
        _ => RegionMapGame.WallMap,
    });

    [Given("^the cursor moves to the square " + Square + "$")]
    [When("^the cursor moves to the square " + Square + "$")]
    public void WhenTheCursorMoves(int column, int row) => _map.Move(column, row);

    [When(@"^the player presses (left|right|up|down) and the cursor moves to the square " + Square + "$")]
    public void WhenThePlayerMovesTheCursor(string direction, int column, int row) => _map.Move(column, row, Pad.Button(direction));

    [When(@"^the player presses (left|right|up|down) and the cursor doesn't move$")]
    public void WhenTheCursorDoesntMove(string direction) => _map.PressWithoutMoving(Pad.Button(direction));

    [When("^the player holds (left|right|up|down) and the cursor goes through the squares " + Square + " and " + Square + " to " + Square + "$")]
    public void WhenThePlayerHolds(string direction, int column, int row, int nextColumn, int nextRow, int lastColumn, int lastRow) =>
        _map.Hold(Pad.Button(direction), (column, row), (nextColumn, nextRow), (lastColumn, lastRow));

    [When("the player presses A and Fly's map stays open")]
    public void WhenThePlayerPressesAAndTheMapStays() => _map.PressWithoutMoving(Pad.A);

    [When("the player presses {word} and the region map closes")]
    public void WhenTheMapCloses(string button) => _map.Close(Pad.Button(button));
}
