using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The walk on the bike (plan core/st-65, section 5): where it ends, tile by tile, in both gears.</summary>
public sealed partial class WalkTests
{
    // What the way leaves open past each of its ends: as far as a bike let go at full speed rolls, so nothing but the
    // brake stops it there.
    private const int OpenBeyond = 2;

    [Test]
    public void OnTheBikeAConnectionIsEnteredWithoutGoingPastTheWay(
        [Values("1 up", "2 up", "3 up", "4 up", "5 up", "5 up, 1 left", "5 up, 2 left", "5 up, 3 left", "5 up, 2 left, 1 down", "5 up, 2 left, 2 up", "1 up, 2 left, 1 up")] string way,
        [Values] bool fast)
    {
        var steps = StepsOf(way);
        ShowTheWayToAConnection(steps);
        Ride(fast);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_walking.Steps, Is.EqualTo(steps));
        Assert.That(_places.PlayerObject, Is.EqualTo(_map.TileOf('C')));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    // How many of the first 4 distances to the end, from 1 step, the bike is let go at.
    [TestCase(0, 0)]
    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 2)]
    public void InTheFastGearTheBikeIsLetGoWhenItsSpeedNeedsIt(int speed, int letGoAt)
    {
        for (var steps = 1; steps <= 4; steps++)
        {
            Assert.That(HeldOnTheWayUp(steps, speed, fast: true), Is.EqualTo(steps <= letGoAt ? null : Heading.Up), $"{steps} steps left");
            Assert.That(HeldOnTheWayUp(steps, speed, fast: false), Is.EqualTo(Heading.Up), $"{steps} steps left, in the slow gear");
        }
    }

    [Test]
    public void OnTheBikeAThingRoundACornerIsFacedFromRest([Values] bool fast)
    {
        // An appliance spot of Rotom's room on floor, examined from below, with floor past the corner.
        _map.Show("#######.##\n@.........", 571, (0, 1), (165, 860));
        _places.SetBgEvents(new[] { new GameBgEvent(172, 859, 0, 0) });
        Ride(fast);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_walking.Steps, Is.EqualTo(Enumerable.Repeat(Heading.Right, 7)));
        Assert.That(_places.PlayerFacing, Is.EqualTo(0), "the character looks up, at the spot");
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void OnTheBikeTheGearIsThePlayers([Values] bool fast)
    {
        Show("D\n.\n.\n.\n@");
        Ride(fast);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(_tool.Pad.BPresses, Is.Zero);
        Assert.That(_places.FastGear, Is.EqualTo(fast));
    }

    [Test]
    public void OnFootTheWalkHoldsB()
    {
        Show("D\n.\n.\n.\n@");

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_tool.Pad.BPresses, Is.EqualTo(1));
    }

    [TestCase(true, false, 6, TestName = "In the fast gear a direction stops the walk and the bike rolls on 2 tiles")]
    [TestCase(true, true, 6, TestName = "In the fast gear Shift+G stops the walk and the bike rolls on 2 tiles")]
    [TestCase(false, false, 4, TestName = "In the slow gear a direction stops the bike at once")]
    [TestCase(false, true, 4, TestName = "In the slow gear Shift+G stops the bike at once")]
    public void StoppingTheRide(bool fast, bool withShiftG, int steps)
    {
        Show("D\n.\n.\n.\n.\n.\n.\n.\n.\n.\n@");
        Ride(fast);

        PressShiftG();
        _walking.WalkSteps(4);
        if (withShiftG)
        {
            PressShiftG();
        }
        else
        {
            _tool.Pad.PlayerDirection = Heading.Left;
            _walking.Frames(3);
            _tool.Pad.PlayerDirection = null;
        }

        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo("Parado"));
        Assert.That(_walking.Steps, Is.EqualTo(Enumerable.Repeat(Heading.Up, steps)));
    }

    [Test]
    public void OnCyclingRoadTheRideGoesUpWithoutLettingGo([Values] bool fast)
    {
        ShowTheWayToAConnection(StepsOf("6 up"));
        Ride(fast);
        _places.OnCyclingRoad = true;

        PressShiftG();
        _walking.Frame();
        for (var frame = 0; _tool.Pad.Holding; frame++)
        {
            Assert.That(frame, Is.LessThan(200), "the ride doesn't end");
            Assert.That(_tool.Pad.Wanted, Is.EqualTo(Heading.Up), $"what the walk holds at frame {frame}");
            _walking.Frame();
        }

        Assert.That(_walking.Steps, Is.EqualTo(Enumerable.Repeat(Heading.Up, 6)));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
        _walking.WalkToTheEnd();
        Assert.That(_walking.Steps.Last(), Is.EqualTo(Heading.Down), "the game takes the bike down the slope");
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void TheRideJumpsALedge([Values] bool fast)
    {
        Show("@\n.\n.\n.\nv\n.\n.\nD");
        Ride(fast);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
    }

    [Test]
    public void TheRideDoesNotRollOverALedgePastItsEnd()
    {
        ShowAtTheConnection("@\n.\n.\n.\nC\nv\n.");
        Ride(fast: true);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.PlayerObject, Is.EqualTo(_map.TileOf('C')));
    }

    [Test]
    public void TheRideStartsSurfingAndGoesOnOnFoot([Values] bool fast)
    {
        CanSurf("D\n.\n~\n~\n.\n.\n.\n.\n@");
        Ride(fast);

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_shore.Started, Is.EqualTo(1));
        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void ABikeThatCantBeReadIsSaidAndEndsTheWalk()
    {
        Show("D\n.\n.\n@");
        Ride(fast: true);
        _places.GearReadable = false;

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(Heard.Last(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
        Assert.That(_walking.Steps, Is.Empty);
        Assert.That(_tool.Pad.Holding, Is.False);
    }

    // What the walk holds in a frame at that speed, with the bike where it is.
    private Heading? HeldOnTheWayUp(int steps, int speed, bool fast)
    {
        ShowTheWayToAConnection(StepsOf($"{steps} up"));
        Ride(fast);
        _places.BikeSpeed = speed;
        PressShiftG();
        _places.StandAt(_places.X, _places.Z);
        Assert.That(_tool.Pad.Holding, Is.True, "the walk is under way");
        var held = _tool.Pad.Wanted;
        PressShiftG();
        return held;
    }

    private void Ride(bool fast)
    {
        _places.AvatarState = RiddenBike.Riding;
        _places.FastGear = fast;
    }

    private static List<Heading> StepsOf(string way) => way.Split(", ")
        .Select(stretch => stretch.Split(' '))
        .SelectMany(stretch => Enumerable.Repeat(Enum.Parse<Heading>(stretch[1], ignoreCase: true), int.Parse(stretch[0])))
        .ToList();

    // The way from the player to a connection, walled but for the floor past each of its stretches.
    private void ShowTheWayToAConnection(IReadOnlyList<Heading> steps)
    {
        var drawn = new Dictionary<(int X, int Z), char>();
        var at = (X: 0, Z: 0);
        for (var step = 0; step < steps.Count; step++)
        {
            drawn[at] = '.';
            at = WalkingGame.Next(at.X, at.Z, steps[step]);
            if (step == steps.Count - 1 || steps[step + 1] != steps[step])
            {
                var beyond = at;
                for (var tile = 0; tile < OpenBeyond; tile++)
                {
                    beyond = WalkingGame.Next(beyond.X, beyond.Z, steps[step]);
                    drawn.TryAdd(beyond, '.');
                }
            }
        }

        drawn[(0, 0)] = '@';
        drawn[at] = 'C';
        var (left, right) = (drawn.Keys.Min(tile => tile.X), drawn.Keys.Max(tile => tile.X));
        var (top, bottom) = (drawn.Keys.Min(tile => tile.Z), drawn.Keys.Max(tile => tile.Z));
        ShowAtTheConnection(string.Join('\n', Enumerable.Range(top, bottom - top + 1).Select(z =>
            string.Concat(Enumerable.Range(left, right - left + 1).Select(x => drawn.GetValueOrDefault((x, z), '#'))))));
    }

    // Snowpoint City's access is one tile, so the floor beside it is no other end.
    private void ShowAtTheConnection(string drawing)
    {
        var rows = drawing.Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('C'));
        _map.Show(drawing, GameDoors.Maps["SNOWPOINT_CITY"].Number, (rows[row].IndexOf('C'), row), (351, 238));
    }
}
