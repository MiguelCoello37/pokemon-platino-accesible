using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ConversationListSteps
{
    private readonly ConversationListGame _list;

    public ConversationListSteps(ConversationListGame list) => _list = list;

    [Given("^a conversation's option list appears in (\\d+) columns with the options (.*), with \"(.*)\" selected$")]
    [When("^a conversation's option list appears in (\\d+) columns with the options (.*), with \"(.*)\" selected$")]
    public void WhenAListInColumnsAppears(int columns, string options, string selected) =>
        _list.AppearInColumns(Quoted(options), columns, selected);

    [Given("^a conversation's option list appears in 1 column with (\\d+) options, of which the screen shows (\\d+), with \"(.*)\", the (\\d+)(?:st|nd|rd|th), selected$")]
    [When("^a conversation's option list appears in 1 column with (\\d+) options, of which the screen shows (\\d+), with \"(.*)\", the (\\d+)(?:st|nd|rd|th), selected$")]
    public void WhenALongListAppears(int count, int shown, string selected, int position) =>
        _list.AppearLong(count, shown, selected, position);

    [Given("^a conversation's option list appears in 1 column with the headings (.*) among the options (.*), with \"(.*)\" selected$")]
    [When("^a conversation's option list appears in 1 column with the headings (.*) among the options (.*), with \"(.*)\" selected$")]
    public void WhenAListWithHeadingsAppears(string headings, string options, string selected) =>
        _list.AppearWithHeadings(Quoted(headings), Quoted(options), selected);

    [When("the player presses {word} and the selection moves to {string}")]
    public void WhenTheSelectionMoves(string key, string selected) => _list.Press(Pad.Button(key), selected);

    [When("^the player presses (\\w+) and the list scrolls to \"(.*)\", the (\\d+)(?:st|nd|rd|th)$")]
    public void WhenTheListScrolls(string key, string selected, int position) =>
        _list.Scroll(Pad.Button(key), selected, position);

    [When("the player presses {word} and the conversation's option list closes with no more text")]
    public void WhenThePlayerLeaves(string key) => _list.Answer(Pad.Button(key), page: null);

    [Given("the player presses {word}, the conversation's option list closes and the game starts the page {string}")]
    [When("the player presses {word}, the conversation's option list closes and the game starts the page {string}")]
    public void WhenThePlayerChoosesAndAPageFollows(string key, string page) =>
        _list.Answer(Pad.Button(key), TextBoxGame.Page(page));

    private static List<string> Quoted(string text) =>
        Regex.Matches(text, "\"([^\"]*)\"").Select(match => match.Groups[1].Value).ToList();
}
