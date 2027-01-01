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

    // The blocks' layouts: pret/pokeplatinum, include/struct_defs/pokemon.h, `PokemonDataBlockA` to `PokemonDataBlockD`;
    // the places of block B, `EggLocation_PtHGSS` and `MetLocation_PtHGSS`. Traced in docs/implementation/pokemon-data-screen.md.

    // Block A.
    private const int TrainerIdOffset = 0x04;

    // Block B.
    private const int MovesOffset = 0x00;
    private const int MoveSlots = 4;
    private const int IvsOffset = 0x10;
    private const int EggBit = 30;
    private const int IvBits = 5;
    private const int IvMask = (1 << IvBits) - 1;
    private const int FatefulOffset = 0x18;
    private const int PlatinumEggLocationOffset = 0x1C;
    private const int PlatinumMetLocationOffset = 0x1E;

    // Block C.
    private const int NicknameOffset = 0x00;
    private const int NicknameCharacters = 11;
    private const int OriginGameOffset = 0x17;

    // Block D.
    private const int TrainerNameOffset = 0x00;
    private const int TrainerNameCharacters = 8;
    private const int EggDateOffset = 0x10;
    private const int MetDateOffset = 0x13;
    private const int EggLocationOffset = 0x16;
    private const int MetLocationOffset = 0x18;
    private const int MetLevelOffset = 0x1C;
    private const int MetLevelMask = 0x7F;
    private const int TrainerGenderShift = 7;


    private readonly byte[] _blockA;
    private readonly byte[] _blockB;
    private readonly byte[] _blockC;
    private readonly byte[] _blockD;

    public PokemonBlocks(uint personality, byte[] blockA, byte[] blockB, byte[] blockC, byte[] blockD)
    {
        Personality = personality;
        _blockA = blockA;
        _blockB = blockB;
        _blockC = blockC;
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

    public bool IsEgg => ((LittleEndian.UInt32(_blockB, IvsOffset) >> EggBit) & 1) != 0;

    /// <summary>Whether one of its four moves is this one.</summary>
    public bool Knows(int move) => Enumerable.Range(0, MoveSlots).Any(slot => LittleEndian.UInt16(_blockB, MovesOffset + (2 * slot)) == move);

    /// <summary>A Pokémon of an event: caught in the place the game keeps for it, not met by chance.</summary>
    public bool IsFateful => (_blockB[FatefulOffset] & 1) != 0;

    /// <summary>The place its egg was got at; 0 when it wasn't an egg.</summary>
    public int EggLocation => Location(EggLocationOffset, PlatinumEggLocationOffset);

    /// <summary>The place it was met at; for one that hatched, where it did.</summary>
    public int MetLocation => Location(MetLocationOffset, PlatinumMetLocationOffset);

    /// <summary>Whether the game shows a favourite flavour: a Pokémon of a special egg (fateful, with an egg place) has none.</summary>
    public bool HasFavouriteFlavour => !(IsFateful && EggLocation != 0);

    /// <summary>The ID of the trainer who got it, the whole 32 bits.</summary>
    public uint TrainerId => LittleEndian.UInt32(_blockA, TrainerIdOffset);

    public int TrainerGender => (_blockD[MetLevelOffset] >> TrainerGenderShift) & 1;

    /// <summary>The name of the trainer who got it, in the game's characters, without the terminator.</summary>
    public ushort[] TrainerName => GameString.Name(_blockD, TrainerNameOffset, TrainerNameCharacters);

    /// <summary>Its name, the species' or the one the player gave it, in the game's characters, without the terminator.</summary>
    public ushort[] Nickname => GameString.Name(_blockC, NicknameOffset, NicknameCharacters);

    /// <summary>The game it came from, as the game numbers them (12 is Platinum).</summary>
    public int OriginGame => _blockC[OriginGameOffset];

    public int MetLevel => _blockD[MetLevelOffset] & MetLevelMask;

    /// <summary>The year it was met, from 2000.</summary>
    public int MetYear => _blockD[MetDateOffset];

    public int MetMonth => _blockD[MetDateOffset + 1];

    public int MetDay => _blockD[MetDateOffset + 2];

    public int EggYear => _blockD[EggDateOffset];

    public int EggMonth => _blockD[EggDateOffset + 1];

    public int EggDay => _blockD[EggDateOffset + 2];

    public bool SameAs(PokemonBlocks other) =>
        Personality == other.Personality && _blockA.SequenceEqual(other._blockA) && _blockB.SequenceEqual(other._blockB)
        && _blockC.SequenceEqual(other._blockC) && _blockD.SequenceEqual(other._blockD);

    // The game keeps a place twice: block D's, which for an event holds a marker, and block B's own (`MON_DATA_EGG_LOCATION`).
    private int Location(int offset, int platinumOffset)
    {
        var place = LittleEndian.UInt16(_blockD, offset);
        var real = LittleEndian.UInt16(_blockB, platinumOffset);
        return place == MetLocations.FatefulMarker && real != 0 ? real : place;
    }
}
