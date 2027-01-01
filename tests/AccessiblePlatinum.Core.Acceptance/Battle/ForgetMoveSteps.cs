using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ForgetMoveSteps
{
    private readonly ForgetMoveGame _screen;
    private readonly FakeSpeech _speech;

    public ForgetMoveSteps(ForgetMoveGame screen, ToolSession tool)
    {
        _screen = screen;
        _speech = tool.Speech;
    }

    [Given("the battle asks {string}")]
    public void GivenTheBattleAsks(string question) => _screen.Ask(question);

    [Given("the Pokémon knows these moves and wants to learn the last one:")]
    public void GivenThePokemonKnows(Table table)
    {
        foreach (var row in table.Rows)
        {
            var slot = ForgetMoveGame.Option(row["slot"]);
            _screen.SetMove(slot, new FakeSheetMove(row["name"], row["type"], row["class"], Number(row["power"]), Number(row["accuracy"]),
                Number(row["PP left"]), Number(row["PP maximum"]), row["description"]));
        }
    }

    [Given("the button that confirms says {string} for a known move and {string} for the new one")]
    public void GivenTheButtonsThatConfirm(string known, string @new) => _screen.SetConfirms(known, @new);

    [Given("the player has opened the sheet of {string}")]
    [When("the player opens the sheet of {string}")]
    public void WhenThePlayerOpensTheSheet(string move) => _screen.OpenSheet(ForgetMoveGame.Option(move));

    [When("the player moves to the button to go back and then to the button that confirms")]
    public void WhenThePlayerMovesOnTheSheet()
    {
        _screen.Press(Pad.Down, ForgetMoveGame.SheetGoBack);
        _screen.Press(Pad.Up, ForgetMoveGame.SheetConfirm);
    }

    [When("the player confirms and the game warns {string}")]
    public void WhenTheGameWarns(string warning) => _screen.Refuse(warning);

    [When("the player goes back to the list of moves to forget")]
    public void WhenThePlayerGoesBack() => _screen.GoBackToTheList();

    [When("the forget-move screen closes")]
    public void WhenTheScreenCloses() => _screen.Close();

    [Then("the player hears {string} and then {string}")]
    public void ThenThePlayerHearsAndThen(string first, string second) =>
        Assert.That(_speech.Said.TakeLast(2), Is.EqualTo(new[] { (first, true), (second, true) }));

    [Then("what was being spoken has stopped")]
    public void ThenWhatWasBeingSpokenHasStopped()
    {
        var sheet = _speech.Said.FindLastIndex(said => said.Text.Contains(','));
        Assert.That(sheet, Is.GreaterThanOrEqualTo(0), "nothing was said of the screen");
        Assert.That(_speech.SilencedAfter(sheet), Is.True, "it wasn't stopped");
    }

    private static int Number(string cell) => cell.Length == 0 ? 0 : int.Parse(cell);
}
