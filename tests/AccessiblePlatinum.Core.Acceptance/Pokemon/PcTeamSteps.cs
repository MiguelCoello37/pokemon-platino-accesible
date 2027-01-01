using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PcTeamSteps
{
    // The item's number in the game's items, whose name is the Oran Berry's.
    private const int OranBerry = 155;

    private readonly PcGame _pc;

    public PcTeamSteps(PcGame pc)
    {
        _pc = pc;
    }

    [Given("the {word} Pokémon holds the item {string}")]
    public void GivenHoldsTheItem(string ordinal, string name) => _pc.GiveItem(Slot(ordinal), OranBerry, name);

    [Given("the PC's team window appears with the {word} Pokémon selected")]
    [When("the PC's team window appears with the {word} Pokémon selected")]
    public void WhenTheWindowAppears(string ordinal) => _pc.Appear(Slot(ordinal));

    [When("the player presses {word} and the PC's team window selects the {word} Pokémon")]
    public void WhenThePlayerMoves(string key, string ordinal) => _pc.Press(Pad.Button(key), Slot(ordinal));

    // The word in the scenario is ours (the button is a picture): the test only moves to the button.
    [When("the player presses {word} and the PC's team window selects the button {string}")]
    public void WhenThePlayerMovesToTheButton(string key, string word) => _pc.Press(Pad.Button(key), PcGame.ButtonPosition);

    [When("the PC's team window closes")]
    public void WhenTheWindowCloses() => _pc.Close();

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
