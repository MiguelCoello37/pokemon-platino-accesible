using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of the punching bags and tyres (tests/features/veilstone-gym.feature).</summary>
[Binding]
public sealed class VeilstoneGymSteps
{
    // Where the game puts them on coming in (docs/implementation/veilstone-gym.md).
    internal static readonly (int X, int Z)[] Bags =
        { (3, 10), (4, 22), (8, 7), (8, 20), (15, 26), (16, 10), (20, 17), (21, 24), (23, 11) };

    internal static readonly (int X, int Z)[] Tyres =
        { (3, 21), (8, 10), (8, 12), (8, 14), (12, 7), (12, 10), (19, 10), (20, 11), (20, 26), (22, 7), (23, 28) };

    private const int EntranceX = 14;
    private const int EntranceZ = 26;
    private const int MostHits = 30;
    private const string LeaderInReach = "El camino a la líder está abierto";

    // Real tiles whose rail goes as each scenario says (plan core/st-73, section 5).
    private static readonly Dictionary<string, Rail> Rails = new()
    {
        ["4 tiles right, up to a stack of tyres"] = new((15, 26), new[] { (Heading.Right, 4) }, new[] { (20, 26) }),
        ["4 tiles right"] = new((15, 26), new[] { (Heading.Right, 4) }, Array.Empty<(int, int)>()),
        ["4 tiles left"] = new((19, 26), new[] { (Heading.Left, 4) }, Array.Empty<(int, int)>()),
        ["3 tiles down and 5 tiles left"] = new((8, 17), new[] { (Heading.Down, 3), (Heading.Left, 5) }, Array.Empty<(int, int)>()),
        ["2 tiles up, up to a stack of tyres, and 1 right"] =
            new((3, 19), new[] { (Heading.Up, 2), (Heading.Right, 1) }, new[] { (3, 16), (3, 20) }),
        ["nowhere"] = new((8, 7), Array.Empty<(Heading, int)>(), new[] { (9, 7) }),
        ["3 tiles up"] = new((8, 20), new[] { (Heading.Up, 3) }, Array.Empty<(int, int)>()),
    };

    private readonly VeilstoneGymGame _gym;
    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _drawn;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;
    private int _stepsLeft;
    private bool _clear;
    private (int X, int Z) _bag;
    private int _hits;

    public VeilstoneGymSteps(VeilstoneGymGame gym, PlacesGame places, PlacesSteps placesSteps, DrawnMap drawn, WalkingGame walking, ToolSession tool)
    {
        _gym = gym;
        _places = places;
        _placesSteps = placesSteps;
        _drawn = drawn;
        _walking = walking;
        _tool = tool;
    }

    [Given("the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance")]
    public void GivenTheGymOnComingIn()
    {
        ShowTheGym(EntranceX, EntranceZ);
        _bag = (15, 26);
    }

    [Given(@"^the player is in the Veilstone Gym half cleared, at (\d+),(\d+)$")]
    public void GivenTheGymHalfCleared(int x, int z)
    {
        ShowTheGym(x, z);
        _gym.MoveBag((3, 10), 3, 14);
        _gym.MoveBag((16, 10), 9, 10);
        _gym.MoveBag((21, 24), 21, 16);
        foreach (var (tyresX, tyresZ) in new[] { (8, 10), (8, 14), (12, 10), (19, 10), (20, 11), (20, 26) })
        {
            _gym.KnockDown(tyresX, tyresZ);
        }

        _walking.Frame();
    }

    [Given("since then nothing has changed")]
    public void GivenNothingHasChanged()
    {
    }

    [Given(@"^since then (the (?:bag|tyres) .+)$")]
    public void GivenSinceThen(string changes)
    {
        foreach (Match bag in Regex.Matches(changes, @"the bag from (\d+,\d+) is at (\d+,\d+)"))
        {
            var (x, z) = TileOf(bag.Groups[2].Value);
            _gym.MoveBag(TileOf(bag.Groups[1].Value), x, z);
        }

        foreach (Match gone in Regex.Matches(changes, @"the tyres at ((?:\d+,\d+(?:, | and )?)+) are gone"))
        {
            foreach (Match tyres in Regex.Matches(gone.Groups[1].Value, @"\d+,\d+"))
            {
                var (x, z) = TileOf(tyres.Value);
                _gym.KnockDown(x, z);
            }
        }

        _walking.Frame();
    }

