using System;
using System.Collections.Generic;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ListSteps
{
    private readonly TextBoxGame _game;
    private readonly ListGame _list;
    private readonly ToolSession _tool;
    private readonly StartMenuGame _startMenu;
    private IReadOnlyList<string> _options = Array.Empty<string>();

    public ListSteps(TextBoxGame game, ListGame list, ToolSession tool, StartMenuGame startMenu)
    {
        _game = game;
        _list = list;
        _tool = tool;
        _startMenu = startMenu;
    }

    // The tool's window then shows what the session says after the list appears.
    [Given("a list appears with the options {string} and {string}, with {string} selected")]
    [When("a list appears with the options {string} and {string}, with {string} selected")]
    public void WhenAListAppears(string first, string second, string selected)
    {
        _options = new[] { first, second };
        _list.Appear(_options, IndexOf(selected));
        _tool.WindowText = _tool.Game!.WindowText;
    }

    [Given("the game has finished writing the page {string}")]
    public void GivenTheGameHasFinishedWriting(string page)
    {
        _game.StartPage(TextBoxGame.Page(page), written: 1);
        _game.FinishWriting();
    }

    // The start menu and the lists move the same way: the step acts on whichever is on screen.
    [Given("the player presses {word} and {string} is selected")]
    [When("the player presses {word} and {string} is selected")]
    public void WhenThePlayerMovesTheSelection(string key, string selected)
    {
        if (_startMenu.IsOnScreen)
        {
            _startMenu.Press(Button(key), _startMenu.IndexOf(selected));
        }
        else
        {
            _list.Press(Button(key), IndexOf(selected));
        }
    }

    [When("the player presses {word} and the selection doesn't move")]
    public void WhenThePlayerPressesPastTheEnd(string key) => _list.Press(Button(key), IndexOf(_list.Selected));

    [When("the player presses down, {string} is selected and the player keeps holding down")]
    public void WhenThePlayerHoldsDown(string selected)
    {
        _list.Press(ListGame.ButtonDown, IndexOf(selected));
        _list.KeepHolding(ListGame.ButtonDown);
    }

    [Given("the player is holding down")]
    public void GivenThePlayerIsHoldingDown() => _list.HoldDown(ListGame.ButtonDown);

    [When("the game moves the selection to {string} because down is still held")]
    public void WhenTheGameMovesTheSelectionWhileHeld(string selected) =>
        _list.MoveWhileHeld(ListGame.ButtonDown, IndexOf(selected));

    [When("time passes and the player presses nothing")]
    public void WhenTimePasses() => _list.TimePasses();

    [Given("the player chooses {string} and the list closes")]
    public void GivenThePlayerChooses(string option) => Choose(option, ListGame.ButtonA);

    [When("the player chooses {string} and the game goes to a screen with no list")]
    public void WhenThePlayerChoosesAndTheGameGoesOn(string option)
    {
        Choose(option, ListGame.ButtonA);
        _list.GoToAScreenWithNoList();
    }

    [Given("the player chooses {string} and the game starts the page {string}")]
    public void GivenThePlayerChoosesAndTheGameStartsAPage(string option, string page)
    {
        Choose(option, ListGame.ButtonA);
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    [When("the player presses {word}, the list closes and the game starts the page {string}")]
    public void WhenThePlayerAnswers(string key, string page)
    {
        _list.Choose(Button(key));
        _game.StartPage(TextBoxGame.Page(page), written: 1);
    }

    internal static ushort Button(string key) => key switch
    {
        "A" => ListGame.ButtonA,
        "B" => ListGame.ButtonB,
        "X" => StartMenuGame.ButtonX,
        "up" => ListGame.ButtonUp,
        "down" => ListGame.ButtonDown,
        "left" => MovesMenuGame.ButtonLeft,
        "right" => MovesMenuGame.ButtonRight,
        _ => throw new ArgumentException($"The test has no button \"{key}\""),
    };

    private void Choose(string option, ushort button)
    {
        Assert.That(_list.Selected, Is.EqualTo(option), "the option selected when choosing");
        _list.Choose(button);
    }

    private int IndexOf(string option)
    {
        for (var i = 0; i < _options.Count; i++)
        {
            if (_options[i] == option)
            {
                return i;
            }
        }

        throw new ArgumentException($"\"{option}\" isn't one of the list's options");
    }
}
