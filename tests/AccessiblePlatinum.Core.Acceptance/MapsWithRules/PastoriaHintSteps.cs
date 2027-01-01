using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Following the hints of the Pastoria Gym (tests/features/pastoria-gym.feature).</summary>
[Binding]
public sealed class PastoriaHintSteps : IHintFollower
{
    private const int MostFrames = 2000;
    private const int SettlingFrames = 20;

    private static readonly Dictionary<string, int> Colours = new()
    {
        ["naranja"] = PastoriaGymGame.Down,
        ["verde"] = PastoriaGymGame.Middle,
        ["azul"] = PastoriaGymGame.Up,
    };

    private readonly PastoriaGymGame _gym;
    private readonly PlacesGame _places;
    private readonly WalkingGame _walking;
    private readonly ToolSession _tool;
    private int _buttons;

    public PastoriaHintSteps(PastoriaGymGame gym, PlacesGame places, WalkingGame walking, ToolSession tool)
    {
        _gym = gym;
        _places = places;
        _walking = walking;
        _tool = tool;
    }

    public string Open => "El camino al líder está abierto";

    public void Follow(string heard)
    {
        var hint = Regex.Match(heard, "^Pista: Botón (naranja|verde|azul) (\\d+)$");
        Assert.That(hint.Success, Is.True, $"not a hint: {heard}");
        var colour = Colours[hint.Groups[1].Value];
        var button = PastoriaGymGame.Buttons.Where(each => each.Colour == colour)
            .OrderBy(each => each.X).ThenBy(each => each.Z)
            .ElementAt(int.Parse(hint.Groups[2].Value) - 1);

        var (side, height) = SideOf((button.X, button.Z), heard);
        _places.PlayerObject = side;
        _places.MoveLocation(side.X, side.Z);
        _places.PlayerHeight = height;
        _walking.Frame();
        StepOnto(side, (button.X, button.Z));
        _buttons++;
    }

    [Then("the player has stepped on {int} buttons")]
    public void ThenThePlayerHasSteppedOn(int buttons) => Assert.That(_buttons, Is.EqualTo(buttons));

    // A fill of the suite's own over its floor, not the core's, that steps on no button that would move the water.
    private ((int X, int Z) Tile, int Height) SideOf((int X, int Z) button, string heard)
    {
        var moving = PastoriaGymGame.Buttons.Where(each => each.Colour != _gym.Water).Select(each => (each.X, each.Z)).ToHashSet();
        var start = (Tile: _places.PlayerObject, Height: _places.PlayerHeight);
        var seen = new HashSet<((int X, int Z) Tile, int Height)> { start };
        var pending = new Queue<((int X, int Z) Tile, int Height)>(seen);
        while (pending.Count > 0)
        {
            var (tile, height) = pending.Dequeue();
            var (x, z) = tile;
            foreach (var next in new[] { (X: x - 1, Z: z), (X: x + 1, Z: z), (X: x, Z: z - 1), (X: x, Z: z + 1) })
            {
                if (!_gym.CanStep(tile, next, height))
                {
                    continue;
                }

                if (next == button)
                {
                    return (tile, height);
                }

                var there = (Tile: next, Height: _gym.HeightFor(next.X, next.Z, height));
                if (!moving.Contains(next) && seen.Add(there))
                {
                    pending.Enqueue(there);
                }
            }
        }

        Assert.Fail($"the player can't walk to the button to follow: {heard}");
        return start;
    }

    private void StepOnto((int X, int Z) side, (int X, int Z) button)
    {
        var heading = side.X < button.X ? Heading.Right
            : side.X > button.X ? Heading.Left
            : side.Z < button.Z ? Heading.Down : Heading.Up;
        var taken = _walking.Steps.Count;
        _places.PlayerFacing = heading.ToFacing();
        _tool.Pad.PlayerDirection = heading;
        for (var frame = 0; _walking.Steps.Count == taken; frame++)
        {
            Assert.That(frame, Is.LessThan(SettlingFrames), $"the character can't step {heading} from {side}");
            _walking.Frame();
        }

        _tool.Pad.PlayerDirection = null;
        _walking.Frames(SettlingFrames);
        for (var frame = 0; _gym.Moving; frame++)
        {
            Assert.That(frame, Is.LessThan(MostFrames), "the water doesn't stop");
            _walking.Frame();
        }

        _walking.Frames(SettlingFrames);
    }
}