    [Given("the player is on a map that isn't the Veilstone Gym")]
    public void GivenAnotherMap() => _places.Show(GameDoors.Maps["LAKE_VERITY"].Number, Array.Empty<GameDoor>(), 46, 40);

    [Given("the player has pressed V")]
    [When("the player presses V")]
    public void WhenThePlayerPressesV() => _placesSteps.Press("V", held: false);

    [When("the player follows each hint until the way to the Leader is open")]
    public void WhenThePlayerFollowsEachHint()
    {
        var ways = new Dictionary<string, Heading>
        {
            ["arriba"] = Heading.Up,
            ["abajo"] = Heading.Down,
            ["la izquierda"] = Heading.Left,
            ["la derecha"] = Heading.Right,
        };
        var numbered = Bags.OrderBy(each => each.X).ThenBy(each => each.Z).ToList();
        for (WhenThePlayerPressesV(); Heard != LeaderInReach; WhenThePlayerPressesV())
        {
            var hint = Regex.Match(Heard, "^Pista: Saco de boxeo (\\d+), golpéalo hacia (.+)$");
            Assert.That(hint.Success, Is.True, $"not a hint: {Heard}");
            Assert.That(_hits, Is.LessThan(MostHits), "the hints don't open the way");
            var heading = ways[hint.Groups[2].Value];
            var (x, z) = _gym.BagTile(numbered[int.Parse(hint.Groups[1].Value) - 1]);
            var side = heading switch
            {
                Heading.Up => (X: x, Z: z + 1),
                Heading.Down => (X: x, Z: z - 1),
                Heading.Left => (X: x + 1, Z: z),
                _ => (X: x - 1, Z: z),
            };
            Assert.That(CanWalkTo(side), Is.True, $"the player can't walk to {side} to follow: {Heard}");
            _places.PlayerObject = side;
            _places.MoveLocation(side.X, side.Z);
            _places.PlayerFacing = heading.ToFacing();
            Hit(heading);
            WhenTheBagStops();
            _hits++;
        }
    }

    [Then("the player has hit a bag {int} times")]
    public void ThenThePlayerHasHit(int times) => Assert.That(_hits, Is.EqualTo(times));

    [Given(@"^the player is in the Veilstone Gym, (\d+) steps? left of a punching bag, the only one((?:, with nothing in between)?)$")]
    public void GivenLeftOfABag(int steps, string nothing)
    {
        _stepsLeft = steps;
        _clear = nothing.Length > 0;
    }

    [Given(@"^the bag's rail lets it go (.+)$")]
    public void GivenTheRail(string which)
    {
        var rail = Rails[which];
        _bag = rail.Bag;
        var player = (X: _bag.X - _stepsLeft, Z: _bag.Z);
        if (_clear)
        {
            var row = "@" + new string('.', _stepsLeft - 1) + "S";
            _drawn.Show(row, VeilstoneGymGame.Map, (0, 0), player, new Dictionary<char, ushort> { ['S'] = 0 });
        }
        else
        {
            _gym.Show(player.X, player.Z);
        }

        _gym.AddBag(_bag.X, _bag.Z);
        foreach (var (x, z) in rail.Tyres)
        {
            _gym.AddTyres(x, z);
        }

        foreach (var (heading, tiles) in rail.Reach)
        {
            _gym.Sends(_bag, heading, tiles);
        }
    }

