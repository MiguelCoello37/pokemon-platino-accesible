using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The step the switch screen and the battle's Bag share: the game refuses what the player chose and writes why in the
/// screen's own box. Which screen it is the one on screen.
/// </summary>
[Binding]
public sealed class BattleMessageSteps
{
    private readonly BattleSwitchGame _switch;
    private readonly BattleBagGame _bag;

    public BattleMessageSteps(BattleSwitchGame switchScreen, BattleBagGame bag)
    {
        _switch = switchScreen;
        _bag = bag;
    }

    [When("the player chooses it and the game writes {string}")]
    public void WhenTheGameWrites(string message)
    {
        if (_bag.IsOnScreen)
        {
            _bag.Say(message);
        }
        else
        {
            _switch.Say(message);
        }
    }
}
