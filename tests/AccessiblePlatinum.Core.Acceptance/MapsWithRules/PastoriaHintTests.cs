using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What V may meet in the Pastoria Gym that its scenarios don't show (plan core/st-79, section 5).</summary>
public sealed class PastoriaHintTests
{
    private const int Trainer = 6;
    private const int Left = 9;
    private const int Top = 5;
    private const ushort Covered = 0x59;

    // One corridor to the orange button at 9,14, and a covered tile on the way to the Leader at 13,4.
    private static readonly string[] OneButton =
    {
        "####.####",
        "####.####",
        "####c####",
        "####.####",
        "####.####",
        "....@....",
        ".########",
        ".########",
        ".########",
        ".########",
    };

    // The same, and the green button at 17,9 as far off.
    private static readonly string[] TwoButtons =
    {
        "####.####",
        "####.####",
        "####c####",
        "####.####",
        "####.###.",
        "....@....",
        ".########",
        ".########",
        ".########",
        ".########",
    };

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private SaveData _save = null!;
    private DrawnMap _map = null!;
    private WalkingGame _walking = null!;

    [SetUp]
    public void SetUp()
    {
        _tool = ToolSession.WithNewFakes();
        var frames = new GameFrames(_tool.Memory, _tool);
        _save = new SaveData(_tool.Memory);
        _places = new PlacesGame(_tool.Memory, frames, new FieldSystem(_tool.Memory), _save);
        _map = new DrawnMap(_places, _tool.Rom);
        _walking = new WalkingGame(_places, _map, _tool.Pad, frames);
        _tool.Start();
    }

    [Test]
    public void NoHintFromTheStepOntoAButtonUntilTheWaterStops()
    {
        var gym = new PastoriaGymGame(_places, _save, _map, _walking);
        gym.Show(PastoriaGymGame.Middle, 3, 33);
        _tool.Pad.PlayerDirection = Heading.Down;
        _walking.WalkSteps(1);
        _tool.Pad.PlayerDirection = null;
        while ((_places.X, _places.Z) != (3, 34))
        {
            _walking.Frame();
        }

        Assert.That(_places.PlayerObject, Is.EqualTo((3, 34)));
        while (gym.Moving)
        {
            Assert.That(Hint(), Is.EqualTo(Es(MessageId.NotNow)));
            _walking.Frame();
        }

        _walking.Frames(2);
        Assert.That(Hint(), Is.EqualTo("Pista: Botón verde 2"));
    }

    [Test]
    public void TheStartMenuOnAButtonAlreadyPressedDoesntSilenceIt()
    {
        new PastoriaGymGame(_places, _save, _map, _walking).Show(PastoriaGymGame.Down, 3, 34);
        _places.Busy = true;

        Assert.That(Hint(), Is.EqualTo("Pista: Botón verde 2"));
    }

    [Test]
    public void ATrainerInTheOnlyCorridorLeavesNoHintUntilTheyMove()
    {
        ShowCorridor(OneButton, PastoriaGymGame.Middle, height: 32, covered: 24);
        var trainer = _places.AddObject(Trainer, Left, 12, facing: 1);

        Assert.That(Hint(), Is.EqualTo(Es(MessageId.NotNow)));

        _places.MoveObjectTo(trainer, Left + 1, 12);
        _walking.Frames(1);
        Assert.That(Hint(), Is.EqualTo("Pista: Botón naranja 2"));
    }

    // The walker goes over the crossing at 11,10, down the stairs and then under it, the only way to the blue button at
    // 3,6: marked as a tile, the crossing would be walked once.
    [TestCase(true, "Pista: Botón azul 1")]
    [TestCase(false, "Ahora no")]
    public void TheButtonBeyondALowerCorridorIsOnlyTheHintOfWhoCanGetUnder(bool stairs, string heard)
    {
        _save.SetMapFeatures(1, new byte[] { PastoriaGymGame.Middle });
        _places.PlayerHeight = 96;
        var heights = new LandBdhc().Flat(13, 4, 32)
            .Flat(9, 10, 96).Flat(10, 10, 96).Flat(11, 10, 96).Flat(12, 10, 96).Flat(13, 10, 80).Flat(13, 11, 64).Flat(13, 12, 48)
            .Flat(11, 10, 32).Flat(11, 11, 32).Flat(11, 12, 32).Flat(12, 12, 32)
            .Flat(11, 5, 32).Flat(12, 5, 24).Flat(13, 5, 32);
        for (var x = 3; x <= 11; x++)
        {
            heights.Flat(x, 6, 32);
        }

        for (var z = 7; z <= 9; z++)
        {
            heights.Flat(11, z, 32);
        }

        var rows = new[]
        {
            "########.c.",
            ".........##",
            "########.##",
            "########.##",
            "########.##",
            "######@....",
            stairs ? "########.#." : "########.##",
            "########...",
        };
        _map.Show(string.Join("\n", rows), PastoriaGymGame.Map, (6, 5), (9, 10),
            new Dictionary<char, ushort> { ['c'] = Covered }, ground: heights.After);

        Assert.That(Hint(), Is.EqualTo(heard));
    }