    [Given(@"^the player is in the Veilstone Gym, on this floor, where S is a (punching bag|stack of tyres):$")]
    public void GivenOnThisFloor(string what, string drawing)
    {
        var rows = drawing.Replace("\r", string.Empty).Split('\n');
        var row = Array.FindIndex(rows, each => each.Contains('@'));
        var at = (rows[row].IndexOf('@'), row);
        _drawn.Show(drawing, VeilstoneGymGame.Map, at, (EntranceX, EntranceZ), new Dictionary<char, ushort> { ['S'] = 0 });
        var stands = Array.FindIndex(rows, each => each.Contains('S'));
        var (x, z) = (EntranceX - at.Item1 + rows[stands].IndexOf('S'), EntranceZ - row + stands);
        if (what == "punching bag")
        {
            _gym.AddBag(x, z);
        }
        else
        {
            _gym.AddTyres(x, z);
        }
    }

    [Given(@"^the player has selected the (punching bag|tyres) at (\d+),(\d+)$")]
    public void GivenThePlayerHasSelectedOne(string what, int x, int z)
    {
        // Numbered from left to right and then from top to bottom, each name on its own.
        var alike = what == "tyres" ? Tyres : Bags;
        var number = alike.OrderBy(each => each.X).ThenBy(each => each.Z).ToList().IndexOf((x, z)) + 1;
        Select($"{(what == "tyres" ? "Neumáticos" : "Saco de boxeo")} {number}, ");
    }

    [Given("the player has selected the bag")]
    public void GivenThePlayerHasSelectedTheBag() => Select("Saco de boxeo, ");

    [Given("the player has selected the door")]
    public void GivenThePlayerHasSelectedTheDoor() => Select("Puerta, ");

    [When(@"^the player hits the bag by walking (right|up)$")]
    public void WhenThePlayerHitsTheBag(string way) => Hit(way == "up" ? Heading.Up : Heading.Right);

    private void Hit(Heading heading)
    {
        _tool.Pad.PlayerDirection = heading;
        for (var frame = 0; !_gym.Hitting; frame++)
        {
            Assert.That(frame, Is.LessThan(60), "the bag isn't hit");
            _walking.Frame();
        }

        _tool.Pad.PlayerDirection = null;
        _walking.Frame();
    }

    [When("the bag stops")]
    public void WhenTheBagStops()
    {
        while (_gym.Hitting)
        {
            _walking.Frame();
        }

        _walking.Frames(3);
    }

    [Then("the bag is still where it was")]
    public void ThenTheBagIsWhereItWas()
    {
        _walking.Frames(300);
        Assert.That(_gym.BagTile(_bag), Is.EqualTo(_bag));
    }

    private string Heard => _tool.Speech.Said.Count == 0 ? string.Empty : _tool.Speech.Said.Last().Text;

    private static (int X, int Z) TileOf(string written)
    {
        var parts = written.Split(',');
        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private void ShowTheGym(int x, int z)
    {
        _gym.Show(x, z);
        _drawn.Show(VeilstoneGymFloor.WithThePlayerAt(x, z), VeilstoneGymGame.Map, (x, z), (x, z));
        foreach (var (bagX, bagZ) in Bags)
        {
            _gym.AddBag(bagX, bagZ);
        }

        foreach (var (tyresX, tyresZ) in Tyres)
        {
            _gym.AddTyres(tyresX, tyresZ);
        }

        _gym.SendsByTheRails();
    }

    // A fill of the suite's own over its floor, not the core's.
    private bool CanWalkTo((int X, int Z) target)
    {
        var seen = new HashSet<(int X, int Z)> { _places.PlayerObject };
        var pending = new Queue<(int X, int Z)>(seen);
        while (pending.Count > 0)
        {
            var (x, z) = pending.Dequeue();
            foreach (var next in new[] { (X: x - 1, Z: z), (X: x + 1, Z: z), (X: x, Z: z - 1), (X: x, Z: z + 1) })
            {
                if (VeilstoneGymFloor.IsFloor(next.X, next.Z) && !_gym.Occupied(next.X, next.Z) && seen.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }

        return seen.Contains(target);
    }

    private void Select(string start)
    {
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < 30 && !_tool.Speech.Said.Last().Text.StartsWith(start, StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(start), "the point the player selected");
    }

    private sealed record Rail((int X, int Z) Bag, (Heading Heading, int Tiles)[] Reach, (int X, int Z)[] Tyres);
}
