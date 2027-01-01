using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>A button that would move the water, and the spot it is stepped on at.</summary>
internal readonly record struct ButtonStep(GymButton Button, Spot At);

/// <summary>What can be walked without moving the water: whether the Leader is in reach, and the buttons to step on.</summary>
internal readonly record struct PoolPart(bool LeaderInReach, IReadOnlyList<ButtonStep> Steps);

/// <summary>The floor of the Pastoria Gym at any level of its water, as the people stand now.</summary>
internal sealed class PoolFloor
{
    private readonly Func<WaterLevel, IGround> _groundAt;
    private readonly IReadOnlyList<GymButton> _buttons;
    private readonly Tile _leader;
    private readonly HashSet<Tile> _shut;
    private readonly Tile _player;
    private readonly bool _onBridge;
    private readonly int _height;

    /// <param name="shut">The tiles nobody steps on: people, doors and accesses.</param>
    public PoolFloor(Func<WaterLevel, IGround> groundAt, IReadOnlyList<GymButton> buttons, Tile leader,
        IReadOnlyCollection<Tile> shut, Tile player, bool onBridge, int height)
    {
        _groundAt = groundAt;
        _buttons = buttons;
        _leader = leader;
        _shut = new HashSet<Tile>(shut) { leader };
        _player = player;
        _onBridge = onBridge;
        _height = height;
    }

    /// <summary>True once something of the floor couldn't be read.</summary>
    public bool Unreadable { get; private set; }

    public Spot Player(WaterLevel level) => _groundAt(level).Start(_player, _onBridge, _height);

    /// <summary>The part of the floor walked from a spot with the water at a level.</summary>
    public PoolPart PartFrom(Spot spot, WaterLevel level)
    {
        var ground = _groundAt(level);
        // A new level leaves the character where they stand, at the height they have.
        var start = ground.Start(spot.Tile, spot.OnBridge, spot.Height);
        var moving = new HashSet<Tile>(PastoriaGym.ButtonsThatMove(level));
        var stepped = new Dictionary<Tile, Spot>();
        var walked = FloorWalk.From(ground, start, _shut, next =>
        {
            if (!moving.Contains(next.Tile))
            {
                return true;
            }

            if (!stepped.ContainsKey(next.Tile))
            {
                stepped.Add(next.Tile, next);
            }

            return false;
        });
        var leaderInReach = walked.Any(from => Headings.All.Any(heading =>
            from.Tile.Step(heading) == _leader && ground.CanEnd(from, heading)));

        Unreadable |= ground.Unreadable;
        // In the order of the buttons, so that of two ways as short the same one is always found.
        var steps = _buttons.Where(each => stepped.ContainsKey(each.Tile))
            .Select(each => new ButtonStep(each, stepped[each.Tile]))
            .ToList();
        return new PoolPart(leaderInReach, steps);
    }
}
