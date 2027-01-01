using System;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PokemonDataSteps
{
    private const byte NotesPage = 1;
    private const byte StatsPage = 2;

    private static readonly string[] Months =
        { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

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

    [Given(@"^the first Pokémon was caught on route (\d+) at level (\d+) on (\w+) (\d+)(?:st|nd|rd|th) (\d+)$")]
    public void GivenTheFirstWasCaught(int route, int level, string month, int day, int year)
    {
        _data[0].MetLocation = PlaceOfRoute(route);
        _data[0].MetLevel = level;
        _data[0].MetDate = Date(year, month, day);
    }

    [Given(@"^the first Pokémon was traded and met on route (\d+) at level (\d+) on (\w+) (\d+)(?:st|nd|rd|th) (\d+)$")]
    public void GivenTheFirstWasTraded(int route, int level, string month, int day, int year)
    {
        GivenTheFirstWasCaught(route, level, month, day, year);
        _data[0].Trainer = "Otro";
        _data[0].TrainerId = PokemonDataGame.Datum.DefaultTrainerId + 1;
    }

    [Given(@"^the first Pokémon hatched in Jubilife City on (\w+) (\d+)(?:st|nd|rd|th) (\d+) from an egg got on (\w+) (\d+)(?:st|nd|rd|th) (\d+) on route (\d+)$")]
    public void GivenTheFirstHatched(string hatchMonth, int hatchDay, int hatchYear, string eggMonth, int eggDay, int eggYear, int route)
    {
        _data[0].MetLocation = PokemonDataGame.JubilifeCity;
        _data[0].MetDate = Date(hatchYear, hatchMonth, hatchDay);
        _data[0].EggLocation = PlaceOfRoute(route);
        _data[0].EggDate = Date(eggYear, eggMonth, eggDay);
    }

    [When("the player presses right and the data show the page of the trainer's notes")]
    [When("the player presses right and the data show the trainer's notes")]
    public void WhenThePlayerGoesToTheNotes() => _data.ChangePage(Pad.Right, NotesPage);

    [Given("the data show the trainer's notes of the first Pokémon")]
    public void GivenTheDataShowTheNotesOfTheFirst()
    {
        _data.Open(0);
        _data.ChangePage(Pad.Right, NotesPage);
    }

    [When("the player presses right until the data show the stats")]
    public void WhenThePlayerGoesToTheStats()
    {
        _data.ChangePage(Pad.Right, NotesPage);
        _data.ChangePage(Pad.Right, StatsPage);
    }

    [Given("the data show the stats of the first Pokémon")]
    public void GivenTheDataShowTheStatsOfTheFirst()
    {
        _data.Open(0);
        WhenThePlayerGoesToTheStats();
    }

    [When("the player presses down and the data show the second Pokémon")]
    public void WhenThePlayerGoesToTheSecond() => _data.ChangePokemon(Pad.Down, 1);

    [When("the player closes the data")]
    public void WhenThePlayerClosesTheData() => _data.Close();

    [Then("the player has heard the information page {int} time(s)")]
    public void ThenThePlayerHasHeardTheInformationPage(int times) =>
        Assert.That(_speech.Said.Count(said => said.Text.StartsWith(PokemonDataGame.InformationTitle + ".", StringComparison.Ordinal)), Is.EqualTo(times));

    // The only route the fake game has a name for is the first of Sinnoh's, the 201.
    private static int PlaceOfRoute(int route) => route == 201
        ? PokemonDataGame.Route201
        : throw new ArgumentException($"The test has no place for route {route}");

    // The game keeps the year since 2000.
    private static (int Year, int Month, int Day) Date(int year, string month, int day) => (year - 2000, Array.IndexOf(Months, month) + 1, day);

    private static int Slot(string ordinal) => ordinal switch
    {
        "first" => 0,
        "second" => 1,
        _ => throw new ArgumentException($"The test has no \"{ordinal}\" Pokémon"),
    };
}
