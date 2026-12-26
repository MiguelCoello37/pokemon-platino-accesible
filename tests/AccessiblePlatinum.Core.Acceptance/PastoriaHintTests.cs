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

    [TestCase(32, "Pista: Botón naranja 2")]
    [TestCase(96, "Ahora no")]
    public void TheButtonBeyondALowerCorridorIsntTheHintOfWhoWalksOverIt(int height, string heard)
    {
        ShowCorridor(OneButton, PastoriaGymGame.Middle, height: 32, covered: 24, walker: height,
            over: new[] { (Left, 10), (Left, 11), (Left, 12) });

        Assert.That(Hint(), Is.EqualTo(heard));
    }

    [Test]
    public void OfTwoButtonsAsGoodTheHintIsAlwaysTheSame()
    {
        ShowCorridor(TwoButtons, PastoriaGymGame.Up, height: 64, covered: 56);

        Assert.That(Enumerable.Range(0, 3).Select(_ => Hint()), Is.All.EqualTo("Pista: Botón naranja 2"));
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

    // Every tile drawn is flat at `height` but the covered one, and `over` has a second floor, 64 above.
    private void ShowCorridor(IReadOnlyList<string> rows, byte water, int height, int covered, int? walker = null,
        IReadOnlyCollection<(int X, int Z)>? over = null)
    {
        _save.SetMapFeatures(1, new[] { water });
        _places.PlayerHeight = walker ?? height;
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

                var tile = (X: Left + column, Z: Top + row);
                heights.Flat(tile.X, tile.Z, rows[row][column] == 'c' ? covered : height);
                if (over?.Contains(tile) == true)
                {
                    heights.Flat(tile.X, tile.Z, height + 64);
                }

                if (rows[row][column] == '@')
                {
                    at = (column, row);
                }
            }
        }

        // With a crossing the player stands on the corridor's end instead, where both floors are.
        var stands = over is null ? (X: Left + at.Column, Z: Top + at.Row) : (X: Left, Z: 10);
        _map.Show(string.Join("\n", rows), PastoriaGymGame.Map, at, (Left + at.Column, Top + at.Row),
            new Dictionary<char, ushort> { ['c'] = Covered }, standing: stands, ground: heights.After);
    }

    private static string Es(MessageId message) => Messages.Text(message, "es");

    private string Hint()
    {
        _tool.Press(Shortcut.Hint, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
