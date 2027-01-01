using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The things to interact with of the view's map that are bg events or behaviours of its tiles: the events from RAM and
/// the behaviours from the ROM's land data (plan core/st-40, section 2; core/st-82). They never move, so the list is
/// read once per map and kept until `Forget`, which makes their numbers fixed and spares a scan of the ROM on every
/// press and every step of a walk. A thing with an object on every tile is left out of that read: A takes the object.
/// </summary>
internal sealed class ExaminedOfMap
{
    private readonly IRom _rom;
    private readonly int _landDataFile;
    private IReadOnlyList<ExaminedThing>? _things;

    public ExaminedOfMap(IRom rom, int landDataFile)
    {
        _rom = rom;
        _landDataFile = landDataFile;
    }

    /// <summary>The map is another one: the next read looks again.</summary>
    public void Forget() => _things = null;

    /// <summary>Null when the bg events, the matrix, the land or the map objects can't be read.</summary>
    public IReadOnlyList<ExaminedThing>? Read(OverworldView view)
    {
        if (_things is null)
        {
            if (view.ReadBgEvents() is not { } events
                || Terrain.Of(view, _rom, _landDataFile, new LandCells()) is not { } terrain
                || terrain.TilesOf(view.Map, FurnishingKinds.Behaviours) is not { } found)
            {
                return null;
            }

            _things = ExaminedBlocks.Of(SidesOf(view.Map, events, found));
        }

        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        var covered = new HashSet<Tile>(objects
            .Where(each => each.InUse && !each.Hidden && each.Map == view.Map && each.LocalId != MapObjects.PlayerLocalId)
            .Select(each => each.Tile));
        return _things.Where(thing => !thing.Tiles.All(covered.Contains)).ToList();
    }

    // Each tile of a thing, with what it is, the sides it is examined from and its row, when an event of a row is there.
    // A is tried on the bg event of the tile first, then on its behaviour: a bg event that is no thing takes its sides
    // away, a thing's adds its own; hidden items are left out (they aren't seen, and counting them would tell which
    // trash can hides one).
    private static Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides, int? Row)> SidesOf(
        uint map, IReadOnlyList<BgEvent> events, IReadOnlyList<(Tile Tile, int Behaviour)> found)
    {
        var tiles = new Dictionary<Tile, (MessageId Name, HashSet<Heading> Sides, int? Row)>();
        foreach (var (tile, behaviour) in found)
        {
            if (FurnishingKinds.Of(behaviour) is { } kind)
            {
                tiles[tile] = (kind.Name, new HashSet<Heading>(kind.Sides), null);
            }
        }

        var shown = events
            .Where(each => each.Type != BgEvent.HiddenItem && !ExaminedEvents.IsSentAway(map, each.Tile))
            .Select(each => (Event: each, Thing: ThingOf(map, each.Index)))
            .ToList();
        foreach (var (each, thing) in shown)
        {
            if (thing is null && tiles.TryGetValue(each.Tile, out var there))
            {
                there.Sides.ExceptWith(each.Sides);
            }
        }

        foreach (var (each, thing) in shown)
        {
            if (thing is var (name, row))
            {
                tiles[each.Tile] = tiles.TryGetValue(each.Tile, out var there) && there.Name == name
                    ? (name, new HashSet<Heading>(there.Sides.Concat(each.Sides)), row)
                    : (name, new HashSet<Heading>(each.Sides), row);
            }
        }

        return tiles.Where(each => each.Value.Sides.Count > 0).ToDictionary(each => each.Key, each => each.Value);
    }

    private static (MessageId Name, int? Row)? ThingOf(uint map, int index) =>
        FurnishingEvents.NameOf(map, index) is { } name ? (name, null)
        : ExaminedEvents.Of(map, index) is { } thing ? (thing.Name, thing.Row)
        : null;
}
