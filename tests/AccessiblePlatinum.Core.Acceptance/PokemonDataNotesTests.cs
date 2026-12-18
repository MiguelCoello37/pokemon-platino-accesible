using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// What the trainer's notes say of a Pokémon's own data, which the game keeps encrypted: the characteristic (the
/// game's rule over the personality and the IVs) and the sentences the data blocks decide (docs/implementation/pokemon-data-screen.md).
/// </summary>
public sealed class PokemonDataNotesTests
{
    private const byte NotesPage = 1;
    private const string Unreadable = "No puedo leer la memoria del juego";

    // The first Pokémon of the save state in slot 1, as the game kept it on 2026-12-15 (traced on a hidden BizHawk):
    // a Grotle with the personality 0x277A5AE2 and the IVs 7, 29, 10, 4, 14 and 17. It is the one check of the
    // decryption that doesn't repeat its code, which the fake's encryption does.
    internal const string RealPokemon =
        "e25a7a2700002b71c695dd612498de0a3c53a4bb5f4b9d41d80bab84e692a403ad3d5ad10e2ab7419f371862ae4ca41b5c74605e0f229dd3"
        + "517539f0b306405d0b5489679df6f4d42a91878a59d2b788edd340ac025d311a754fcafd8e521441238d8e020cb532bf142adfa3441d5210a"
        + "7b4bb136a569947bc6e13719d7efe241f220f949ae2f0ba";

    internal static readonly byte[] Real = Enumerable.Range(0, RealPokemon.Length / 2)
        .Select(at => Convert.ToByte(RealPokemon.Substring(at * 2, 2), 16))
        .ToArray();

    private FakeSpeech _speech = null!;
    private PokemonDataGame _data = null!;

    // Every stat with every remainder: the 30 sentences of the game.
    public static IEnumerable<TestCaseData> EveryCharacteristic()
    {
        for (var stat = 0; stat < 6; stat++)
        {
            for (var remainder = 0; remainder < 5; remainder++)
            {
                var ivs = new int[6];
                ivs[stat] = 5 + remainder;
                yield return new TestCaseData(stat, ivs, stat, remainder).SetName($"Stat{stat}Remainder{remainder}");
            }
        }
    }

    [SetUp]
    public void StartTheTool()
    {
        var tool = ToolSession.WithNewFakes();
        _speech = tool.Speech;
        var frames = new GameFrames(tool.Memory, tool);
        var field = new FieldSystem(tool.Memory);
        var team = new TeamGame(tool.Memory, tool.Rom, frames, field, new TextBoxGame(tool.Memory, frames));
        _data = new PokemonDataGame(tool.Memory, tool.Rom, frames, field, team);
        team.Add("Turtwig", 5, "male", 17, 23);
        tool.Start();
    }

    // The personality points to the stat the game starts from (here the same number), and the highest IV is the stat.
    [TestCaseSource(nameof(EveryCharacteristic))]
    public void TheHighestIvIsTheStatAndItsRemainderTheSentence(int personality, int[] ivs, int stat, int remainder)
    {
        _data[0].Personality = (uint)personality;
        _data[0].Ivs = ivs;

        Assert.That(NotesOf(0), Does.Contain(PokemonDataGame.CharacteristicText(stat, remainder)));
    }

    // The personality picks where to start, and the first highest IV from there wins.
    [TestCase(0u, 0)]
    [TestCase(1u, 1)]
    [TestCase(4u, 4)]
    [TestCase(10u, 4)]
    public void EqualIvsGoToTheStatThePersonalityPointsTo(uint personality, int stat)
    {
        _data[0].Personality = personality;
        _data[0].Ivs = new[] { 10, 10, 10, 10, 10, 10 };

        Assert.That(NotesOf(0), Does.Contain(PokemonDataGame.CharacteristicText(stat, 0)));
    }

    [TestCase(0u, 0)]
    [TestCase(3u, 5)]
    [TestCase(5u, 5)]
    public void TheIvThatComesFirstFromTheStartWinsATie(uint personality, int stat)
    {
        _data[0].Personality = personality;
        _data[0].Ivs = new[] { 30, 0, 0, 0, 0, 30 };

        Assert.That(NotesOf(0), Does.Contain(PokemonDataGame.CharacteristicText(stat, 0)));
    }

    [Test]
    public void TheSearchWrapsAroundTheStats()
    {
        _data[0].Personality = 5;
        _data[0].Ivs = new[] { 20, 3, 3, 3, 3, 3 };

        Assert.That(NotesOf(0), Does.Contain(PokemonDataGame.CharacteristicText(0, 0)));
    }

    // Every way the game shuffles its blocks: B, with the IVs, and D, with the egg place, are found wherever they are.
    [Test]
    public void BlocksBAndDAreFoundInEveryOrderOfTheGame([Range(0, 23)] int order)
    {
        _data[0].Personality = (uint)order << 13;
        _data[0].Ivs = new[] { 0, 0, 0, 20, 0, 0 };
        _data[0].Fateful = true;
        _data[0].EggLocation = 321;

        Assert.That(NotesOf(0), Does.EndWith("Le gusta correr."));
    }

    [Test]
    public void ARealPokemonIsDecryptedAndItsCharacteristicHeard()
    {
        _data[0].Raw = Real;

        // Attack, 29: remainder 4.
        Assert.That(NotesOf(0), Does.Contain(PokemonDataGame.CharacteristicText(1, 4)));
    }

    [TestCase(8)]
    [TestCase(60)]
    [TestCase(135)]
    public void ARealPokemonWithAChangedByteDoesNotAddUp(int at)
    {
        _data[0].Raw = (byte[])Real.Clone();
        _data[0].Raw![at] ^= 0x10;

        Assert.That(NotesOf(0), Is.EqualTo(Unreadable));
    }

    private string NotesOf(int slot)
    {
        _data.Open(slot);
        _data.ChangePage(Pad.Right, NotesPage);
        return _speech.Said.Last().Text;
    }
}
