using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Whether the Veilstone Gym's Leader can already be reached and, when not, the hit to make next: null with no way.</summary>
internal readonly record struct NextHit(bool Open, BagHit? Hit);

/// <summary>
/// The first hit of a shortest way, counted in hits, to the Veilstone Gym's Leader (ST-74): breadth first over where the
/// bags stand, which tyres are left and which part of the floor the player can walk. The floor is one bit a tile, filled
/// by shifting rows: with sets of tiles, thousands of states would take seconds.
/// </summary>
internal static class VeilstoneWay
{
    // The gym is one land, so a tile is 10 bits.
    private const int Side = VeilstoneGym.Side;
    private const int TileBits = 10;

    // Nine bags, eleven stacks and a tile don't fit in one word of 64 bits: they are split so that both do.
    private const int BagsInFirst = 6;
    private const int MostBags = 9;
    private const int MostTyres = 11;

    /// <param name="floor">What can be walked to from the player's tile, through bags and tyres.</param>
    public static NextHit FirstHit(IReadOnlyCollection<Tile> floor, IReadOnlyCollection<Tile> bags,
        IReadOnlyCollection<Tile> tyres, Tile player)
    {
        var standingTyres = tyres.Where(Inside).ToArray();
        var standingBags = bags.Where(Inside).Select(Index).OrderBy(index => index).ToArray();
        if (!Inside(player) || standingBags.Length > MostBags || standingTyres.Length > MostTyres)
        {
            return new NextHit(false, null);
        }

        var ground = new uint[Side];
        foreach (var tile in floor.Where(Inside))
        {
            ground[tile.Z] |= 1u << tile.X;
        }

        var search = new Search(ground, standingTyres);
        return search.From(standingBags, (1u << standingTyres.Length) - 1, player);
    }

    private static bool Inside(Tile tile) => tile.X >= 0 && tile.X < Side && tile.Z >= 0 && tile.Z < Side;

    // From left to right and then from top to bottom: the order the bags are tried in, so ties always end alike.
    private static int Index(Tile tile) => (tile.X * Side) + tile.Z;

    private static Tile TileAt(int index) => new(index / Side, index % Side);

    private static bool Has(uint[] rows, Tile tile) => Inside(tile) && (rows[tile.Z] & (1u << tile.X)) != 0;

    private sealed record State(int[] Bags, uint Tyres, uint[] Part, BagHit? First);

    private sealed class Search
    {
        private readonly uint[] _ground;
        private readonly Tile[] _tyres;
        private readonly HashSet<(ulong, ulong)> _seen = new();
        private readonly Queue<State> _pending = new();

        public Search(uint[] ground, Tile[] tyres)
        {
            _ground = ground;
            _tyres = tyres;
        }

        public NextHit From(int[] bags, uint tyres, Tile player)
        {
            var start = new State(bags, tyres, PartOf(bags, tyres, player), null);
            if (ReachesTheLeader(start.Part))
            {
                return new NextHit(true, null);
            }

            Add(start);
            while (_pending.Count > 0)
            {
                var state = _pending.Dequeue();
                for (var bag = 0; bag < state.Bags.Length; bag++)
                {
                    foreach (var heading in Headings.All)
                    {
                        if (After(state, bag, heading) is not { } next)
                        {
                            continue;
                        }

                        if (ReachesTheLeader(next.Part))
                        {
                            return new NextHit(false, next.First);
                        }

                        Add(next);
                    }
                }
            }

            return new NextHit(false, null);
        }

        // Null when the player can't get behind the bag or the hit wouldn't move it.
        private State? After(State state, int bag, Heading heading)
        {
            var from = TileAt(state.Bags[bag]);
            var side = from.Step(heading.Opposite());
            if (!Has(state.Part, side))
            {
                return null;
            }

            var reach = VeilstoneGym.Reach(from, heading, tile => IsTyres(state.Tyres, tile));
            if (reach.Tiles == 0)
            {
                return null;
            }

            var to = from.Step(heading, reach.Tiles);
            var bags = (int[])state.Bags.Clone();
            bags[bag] = Index(to);
            System.Array.Sort(bags);

            var tyres = state.Tyres;
            if (reach.UpToTyres)
            {
                tyres &= ~(1u << System.Array.IndexOf(_tyres, to.Step(heading)));
            }

            return new State(bags, tyres, PartOf(bags, tyres, side), state.First ?? new BagHit(from, heading));
        }

        private bool IsTyres(uint left, Tile tile)
        {
            var found = System.Array.IndexOf(_tyres, tile);
            return found >= 0 && (left & (1u << found)) != 0;
        }

        private uint[] PartOf(int[] bags, uint tyres, Tile player)
        {
            var open = (uint[])_ground.Clone();
            foreach (var bag in bags)
            {
                var tile = TileAt(bag);
                open[tile.Z] &= ~(1u << tile.X);
            }

            for (var each = 0; each < _tyres.Length; each++)
            {
                if ((tyres & (1u << each)) != 0)
                {
                    open[_tyres[each].Z] &= ~(1u << _tyres[each].X);
                }
            }

            var part = new uint[Side];
            part[player.Z] = 1u << player.X;
            for (var grew = true; grew;)
            {
                grew = false;
                // Down and then up, so a part spreads the whole height in one pass.
                for (var z = 0; z < Side; z++)
                {
                    grew |= Grow(part, open, z);
                }

                for (var z = Side - 1; z >= 0; z--)
                {
                    grew |= Grow(part, open, z);
                }
            }

            return part;
        }

        private static bool Grow(uint[] part, uint[] open, int z)
        {
            var around = (part[z] << 1) | (part[z] >> 1) | (z > 0 ? part[z - 1] : 0) | (z < Side - 1 ? part[z + 1] : 0);
            var row = part[z] | (around & open[z]);
            if (row == part[z])
            {
                return false;
            }

            part[z] = row;
            return true;
        }

        private static bool ReachesTheLeader(uint[] part) =>
            Headings.All.Any(heading => Has(part, VeilstoneGym.Leader.Step(heading)));

        private void Add(State state)
        {
            ulong first = 0;
            ulong rest = state.Tyres;
            for (var bag = 0; bag < state.Bags.Length; bag++)
            {
                if (bag < BagsInFirst)
                {
                    first = (first << TileBits) | (uint)state.Bags[bag];
                }
                else
                {
                    rest = (rest << TileBits) | (uint)state.Bags[bag];
                }
            }

            rest = (rest << TileBits) | (uint)FirstTile(state.Part);
            if (_seen.Add((first, rest)))
            {
                _pending.Enqueue(state);
            }
        }

        // netstandard2.0 has no BitOperations.
        private static int FirstTile(uint[] part)
        {
            var z = 0;
            while (part[z] == 0)
            {
                z++;
            }

            var x = 0;
            while ((part[z] & (1u << x)) == 0)
            {
                x++;
            }

            return (z * Side) + x;
        }
    }
}
