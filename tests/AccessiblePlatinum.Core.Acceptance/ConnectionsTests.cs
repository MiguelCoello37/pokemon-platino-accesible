using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The table of the connections, over every access of the outdoors (plan core/st-25, section 5).</summary>
public sealed class ConnectionsTests
{
    // Two of Stark Mountain's accesses to Route 227 are ledges, jumped down: there is no way back up.
    private static readonly (int FirstX, int LastX)[] StarkMountainLedges = { (746, 750), (756, 761) };

    private static (uint Map, Access Access)[] EveryAccess() =>
        Connections.MapsWithAccesses.SelectMany(map => Connections.Of(map).Select(access => (map, access))).ToArray();

    [Test]
    public void TheOutdoorsHave128Accesses() => Assert.That(EveryAccess(), Has.Length.EqualTo(128));

    // An access that ran backwards would have no tiles to walk to.
    [Test]
    public void EachAccessIsARowOrAColumnFromItsFirstTile()
    {
        var wrong = EveryAccess()
            .Where(each => (each.Access.First.X != each.Access.Last.X && each.Access.First.Z != each.Access.Last.Z)
                || each.Access.First.X > each.Access.Last.X
                || each.Access.First.Z > each.Access.Last.Z)
            .Select(each => $"{each.Map} to {each.Access.Destination} at {each.Access.First}")
            .ToList();
        Assert.That(wrong, Is.Empty);
    }

    [Test]
    public void EachMapsAccessesToOneMapAreInOrderWithAGapBetweenThem()
    {
        var wrong = Connections.MapsWithAccesses
            .SelectMany(map => Connections.Of(map).GroupBy(access => access.Destination)
                .SelectMany(same => same.Zip(same.Skip(1), (first, second) => (map, first, second))))
            .Where(pair => !InOrder(pair.first, pair.second) || Touch(pair.first, pair.second))
            .Select(pair => $"{pair.map} to {pair.first.Destination} at {pair.second.First}")
            .ToList();
        Assert.That(wrong, Is.Empty);
    }

    [Test]
    public void EachAccessHasItsWayBackOneTileAway()
    {
        var oneWay = EveryAccess()
            .Where(each => !IsStarkMountainLedge(each.Map, each.Access))
            .Where(each => !Connections.Of(each.Access.Destination).Any(back => back.Destination == each.Map && AreOpposite(each.Access, back)))
            .Select(each => $"{each.Map} to {each.Access.Destination} at {each.Access.First}")
            .ToList();
        Assert.That(oneWay, Is.Empty);
    }

    [Test]
    public void EveryMapAConnectionLeadsToHasAName()
    {
        var unnamed = EveryAccess().Where(each => ConnectionNames.Of(each.Access.Destination) is null).Select(each => each.Access.Destination).Distinct();
        Assert.That(unnamed, Is.Empty);
    }

    private static bool InOrder(Access first, Access second) =>
        second.First.X > first.First.X || (second.First.X == first.First.X && second.First.Z > first.First.Z);

    private static bool Touch(Access first, Access second) =>
        first.Tiles.Any(one => second.Tiles.Any(other => one.StepsFrom(other) <= 1));

    // The same line, one tile across: the tiles a step enters on each side of the edge.
    private static bool AreOpposite(Access access, Access back) =>
        access.Tiles.Count == back.Tiles.Count
        && access.Tiles.Zip(back.Tiles, (one, other) => one.StepsFrom(other)).All(steps => steps == 1);

    private static bool IsStarkMountainLedge(uint map, Access access) =>
        map == OutdoorMaps.StarkMountainOutside && StarkMountainLedges.Contains((access.First.X, access.Last.X));
}