    [Test]
    public void OfTwoButtonsAsGoodTheHintIsAlwaysTheSame()
    {
        ShowCorridor(TwoButtons, PastoriaGymGame.Up, height: 64, covered: 56);

        Assert.That(Enumerable.Range(0, 3).Select(_ => Hint()), Is.All.EqualTo("Pista: Botón naranja 2"));
    }

    [Test]
    public void GHasAWayToTheButtonOfTheHint()
    {
        ShowTheGym();
        Assert.That(Hint(), Is.EqualTo("Pista: Botón naranja 1"));
        Select("Botón naranja 1");

        Assert.That(Press(Shortcut.Way), Is.Not.EqualTo(Es(MessageId.NoWay)));
    }

    [Test]
    public void VLeavesWhereGAndShiftGLead()
    {
        new PastoriaGymGame(_places, _save, _map, _walking).Show(PastoriaGymGame.Middle, 23, 22);
        Select("Botón verde 4");
        var way = Press(Shortcut.Way);
        Hint();

        Assert.That(Press(Shortcut.Way), Is.EqualTo(way));
        Assert.That(Press(Shortcut.Walk), Is.EqualTo("Caminando hasta Botón verde 4"));
    }

    [Test]
    public void TheFeaturesOfAnotherMapAreMemoryThatCantBeRead()
    {
        ShowTheGym();
        _save.SetMapFeatures(2, new byte[] { 1 });

        Assert.That(Hint(), Is.EqualTo(Es(MessageId.MemoryUnreadable)));
    }

    [Test]
    public void ObjectsThatCantBeReadAreSaidSo()
    {
        ShowTheGym();
        _places.SetObjectsReadable(false);

        Assert.That(Hint(), Is.EqualTo(Es(MessageId.MemoryUnreadable)));
    }

    [Test]
    public void ACartridgeThatCantBeReadIsSaidSo()
    {
        ShowTheGym();
        _tool.Rom.Readable = false;

        Assert.That(Hint(), Is.EqualTo(Es(MessageId.MemoryUnreadable)));
    }

    [Test]
    public void TheSameGymGivesTheSameHintWithOrWithoutTheLeader()
    {
        ShowTheGym();
        var without = Hint();
        _places.AddObject(Trainer, 13, 4, facing: 1);

        Assert.That(Hint(), Is.EqualTo(without).And.EqualTo("Pista: Botón naranja 1"));
    }

    [TestCase(MessageId.ButtonHint, "Hint: Green button 2")]
    [TestCase(MessageId.MaleLeaderInReach, "The way to the Leader is open")]
    public void TheWordingInEnglish(MessageId message, string expected) =>
        Assert.That(Messages.Text(message, "en", "Green button 2"), Is.EqualTo(expected));

    private void ShowTheGym() => new PastoriaGymGame(_places, _save, _map, _walking).Show(PastoriaGymGame.Middle, 13, 40);

    // Every tile drawn is flat at `height` but the covered one.
    private void ShowCorridor(IReadOnlyList<string> rows, byte water, int height, int covered)
    {
        _save.SetMapFeatures(1, new[] { water });
        _places.PlayerHeight = height;
        var heights = new LandBdhc().Flat(13, 4, height);
        var at = (Column: 0, Row: 0);
        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    continue;
                }

                heights.Flat(Left + column, Top + row, rows[row][column] == 'c' ? covered : height);
                if (rows[row][column] == '@')
                {
                    at = (column, row);
                }
            }
        }

        _map.Show(string.Join("\n", rows), PastoriaGymGame.Map, at, (Left + at.Column, Top + at.Row),
            new Dictionary<char, ushort> { ['c'] = Covered }, ground: heights.After);
    }

    private static string Es(MessageId message) => Messages.Text(message, "es");

    private string Hint() => Press(Shortcut.Hint);

    private void Select(string name)
    {
        for (var presses = 0; presses < 30 && !Press(Shortcut.NextPlace).StartsWith(name + ", ", StringComparison.Ordinal); presses++)
        {
        }
    }

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
