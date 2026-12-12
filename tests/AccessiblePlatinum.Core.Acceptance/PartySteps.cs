using System;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PartySteps
{
    private readonly PartyGame _party;

    public PartySteps(PartyGame party)
    {
        _party = party;
    }

    [Given("the player's team is:")]
    public void GivenTheTeam(DataTable team)
    {
        foreach (var row in team.Rows)
        {
            _party.Add(row["name"], int.Parse(row["level"]), row["gender"], int.Parse(row["hp"]), int.Parse(row["max hp"]));
        }
    }

    [Given("the {word} Pokémon is poisoned and holds an item")]
    public void GivenIsPoisonedWithAnItem(string ordinal)
    {
        _party.Poison(Slot(ordinal));
        _party[Slot(ordinal)].HeldItem = 149;
    }

    [Given("the {word} Pokémon has fainted")]
    public void GivenHasFainted(string ordinal) => _party.Faint(Slot(ordinal));

    [Given("the {word} Pokémon is an egg")]
    public void GivenIsAnEgg(string ordinal) => _party[Slot(ordinal)].IsEgg = true;

    [Given("the team screen appears with the {word} Pokémon selected")]
    [When("the team screen appears with the {word} Pokémon selected")]
    public void WhenTheScreenAppears(string ordinal) => _party.Appear(Slot(ordinal));

    [When("the player presses {word} and the team screen selects the {word} Pokémon")]
    public void WhenThePlayerMoves(string key, string ordinal) => _party.Press(Pad.Button(key), Slot(ordinal));

    [When("the player presses {word} and the team screen selects the button {string}")]
    public void WhenThePlayerMovesToTheButton(string key, string word)
    {
        _party.SetLeaveWord(word);
        _party.Press(Pad.Button(key), _party.LeaveButtonCursor);
    }

    [When("the team screen closes")]
    public void WhenTheScreenCloses() => _party.Close(Pad.B);

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
