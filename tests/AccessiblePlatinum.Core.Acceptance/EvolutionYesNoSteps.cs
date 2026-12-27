using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class EvolutionYesNoSteps
{
    private readonly EvolutionYesNoGame _yesNo;

    public EvolutionYesNoSteps(EvolutionYesNoGame yesNo) => _yesNo = yesNo;

    [Given("the evolution's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    [When("the evolution's Yes\\/No appears with the options {string} and {string}, with {string} selected")]
    public void WhenTheYesNoAppears(string first, string second, string selected)
    {
        var options = new[] { first, second };
        _yesNo.Appear(options, Array.IndexOf(options, selected));
    }

    [When("the player presses {word}, the evolution's Yes\\/No closes and the game starts the page {string}")]
    public void WhenThePlayerAnswersAndAPageFollows(string key, string page) =>
        _yesNo.Answer(Pad.Button(key), TextBoxGame.Page(page));
}
