using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground of the Canalave Gym (ST-91): its floors' own walls, which are all the game asks there, the people of each
/// floor, and its lifts, each where the way so far has left it (pret/pokeplatinum, commit 79f40c4:
/// src/terrain_collision_manager.c; docs/implementation/canalave-gym.md).
/// </summary>
internal sealed class CanalaveGround : IGround
{
    private readonly Terrain _terrain;
    private readonly GymFloors _floors;
    private readonly HashSet<FloorTile> _standing;
    private readonly int _goalHeight;

    /// <param name="standing">Where the people stand: their tile and their floor's height.</param>
    public CanalaveGround(Terrain terrain, GymFloors floors, IEnumerable<FloorTile> standing, int goalHeight)
    {
        _terrain = terrain;
        _floors = floors;
        _standing = new HashSet<FloorTile>(standing);
        _goalHeight = goalHeight;
    }

    public bool Unreadable => _terrain.Unreadable;

    // Between two floors, or over a wall, a lift is carrying the player: its bit already says where it leaves them.
    public Spot Start(Tile tile, bool onBridge, int height)
    {
        var place = new FloorTile(tile, height);
        var carrying = _floors.IsWall(place) ? _floors.Lifts.LiftOver(place) : null;
        return At(carrying is { } lift ? lift.EndOf(_floors.Lifts.Bits) : place, _floors.Lifts.Bits);
    }

    public Spot? Step(Spot from, Heading heading)
    {
        var next = new FloorTile(from.Tile.Step(heading), from.Height);
        if (_floors.IsWall(next) || _standing.Contains(next))
        {
            return null;
        }

        return _floors.Lifts.LiftAt(next, from.Lifts) is { } lift
            ? At(lift.OtherEnd(from.Lifts), lift.Moved(from.Lifts))
            : At(next, from.Lifts);
    }

    public Spot? Jump(Spot from, Heading heading) => null;

    public bool AtGoalsLevel(Spot spot) => spot.Height == _goalHeight;

    public bool CanEnd(Spot from, Heading heading) => AtGoalsLevel(from);

    private static Spot At(FloorTile place, uint lifts) => new(place.Tile, false, place.Height, Lifts: lifts);
}
