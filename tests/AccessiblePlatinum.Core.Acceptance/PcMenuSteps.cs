using System;
using System.Collections.Generic;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PcMenuSteps
{
    // What the game writes, by the invented sentences of the scenarios: the id of its message (bank 19 of the texts).
    private static readonly Dictionary<string, uint> MessageIds = new()
    {
        ["Starly fue liberado"] = 3,
        ["¡Hasta pronto, Starly!"] = 4,
        ["¡Starly ha regresado!"] = 32,
        ["¿No quería irse?"] = 33,
        ["No puedes quedarte sin Pokémon"] = 6,
    };

    private const uint BoxQuestion = 19;

    private readonly PcGame _pc;
    private readonly TeamGame _team;
    private int _slot;

    public PcMenuSteps(PcGame pc, TeamGame team)
    {
        _pc = pc;
        _team = team;
    }

    [Given("the PC is in deposit mode")]
    public void GivenTheModeIsDeposit() => _pc.Mode = 0;

    [Given("the {word} Pokémon has the mark {string} set")]
    public void GivenTheMarkIsSet(string ordinal, string mark) => _pc.SetMark(mark);

    [When("the PC's menu of the Pokémon appears under {string} with {string} selected")]
    public void WhenTheMenuAppearsUnder(string message, string selected) => _pc.OpenMenu(_pc.Position, message, selected);

    [Given("the PC's menu of the {word} Pokémon appears with {string} selected")]
    public void GivenTheMenuAppears(string ordinal, string selected)
    {
        _slot = Slot(ordinal);
        _pc.OpenMenu(_slot, $"{_team[_slot].Name} está seleccionado", selected);
    }

    [When("the PC's marks menu of the {word} Pokémon appears under {string} with {string} selected")]
    public void WhenTheMarksAppear(string ordinal, string message, string selected)
    {
        _slot = Slot(ordinal);
        _pc.OpenMarks(_slot, message, selected);
    }

    [When("the player presses A and the PC's marks menu toggles {string}")]
    public void WhenTheMarkToggles(string mark) => _pc.ToggleMark(mark);

    [When("the player presses {word} and the PC's menu selects {string}")]
    public void WhenTheSelectionMoves(string key, string selected) => _pc.PressInMenu(Pad.Button(key), selected);

    [When("the PC asks {string} with {string} selected")]
    public void WhenThePcAsks(string question, string selected) => _pc.AskYesNo(question, selected);

    [Given("the PC's box selector appears under {string}")]
    [When("the PC's box selector appears under {string}")]
    public void WhenTheBoxSelectorAppears(string question) => _pc.WriteMessage(BoxQuestion, question);

    [When("the PC writes {string}")]
    public void WhenThePcWrites(string message) => _pc.WriteMessage(MessageIds[message], message);

    [When("the PC's menu closes and the team window selects the {word} Pokémon")]
    public void WhenTheMenuCloses(string ordinal) => _pc.CloseMenu(Slot(ordinal));

    [When("the Pokémon is left in a box and the team window selects the {word} Pokémon")]
    public void WhenThePokemonIsLeft(string ordinal)
    {
        _pc.Leave();
        _pc.CloseMenu(Slot(ordinal));
    }

    [When("the Pokémon is left in a box and the team window's cursor stays on the empty place")]
    public void WhenThePokemonIsLeftAtTheEnd() => _pc.Leave();

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
