using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Where a hit sends a punching bag: how many tiles, none when it doesn't move, and whether a stack of tyres is what stops it.</summary>
internal readonly record struct BagReach(int Tiles, bool UpToTyres);

/// <summary>A hit under way: the tile the bag was on and the way it was hit.</summary>
internal readonly record struct BagHit(Tile Bag, Heading Heading);

/// <summary>
/// The puzzle of the Veilstone Gym (ST-73): the punching bags that hang from rails and the stacks of tyres in the way.
/// The facts are the decompilation's (pret/pokeplatinum, commit 79f40c4: src/overlay008/gym_features.c); what the
/// Spanish Platinum was traced to do is in docs/implementation/veilstone-gym.md.
/// </summary>
internal sealed class VeilstoneGym : IMapWithStanding
{
    public const uint Map = 133;

    /// <summary>The Leader's tile (events.json of the gym). Her object isn't read: she is away for a part of the game.</summary>
    public static readonly Tile Leader = new(12, 4);

    // VEILSTONE_GYM_OBJECT_LOCALID, of every bag and stack; the word the map keeps with each is 1 for a bag.
    private const int ObjectLocalId = 253;
    private const int BagData = 1;

    // The gym is one land of 32 by 32 tiles.
    public const int Side = 32;

    // Above every local id, a byte: what a bag or a stack is remembered by comes from the tile the game put it on.
    private const int FirstId = 0x100;

    // VeilstoneGym_BagAnimation: the direction, as a map object's facing, and the tile of the bag hit.
    private const int HitDataLength = 0x14;
    private const int HitDirectionOffset = 0x08;
    private const int HitXOffset = 0x0C;
    private const int HitZOffset = 0x10;

    // sVeilstoneTileBehaviors, by tile: 1 no bag can be there, 3 a bag doesn't leave it sideways, 4 a bag stops on
    // it, 5 a bag doesn't leave it to the left.
    private const char NoRail = '1';
    private const char NotSideways = '3';
    private const char Stop = '4';
    private const char NotLeft = '5';

    private static readonly string[] Rails =
    {
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111000400000000001111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11101111100004004001111111111111",
        "11101111111111111111111011111111",
        "11135000111111111111011011111111",
        "11130111111111111111011011111111",
        "11100000111111111111011011111111",
        "11110111111111111111011011111111",
        "11110111111111111111301011111111",
        "11100000011111111111301011111111",
        "11100111011111111111101011111111",
        "11100111011111111111101011111111",
        "11100000011111111111141011111111",
        "11110111111111111111101011111111",
        "11110111111111111111101011111111",
        "11111111111111111111101011111111",
        "11111111111111111111101011111111",
        "11111111111111111111111011111111",
        "11111111111111100000111011111111",
        "11111111111111111111111011111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
        "11111111111111111111111111111111",
    };

    public bool Has(uint map) => map == Map;

    /// <summary>What is in the way on any map and, although the game marks them hidden, the bags and stacks of tyres.</summary>
    public IEnumerable<MapObjectRecord> InTheWay(IReadOnlyList<MapObjectRecord> objects) =>
        MapObjects.Standing(objects).Concat(objects.Where(each => Stands(each) && each.Solid && each.Hidden));

    /// <summary>Whether an object is one of the gym's bags or stacks of tyres, which the game draws although it marks them hidden.</summary>
    public static bool Stands(MapObjectRecord each) => each.InUse && each.Map == Map && each.LocalId == ObjectLocalId;

    public static bool IsBag(MapObjectRecord each) => Stands(each) && each.Data == BagData;

    private static bool IsTyres(MapObjectRecord each) => Stands(each) && each.Data != BagData;

    public static HashSet<Tile> TyresOf(IReadOnlyList<MapObjectRecord> objects) =>
        new(objects.Where(IsTyres).Select(each => each.Tile));

    public static VisitThing Thing(MapObjectRecord each) => new(
        IsBag(each) ? MessageId.PunchingBag : MessageId.Tyres,
        FirstId + (each.Initial.Z * Side) + each.Initial.X,
        each.Initial);

    /// <summary>A bag's or a stack's name with the number it has on this visit.</summary>
    public static string Named(MapObjectRecord each, VisitNumbers numbers, string language)
    {
        var thing = Thing(each);
        return NumberedThing.Named(thing.Name, numbers.Of(thing), language);
    }

