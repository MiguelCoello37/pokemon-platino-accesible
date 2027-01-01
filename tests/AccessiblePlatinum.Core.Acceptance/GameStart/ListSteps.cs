using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ListSteps
{
    private readonly TextBoxGame _game;
    private readonly ListGame _list;
    private readonly ToolSession _tool;

    public ListSteps(TextBoxGame game, ListGame list, ToolSession tool)
    {
        _game = game;
        _list = list;
        _tool = tool;
    }

    // The tool's window then shows what the session says after the list appears.
    [Given("a list appears with the options {string} and {string}, with {string} selected")]
    [When("a list appears with the options {string} and {string}, with {string} selected")]
    public void WhenAListAppears(string first, string second, string selected)
    {
        var options = new[] { first, second };
        _list.Appear(options, Array.IndexOf(options, selected));
    }

    [Given("the game has finished writing the page {string}")]
    public void GivenTheGameHasFinishedWriting(string page)
    {
        _game.StartPage(TextBoxGame.Page(page), written: 1);
        _game.FinishWriting();
    }

    [When("the player presses down, {string} is selected and the player keeps holding down")]
    public void WhenThePlayerHoldsDown(string selected)
    {
        _list.Press(Pad.Down, _list.IndexOf(selected));
        _list.KeepHolding(Pad.Down);
    }

    [Given("the player is holding down")]
    public void GivenThePlayerIsHoldingDown() => _list.HoldDown(Pad.Down);

    [When("the game moves the selection to {string} because down is still held")]
    public void WhenTheGameMovesTheSelectionWhileHeld(string selected) =>
        _list.MoveWhileHeld(Pad.Down, _list.IndexOf(selected));

    [When("time passes and the player presses nothing")]
    public void WhenTimePasses() => _list.TimePasses();

    [Given("the player chooses {string} and the list closes")]
    public void GivenThePlayerChooses(string option) => Choose(option, Pad.A);

    [When("the player chooses {string} and the game goes to a screen with no list")]
    public void WhenThePlayerChoosesAndTheGameGoesOn(string option)
    {
        Choose(option, Pad.A);
        _list.GoToAScreenWithNoList();
    }

    [Given("the player chooses {string} and the game starts the page {string}")]
    public void GivenThePlayerChoosesAndTheGameStartsAPage(string option, string page)
    {
        Choose(option, Pad.A);
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [When("the player presses {word}, the list closes and the game starts the page {string}")]
    public void WhenThePlayerAnswers(string key, string page)
    {
        _list.Choose(Pad.Button(key));
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    private void Choose(string option, ushort button)
    {
        Assert.That(_list.Selected, Is.EqualTo(option), "the option selected when choosing");
        _list.Choose(button);
    }
}
