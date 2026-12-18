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

    // Block A.
    private const int TrainerIdOffset = 0x04;

    // Block B.
    private const int IvsOffset = 0x10;
    private const int IvBits = 5;
    private const int IvMask = (1 << IvBits) - 1;
    private const int FatefulOffset = 0x18;
    private const int PlatinumEggPlaceOffset = 0x1C;
    private const int PlatinumMetPlaceOffset = 0x1E;

    // Block C.
    private const int OriginGameOffset = 0x17;

    // Block D.
    private const int TrainerNameOffset = 0x00;
    private const int TrainerNameCharacters = 8;
    private const int EggDateOffset = 0x10;
    private const int MetDateOffset = 0x13;
    private const int EggPlaceOffset = 0x16;
    private const int MetPlaceOffset = 0x18;
    private const int MetLevelOffset = 0x1C;
    private const int MetLevelMask = 0x7F;
    private const int TrainerGenderShift = 7;

    /// <summary>The place that stands for a Pokémon of an event: the game then reads the real place from block B (`pokemon.c`, `FATEFUL_ENCOUNTER_LOCATION`).</summary>
    private const int FatefulEncounterPlace = 3002;

    private const ushort NameTerminator = 0xFFFF;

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

    /// <summary>A Pokémon of an event: caught in the place the game keeps for it, not met by chance.</summary>
    public bool IsFateful => (_blockB[FatefulOffset] & 1) != 0;

    /// <summary>The place its egg was got at; 0 when it wasn't an egg.</summary>
    public int EggPlace => Place(EggPlaceOffset, PlatinumEggPlaceOffset);

    /// <summary>The place it was met at; for one that hatched, where it did.</summary>
    public int MetPlace => Place(MetPlaceOffset, PlatinumMetPlaceOffset);

    /// <summary>Whether the game shows a favourite flavour: a Pokémon of a special egg (fateful, with an egg place) has none.</summary>
    public bool HasFavouriteFlavour => !(IsFateful && EggPlace != 0);

    /// <summary>The ID of the trainer who got it, the whole 32 bits.</summary>
    public uint TrainerId => LittleEndian.UInt32(_blockA, TrainerIdOffset);

    public int TrainerGender => (_blockD[MetLevelOffset] >> TrainerGenderShift) & 1;

    /// <summary>The name of the trainer who got it, in the game's characters, without the terminator.</summary>
    public ushort[] TrainerName => Characters(_blockD, TrainerNameOffset);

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

    /// <summary>The game's own comparison (`DoesMonOTMatchPlayer`): the trainer's ID, gender and name are the player's.</summary>
    public bool IsPlayers(PlayerTrainer player) =>
        TrainerId == player.Id && TrainerGender == player.Gender && TrainerName.SequenceEqual(player.Name);

    public bool SameAs(PokemonBlocks other) =>
        Personality == other.Personality && _blockA.SequenceEqual(other._blockA) && _blockB.SequenceEqual(other._blockB)
        && _blockC.SequenceEqual(other._blockC) && _blockD.SequenceEqual(other._blockD);

    // The game keeps a place twice: block D's, which for an event holds a marker, and block B's own (`MON_DATA_EGG_LOCATION`).
    private int Place(int offset, int platinumOffset)
    {
        var place = LittleEndian.UInt16(_blockD, offset);
        var real = LittleEndian.UInt16(_blockB, platinumOffset);
        return place == FatefulEncounterPlace && real != 0 ? real : place;
    }

    private static ushort[] Characters(byte[] block, int offset) => Enumerable.Range(0, TrainerNameCharacters)
        .Select(at => LittleEndian.UInt16(block, offset + (2 * at)))
        .TakeWhile(character => character != NameTerminator)
        .ToArray();
}
