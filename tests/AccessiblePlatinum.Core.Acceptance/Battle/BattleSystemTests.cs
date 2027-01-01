using System;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The fakes of a battle write one battle, in any order: the Pokémon, the touch screen and the menus (ST-33, criterion 1).</summary>
public sealed class BattleSystemTests
{
    private ToolSession _tool = null!;
    private BattleSystem _system = null!;
    private BattlePokemonGame _pokemon = null!;
    private ActionsMenuGame _menu = null!;
    private MovesMenuGame _moves = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        var frames = new GameFrames(memory, _tool);
        _system = new BattleSystem(memory);
        _pokemon = new BattlePokemonGame(memory, _system);
        var subscreen = new BattleSubscreenGame(memory, new TextBoxGame(memory, frames), frames, _system);
        _menu = new ActionsMenuGame(_tool.Rom, subscreen, _system, frames);
        _moves = new MovesMenuGame(memory, _tool.Rom, subscreen, _system, frames);
        _menu.SetWord("top", "Pelea");
        _tool.Start();
        _tool.Speech.EndSpeech();
    }

    [Test]
    public void AMenuOpensOnTheBattleThatHasItsPokemon()
    {
        StartTrainerBattle();
        _menu.Appear("top", keepPage: false);

        Assert.That(_tool.Speech.Said.Last().Text, Is.EqualTo("Pelea"));
        Assert.That(PressOpposingPokemon(), Is.EqualTo("Brasa, nivel 5, macho, 100 por ciento"));
    }

    [Test]
    public void TheBattlesPokemonComeOutOnTheBattleThatHasItsMenu()
    {
        _menu.Appear("top", keepPage: false);
        StartTrainerBattle();

        Assert.That(PressOpposingPokemon(), Is.EqualTo("Brasa, nivel 5, macho, 100 por ciento"));
        Assert.That(ReadByte(_system.SubscreenAddress + 0x68B), Is.EqualTo(ActionsMenuNumber));
        Assert.That(ReadUInt32(_system.SubscreenAddress), Is.EqualTo(_system.Address));
    }

    [Test]
    public void TheMovesMenuOpensOnTheBattleThatHasItsPokemon()
    {
        StartTrainerBattle();
        _moves.SetSlot(0, "Placaje", "normal", 35, 35);
        _moves.Appear(option: 0, keepPage: false);

        Assert.That(ReadByte(_system.SubscreenAddress + 0x68B), Is.EqualTo(MovesMenuNumber));
        Assert.That(PressOpposingPokemon(), Is.EqualTo("Brasa, nivel 5, macho, 100 por ciento"));
    }

    [Test]
    public void ASafariBattlesTypeSurvivesAMenuOpening()
    {
        _pokemon.Start(BattlePokemonGame.Kind.Safari, new[] { Brasa });
        _menu.Appear("top", keepPage: false);

        Assert.That(ReadUInt32(_system.Address + 0x2C) & BattleSystem.Safari, Is.EqualTo(BattleSystem.Safari));
    }

    [Test]
    public void TheSafariZonesWordsSurviveAPokemonStart()
    {
        _menu.ShowInstead("top", "Bola");
        StartTrainerBattle();

        Assert.That(ReadUInt32(_system.Address + 0x2C) & BattleSystem.Safari, Is.EqualTo(BattleSystem.Safari));
    }

    private const byte ActionsMenuNumber = 3;
    private const byte MovesMenuNumber = 11;

    private static BattlePokemonGame.Shown Brasa => new("Brasa", 5, "male", BattlePokemonGame.BarPixels, "none");

    private void StartTrainerBattle() => _pokemon.Start(BattlePokemonGame.Kind.Trainer, new[] { Brasa });

    private string PressOpposingPokemon()
    {
        _tool.Press(Shortcut.OpposingPokemon, held: false);
        return _tool.Speech.Said.Last().Text;
    }

    private byte ReadByte(uint address)
    {
        var bytes = new byte[1];
        Assert.That(_tool.Memory.TryReadBytes(address, bytes), Is.True);
        return bytes[0];
    }

    private uint ReadUInt32(uint address)
    {
        var bytes = new byte[4];
        Assert.That(_tool.Memory.TryReadBytes(address, bytes), Is.True);
        return BitConverter.ToUInt32(bytes);
    }
}
