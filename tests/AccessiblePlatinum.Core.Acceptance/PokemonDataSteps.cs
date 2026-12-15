using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PokemonDataSteps
{
    private const byte NotesPage = 1;

    private readonly PokemonDataGame _data;
    private readonly FakeSpeech _speech;

    public PokemonDataSteps(PokemonDataGame data, ToolSession tool)
    {
        _data = data;
        _speech = tool.Speech;
    }

    [Given("the player opens the data of the {word} Pokémon")]
    [When("the player opens the data of the {word} Pokémon")]
    public void WhenThePlayerOpensTheData(string ordinal) => _data.Open(Slot(ordinal));

    [Given("the first Pokémon is shiny and has had the Pokérus")]
    public void GivenIsShinyAndHadThePokerus()
    {
        _data[0].Shiny = true;
        _data[0].Pokerus = 2;
    }

    [When("the player presses right and the data show the page of the trainer's notes")]
    public void WhenThePlayerGoesToTheNotes() => _data.ChangePage(Pad.Right, NotesPage);

    [When("the player presses right and the data show the trainer's notes")]
    public void WhenThePlayerGoesToTheTrainersNotes() => _data.ChangePage(Pad.Right, NotesPage);

    [Given("the data show the trainer's notes of the first Pokémon")]
    public void GivenTheDataShowTheNotesOfTheFirst()
    {
        _data.Open(0);
        _data.ChangePage(Pad.Right, NotesPage);
    }

    [When("the player presses down and the data show the second Pokémon")]
    public void WhenThePlayerGoesToTheSecond() => _data.ChangePokemon(Pad.Down, 1);

    [When("the player closes the data")]
    public void WhenThePlayerClosesTheData() => _data.Close();

    [Then("the player has heard the information page {int} time(s)")]
    public void ThenThePlayerHasHeardTheInformationPage(int times) =>
        Assert.That(_speech.Said.Count(said => said.Text.StartsWith(PokemonDataGame.InformationTitle + ".", StringComparison.Ordinal)), Is.EqualTo(times));

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
