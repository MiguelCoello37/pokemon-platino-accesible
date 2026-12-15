using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The decrypted data blocks of a team Pokémon (docs/implementation/pokemon-data-screen.md), named as the game names
/// them, A to D. Only what the pages read has a name.
/// </summary>
internal sealed class PokemonBlocks
{
    public const int Length = 32;
    public const int StatCount = 6;

    // Block B.
    private const int IvsOffset = 0x10;
    private const int IvBits = 5;
    private const int IvMask = (1 << IvBits) - 1;
    private const int FatefulOffset = 0x18;

    // Block D.
    private const int EggPlaceOffset = 0x16;

    private readonly byte[] _blockB;
    private readonly byte[] _blockD;

    public PokemonBlocks(uint personality, byte[] blockB, byte[] blockD)
    {
        Personality = personality;
        _blockB = blockB;
        _blockD = blockD;
    }

    public uint Personality { get; }

    /// <summary>The six IVs, 0 to 31, in the order HP, Attack, Defense, Speed, Special Attack, Special Defense.</summary>
    public int[] Ivs
    {
        get
        {
            var all = LittleEndian.UInt32(_blockB, IvsOffset);
            var ivs = new int[StatCount];
            for (var stat = 0; stat < StatCount; stat++)
            {
                ivs[stat] = (int)(all >> (IvBits * stat)) & IvMask;
            }

            return ivs;
        }
    }

    /// <summary>A Pokémon of an event: caught in the place the game keeps for it, not met by chance.</summary>
    public bool IsFateful => (_blockB[FatefulOffset] & 1) != 0;

    /// <summary>The place its egg was got at; 0 when it wasn't an egg.</summary>
    public int EggPlace => LittleEndian.UInt16(_blockD, EggPlaceOffset);

    /// <summary>Whether the game shows a favourite flavour: a Pokémon of a special egg (fateful, with an egg place) has none.</summary>
    public bool HasFavouriteFlavour => !(IsFateful && EggPlace != 0);

    public bool SameAs(PokemonBlocks other) =>
        Personality == other.Personality && _blockB.SequenceEqual(other._blockB) && _blockD.SequenceEqual(other._blockD);
}
