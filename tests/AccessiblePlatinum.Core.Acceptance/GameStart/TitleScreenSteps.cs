using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class TitleScreenSteps
{
    private const string Asked = "PULSA START";

    private readonly TitleScreenGame _title;

    public TitleScreenSteps(TitleScreenGame title) => _title = title;

    [Given("the title screen asks for {string}")]
    [When("the title screen asks for {string}")]
    public void WhenTheTitleScreenAsks(string text)
    {
        Assert.That(text, Is.EqualTo(Asked));
        _title.Appear();
    }

    [When("the text of the title screen blinks {int} times")]
    public void WhenItBlinks(int times) => _title.Blink(times);

    [When("the game shows the opening and the title screen asks for {string} again")]
    public void WhenTheOpeningPlays(string text)
    {
        Assert.That(text, Is.EqualTo(Asked));
        _title.ShowOpeningAndComeBack();
    }

    [When("the player presses Start and the title screen closes")]
    public void WhenThePlayerPressesStart() => _title.Close(Pad.Start);
}