    /// <summary>Numbers what hasn't been numbered yet on this visit, all at once so the order is the gym's.</summary>
    public static void Number(IReadOnlyList<MapObjectRecord> objects, VisitNumbers numbers) =>
        numbers.Remember(objects.Where(Stands).Select(Thing));

    public static bool MovesItsBag(BagHit hit, ICollection<Tile> tyres) => Reach(hit.Bag, hit.Heading, tyres).Tiles > 0;

    /// <summary>The game's rule (VeilstoneGym_CalculateDistanceBagWillTravel).</summary>
    public static BagReach Reach(Tile bag, Heading heading, ICollection<Tile> tyres) => Reach(bag, heading, tyres.Contains);

    /// <summary>The same rule with the tyres asked tile by tile, so a search doesn't build a set for each state.</summary>
    public static BagReach Reach(Tile bag, Heading heading, System.Func<Tile, bool> isTyres)
    {
        var tiles = 0;
        var at = bag;
        while (Goes(at, heading, isTyres))
        {
            at = at.Step(heading);
            tiles++;
            if (Rail(at) == Stop)
            {
                break;
            }
        }

        return new BagReach(tiles, tiles > 0 && isTyres(at.Step(heading)));
    }

    /// <summary>The bags and tyres of the view's map, none elsewhere; null when the map objects can't be read.</summary>
    public static IReadOnlyList<IPointOfInterest>? ObstaclesOf(OverworldView view, VisitNumbers numbers)
    {
        if (view.Map != Map)
        {
            return System.Array.Empty<IPointOfInterest>();
        }

        if (view.ReadMapObjects() is not { } objects)
        {
            return null;
        }

        Number(objects, numbers);
        var tyres = TyresOf(objects);
        return objects.Where(Stands).Select(each => PointOf(each, numbers, tyres)).ToList();
    }

    /// <summary>
    /// The hit under way: the overworld's task whose data are the way the player faces and the tile in front of them
    /// (plan core/st-73, D3); null with none. False when the memory can't be read.
    /// </summary>
    public static bool TryReadHit(OverworldView view, out BagHit? hit)
    {
        hit = null;
        if (view.Map != Map)
        {
            return true;
        }

        if (!view.TryReadTaskData(HitDataLength, out var data))
        {
            return false;
        }

        if (data is null)
        {
            return true;
        }

        if (view.ReadMapObjects() is not { } objects || MapObjects.Player(objects) is not { } player)
        {
            return false;
        }

        if (LittleEndian.UInt32(data, HitDirectionOffset) != (uint)player.Facing)
        {
            return true;
        }

        var tile = new Tile((int)LittleEndian.UInt32(data, HitXOffset), (int)LittleEndian.UInt32(data, HitZOffset));
        foreach (var heading in Headings.All)
        {
            if (heading.Facing() == player.Facing && view.Player.Step(heading) == tile)
            {
                hit = new BagHit(tile, heading);
            }
        }

        return true;
    }

    private static IPointOfInterest PointOf(MapObjectRecord each, VisitNumbers numbers, ICollection<Tile> tyres)
    {
        var thing = Thing(each);
        var obstacle = new NumberedThing(new PointKey(PointKind.Obstacle, thing.Id), thing.Name, numbers.Of(thing), each.Tile);
        if (!IsBag(each))
        {
            return obstacle;
        }

        var moves = Headings.All
            .Select(heading => (heading, Reach: Reach(each.Tile, heading, tyres)))
            .Where(move => move.Reach.Tiles > 0)
            .ToList();
        return new PunchingBag(obstacle, moves);
    }

    private static bool Goes(Tile from, Heading heading, System.Func<Tile, bool> isTyres)
    {
        var rail = Rail(from);
        var next = from.Step(heading);
        return !(rail == NotSideways && heading is Heading.Left or Heading.Right)
            && !(rail == NotLeft && heading == Heading.Left)
            && Rail(next) != NoRail
            && !isTyres(next);
    }

    private static char Rail(Tile tile) =>
        tile.Z >= 0 && tile.Z < Rails.Length && tile.X >= 0 && tile.X < Rails[tile.Z].Length ? Rails[tile.Z][tile.X] : NoRail;
}
