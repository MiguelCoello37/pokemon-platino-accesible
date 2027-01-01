using System;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the stats page says of a Pokémon: the screen's numbers in its order, its ability and the words of both (ST-56).</summary>
public sealed class PokemonDataStatsTests
{
    private const byte NotesPage = 1;
    private const byte StatsPage = 2;
    private const string Unreadable = "No puedo leer la memoria del juego";

    private ToolSession _tool = null!;
    private FakeSpeech _speech = null!;
    private PokemonDataGame _data = null!;

    [SetUp]
    public void StartTheTool()
    {
        var tool = ToolSession.WithNewFakes();
        _tool = tool;
        _speech = tool.Speech;
        var frames = new GameFrames(tool.Memory, tool);
        var field = new FieldSystem(tool.Memory);
        var team = new TeamGame(tool.Memory, tool.Rom, frames, field, new TextBoxGame(tool.Memory, frames));
        _data = new PokemonDataGame(tool.Memory, tool.Rom, frames, field, team);
        team.Add("Turtwig", 5, "male", 17, 23);
        team.Add("Starly", 3, "female", 0, 100);
        tool.Start();
    }

    [Test]
    public void ThreeDigitStatsAndAnHpOfZeroAreSaidAsWrittenWithNoPadding()
    {
        _data[1].Stats = new[] { 112, 100, 101, 99, 250 };
        OpenTheStatsOf(1);

        Assert.That(LastSaid(), Does.Contain("PS 0 de 100, Ataque 112, Defensa 100, At. Esp. 101, Def. Esp. 99, Velocidad 250"));
    }

    [Test]
    public void AnotherAbilityIsSaidWithItsOwnNameAndDescription()
    {
        _data[0].Ability = 66;
        OpenTheStatsOf(0, () => _data.SetAbilityWords(66, "Mar Llamas", "Potencia el fuego", "en un apuro."));

        Assert.That(LastSaid(), Does.EndWith("Habilidad: Mar Llamas. Potencia el fuego en un apuro."));
    }

    [Test]
    public void AnAbilityTheCartridgeHasNoWordsForMakesThePageAndItsDataUnreadable()
    {
        _data[0].Ability = 99;
        OpenTheStatsOf(0);
        Assert.That(LastSaid(), Does.Contain(Unreadable));

        Press(Shortcut.PreviousPlace);
        Assert.That(LastSaid(), Is.EqualTo(Unreadable));
    }

    // J goes back from the start of the list, so seven presses say the stats from the last datum to the first.
    [Test]
    public void TheDataGoThroughTheStatsInTheOrderOfTheScreen()
    {
        OpenTheStatsOf(0);

        var heard = Enumerable.Range(0, 7).Select(_ => PressAndSay(Shortcut.PreviousPlace)).Reverse().ToArray();

        Assert.That(heard, Is.EqualTo(new[]
        {
            "PS 17 de 23", "Ataque 12", "Defensa 11", "At. Esp. 9", "Def. Esp. 10", "Velocidad 8", "Habilidad: Espesura. Potencia la hierba.",
        }));
    }

    [Test]
    public void TheStatsOfAnEggAreNotSaidTheTitleAlone()
    {
        _data[0].IsEgg = true;
        OpenTheStatsOf(0);

        Assert.That(LastSaid(), Is.EqualTo("Habilidades"));
    }

    private string PressAndSay(Shortcut shortcut)
    {
        Press(shortcut);
        return LastSaid();
    }

    private void OpenTheStatsOf(int slot, Action? beforeTheStats = null)
    {
        _data.Open(slot);
        beforeTheStats?.Invoke();
        _data.ChangePage(Pad.Right, NotesPage);
        _data.ChangePage(Pad.Right, StatsPage);
    }

    private void Press(Shortcut shortcut) => _tool.Press(shortcut, held: false);

    private string LastSaid() => _speech.Said.Last().Text;
}
