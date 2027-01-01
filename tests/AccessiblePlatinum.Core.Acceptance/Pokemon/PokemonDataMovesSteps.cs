using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PokemonDataMovesSteps
{
    private const byte MovesPage = 3;

    private readonly PokemonDataGame _data;
    private readonly FakeSpeech _speech;

    public PokemonDataMovesSteps(PokemonDataGame data, ToolSession tool)
    {
        _data = data;
        _speech = tool.Speech;
    }

    [When("the player presses right until the data show the moves")]
    public void WhenThePlayerGoesToTheMoves() => _data.ChangePage(Pad.Right, MovesPage);

    [Given("the data show the moves of the first Pokémon")]
    public void GivenTheDataShowTheMovesOfTheFirst()
    {
        _data.Open(0);
        _data.ChangePage(Pad.Right, MovesPage);
    }

    [Given("the data show the move {string} selected")]
    public void GivenTheDataShowTheMoveSelected(string move)
    {
        GivenTheDataShowTheMovesOfTheFirst();
        _data.SelectFirstMove();
        _data.MoveSelectionTo(Pad.Down, move);
    }

    // A starts on the first move, as the game does, and goes down to the one named.
    [When("the player presses {word} and the data select the move {string}")]
    public void WhenThePlayerSelects(string key, string move)
    {
        if (key == "A")
        {
            _data.SelectFirstMove();
            _data.MoveSelectionTo(Pad.Down, move);
            return;
        }

        _data.MoveSelectionTo(Pad.Button(key), move);
    }

    [When("the player marks it")]
    public void WhenThePlayerMarksIt() => _data.Mark();

    [When("the player marks it and changes its place with {string}")]
    public void WhenThePlayerChangesItsPlace(string move)
    {
        _data.Mark();
        _data.ChangePlaceWith(move);
    }

    [When("the player leaves the selection")]
    public void WhenThePlayerLeavesTheSelection() => _data.LeaveSelection();

    [Then("the player hears it interrupting what was being spoken")]
    public void ThenItInterrupted() => Assert.That(_speech.Said[^1].Interrupt, Is.True);
}
