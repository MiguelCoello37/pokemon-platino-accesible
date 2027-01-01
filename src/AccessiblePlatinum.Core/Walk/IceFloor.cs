using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A floor with ice as one search needs it, and the rule of a push over it (docs/implementation/snowpoint-gym.md). Built once,
/// its tiles numbered, so that the many pushes of a search ask nothing of the terrain (plan core/st-97, section 4).
/// </summary>
internal sealed class IceFloor
{
    /// <summary>The number of the tile the floor was built from.</summary>
    public const int Start = 0;

    private const int None = -1;
    private const int TopSpeed = 3;

    // A state keeps what is broken in 32 bits: any other stays shut.
    private const int MostBreakable = 32;

    private static readonly int[] Backwards = Headings.All.Select(each => (int)each.Opposite()).ToArray();

    private readonly List<Tile> _tiles = new();
    private readonly List<int[]> _next = new();
    private readonly List<int[]> _slopes = new();
    private readonly List<bool> _ice = new();
    private readonly List<uint> _breakable = new();

    /// <summary>The floor that can be reached from a tile; `shut` are the tiles nobody steps on, those of `breakable` aside.</summary>
    public IceFloor(Terrain terrain, Tile start, IEnumerable<Tile> shut, IEnumerable<Tile> breakable)
    {
        var bits = breakable.Distinct().Take(MostBreakable).Select((tile, at) => (Tile: tile, Bit: 1u << at)).ToDictionary(each => each.Tile, each => each.Bit);
        var closed = new HashSet<Tile>(shut.Where(tile => !bits.ContainsKey(tile)));
        var numbers = new Dictionary<Tile, int>();

        int NumberOf(Tile tile)
        {
            if (!numbers.TryGetValue(tile, out var number))
            {
                numbers[tile] = number = _tiles.Count;
                _tiles.Add(tile);
            }

            return number;
        }

        NumberOf(start);
        for (var at = 0; at < _tiles.Count; at++)
        {
            var tile = _tiles[at];
            var ice = terrain.IsIce(tile);
            _ice.Add(ice);
            _breakable.Add(bits.TryGetValue(tile, out var bit) ? bit : 0);
            _slopes.Add(Headings.All.Select(heading => ice ? terrain.SlopeTowards(tile, heading) : 0).ToArray());
            _next.Add(Headings.All
                .Select(heading => terrain.Step(new Spot(tile, OnBridge: false), heading) is { } to && !closed.Contains(to.Tile) ? NumberOf(to.Tile) : None)
                .ToArray());
        }
    }

    /// <summary>The floor's tiles, each at its number.</summary>
    public IReadOnlyList<Tile> Tiles => _tiles;

    /// <summary>
    /// Where a push leaves the character at rest, and how many tiles they go over, those back included; null when they don't
    /// move.
    /// </summary>
    public IcePush? Push(IceState from, Heading heading)
    {
        var ahead = (int)heading;
        var (at, broken) = (from.Tile, from.Broken);
        if (!IsOpen(at, ahead, broken))
        {
            return null;
        }

        at = _next[at][ahead];
        var tiles = 1;
        var speed = 0;
        while (_ice[at])
        {
            if (speed > 0 && _next[at][ahead] is var struck && struck != None)
            {
                broken |= _breakable[struck];
            }

            var slope = _slopes[at][ahead];
            var open = IsOpen(at, ahead, broken);
            if (!open && slope <= 0)
            {
                break;
            }

            speed = System.Math.Min(TopSpeed, speed - slope);
            if (!open || speed < 0)
            {
                if (IsOpen(at, Backwards[ahead], broken))
                {
                    at = _next[at][Backwards[ahead]];
                    tiles++;
                }

                break;
            }

            at = _next[at][ahead];
            tiles++;
        }

        return new IcePush(new IceState(at, broken), tiles);
    }

    private bool IsOpen(int tile, int heading, uint broken) =>
        _next[tile][heading] is var next && next != None && (_breakable[next] & ~broken) == 0;
}

/// <summary>The character at rest: the tile's number in its floor, and a bit for each object broken.</summary>
internal readonly record struct IceState(int Tile, uint Broken)
{
    // Spreads the bits of what is broken over the whole hash (Knuth's multiplicative one).
    private const uint Spread = 2654435761;

    // A search asks for these a hundred thousand times, and those a record writes take several times longer.
    public bool Equals(IceState other) => Tile == other.Tile && Broken == other.Broken;

    public override int GetHashCode() => unchecked((int)(Broken * Spread)) ^ Tile;
}

internal readonly record struct IcePush(IceState To, int Tiles);
