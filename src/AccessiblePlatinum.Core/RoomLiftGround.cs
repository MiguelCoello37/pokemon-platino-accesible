using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The ground of a room of Iron Island's cave with a lift (ST-92): the terrain's, but no step changes the height by as
/// much as a collision (pret/pokeplatinum, commit 79f40c4: src/terrain_collision_manager.c), and stepping on the lift
/// takes the walker to the other part (docs/implementation/iron-island-lifts.md).
/// </summary>
internal sealed class RoomLiftGround : IGround
{
    private readonly Terrain _terrain;
    private readonly RoomLift _room;
    private readonly uint _bits;

    public RoomLiftGround(Terrain terrain, RoomLift room, uint bits)
    {
        _terrain = terrain;
        _room = room;
        _bits = bits;
    }

    public bool Unreadable => _terrain.Unreadable;

    // In the middle of a ride the character's height is between the parts: the bit already says where it leaves them.
    public Spot Start(Tile tile, bool onBridge, int height)
    {
        var end = _room.Lift.EndOf(_bits);
        return At(tile, tile == end.Tile ? end.Height : Nearest(tile, height, _bits) ?? height, _bits);
    }

    public Spot? Step(Spot from, Heading heading)
    {
        if (_terrain.Step(from, heading) is not { } step
            || Nearest(step.Tile, from.Height, from.Lifts) is not { } height
            || Math.Abs(height - from.Height) >= Terrain.TooHigh)
        {
            return null;
        }

        if (step.Tile != _room.Lift.A.Tile)
        {
            return At(step.Tile, height, from.Lifts);
        }

        // The game keeps the lift in the player's part: one left in the other has no ride to give.
        return height == _room.Lift.EndOf(from.Lifts).Height
            ? At(step.Tile, _room.Lift.OtherEnd(from.Lifts).Height, _room.Lift.Moved(from.Lifts))
            : null;
    }

    public Spot? Jump(Spot from, Heading heading) => null;

    public bool AtGoalsLevel(Spot spot) => true;

    // A tile with no height may be the wall the way ends at.
    public bool CanEnd(Spot from, Heading heading) =>
        _terrain.CanEnd(from, heading)
        && (Nearest(from.Tile.Step(heading), from.Height, from.Lifts) is not { } height
            || Math.Abs(height - from.Height) < Terrain.TooHigh);

    // Of the tile's own heights and, on the plate of a lift that is up, the high part's, the nearest to the walker's.
    private int? Nearest(Tile tile, int walker, uint bits)
    {
        var heights = _terrain.HeightsAt(tile);
        if (_room.Covers(tile) && _room.Lift.EndOf(bits) == _room.Lift.B)
        {
            heights = heights.Append(_room.Lift.B.Height).ToList();
        }

        return heights.OrderBy(each => Math.Abs(each - walker)).Cast<int?>().FirstOrDefault();
    }

    private static Spot At(Tile tile, int height, uint lifts) => new(tile, false, height, Lifts: lifts);
}
