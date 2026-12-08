using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class OverworldYesNoSteps
{
    private readonly OverworldYesNoGame _yesNo;

    public OverworldYesNoSteps(OverworldYesNoGame yesNo)
    {
        _yesNo = yesNo;
    }

    [Given("the overworld's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    [When("the overworld's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    public void WhenTheYesNoAppears(string first, string second, string selected)
    {
        var options = new[] { first, second };
        _yesNo.Appear(options, Array.IndexOf(options, selected));
    }

    [Given("the player presses {word}, the overworld's Yes\\/No closes and the game starts the page {string}")]
    [When("the player presses {word}, the overworld's Yes\\/No closes and the game starts the page {string}")]
    public void WhenThePlayerAnswersAndAPageFollows(string key, string page) =>
        _yesNo.Answer(ListSteps.Button(key), TextBoxGame.Page(page));

    [When("the player presses {word} and the overworld's Yes\\/No closes with no more text")]
    public void WhenThePlayerAnswers(string key) => _yesNo.Answer(ListSteps.Button(key), page: null);
}
