using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The game being played as the overworld keeps it in memory, a `SaveData`
/// (pret/pokeplatinum, commit 79f40c4: include/savedata.h, src/savedata.c,
/// include/savedata_misc.h): only what the places' names, whether the player can use a
/// move outside battle and the Bag's Poffins need. The layout is the
/// decompilation's; a trace of the Spanish Platinum found it as it says (plan
/// core/st-19, section 1).
/// </summary>
internal sealed class SavedGame
{
    /// <summary>How many Poffins the saved game has room for.</summary>
    public const int PoffinSlots = 100;

    // SaveData: its body, and the table of where the body keeps each page: the id, the size and the
    // place (4 bytes each), 16 bytes each.
    private const uint BodyOffset = 0x14;
    private const uint PageTableOffset = 0x20024;
    private const uint PageInfoSize = 0x10;
    private const int PageLocationOffset = 0x08;

    // The pages of the player (PlayerSave) and of the rest (MiscSaveBlock), by their number; in them, the
    // player's gender (1 byte, 1 a girl) and the rival's name, of up to 8 characters ended by 0xFFFF.
    private const uint PlayerPage = 1;
    private const uint TeamPage = 2;
    private const uint FlagsPage = 4;

    // The player's badges, a bit each (TrainerInfo.badgeMask); the team's count of Pokémon; and the flags, a bit each,
    // after the variables of the variables and flags (include/trainer_info.h, include/party.h, include/vars_flags.h).
    private const uint BadgesOffset = 0x1E;
    private const uint TeamCountOffset = 4;
    private const uint FlagsOffset = 0x240;
    private const int BitsPerByte = 8;
    private const int TeamSize = 6;
    private const uint MiscPage = 10;

    // The page of the Poffins: 100 slots of 8 bytes whose first byte is the kind, 30 in an empty slot, not 0
    // (include/poffin.h; plan core/st-86, section 1).
    private const uint PoffinPage = 16;
    private const int PoffinLength = 8;
    private const byte NoPoffin = 30;
    private const uint GenderOffset = 0x1C;
    private const byte Girl = 1;
    private const uint RivalNameOffset = 0x724;
    private const int RivalNameLength = 8;
    private const ushort EndOfName = 0xFFFF;

    // The misc page's persisted map features: the id of the map's features (4 bytes) and their buffer (32 bytes),
    // right before the rival's name (include/savedata_misc.h, include/persisted_map_features.h).
    private const uint MapFeaturesOffset = 0x700;
    private const int MapFeaturesIdLength = 4;
    private const int MapFeaturesBufferLength = 32;

    private readonly IMemory _memory;
    private readonly uint _address;

    public SavedGame(IMemory memory, uint address)
    {
        _memory = memory;
        _address = address;
    }

    /// <summary>The name the player gave their rival, in the game's characters; null when it can't be read.</summary>
    public ushort[]? ReadRivalName()
    {
        var bytes = new byte[RivalNameLength * 2];
        if (Page(MiscPage) is not { } page || !_memory.TryReadBytes(page + RivalNameOffset, bytes))
        {
            return null;
        }

        var name = new List<ushort>();
        for (var i = 0; i < RivalNameLength && LittleEndian.UInt16(bytes, 2 * i) != EndOfName; i++)
        {
            name.Add(LittleEndian.UInt16(bytes, 2 * i));
        }

        return name.ToArray();
    }

    /// <summary>The id of the map features the saved game keeps and their buffer; null when it can't be read.</summary>
    public (uint Id, byte[] Buffer)? ReadMapFeatures()
    {
        var bytes = new byte[MapFeaturesIdLength + MapFeaturesBufferLength];
        if (Page(MiscPage) is not { } page || !_memory.TryReadBytes(page + MapFeaturesOffset, bytes))
        {
            return null;
        }

        return (LittleEndian.UInt32(bytes, 0), bytes.Skip(MapFeaturesIdLength).ToArray());
    }

    /// <summary>How many Poffins the player has; null when it can't be read.</summary>
    public int? ReadPoffinCount()
    {
        var bytes = new byte[PoffinSlots * PoffinLength];
        if (Page(PoffinPage) is not { } page || !_memory.TryReadBytes(page, bytes))
        {
            return null;
        }

        return Enumerable.Range(0, PoffinSlots).Count(slot => bytes[slot * PoffinLength] != NoPoffin);
    }

    /// <summary>Whether the player is a girl; null when it can't be read.</summary>
    public bool? ReadPlayerIsGirl() =>
        Page(PlayerPage) is { } page && _memory.TryReadByte(page + GenderOffset, out var gender) ? gender == Girl : null;

    /// <summary>
    /// Whether a Pokémon of the team that isn't an egg has a move, as the game asks before using it outside battle; null
    /// when it can't be read. The game looks at no HP: a fainted Pokémon uses it too (Party_HasMonWithMove).
    /// </summary>
    public bool? ReadTeamKnows(int move) => ReadTeam()?.Any(pokemon => !pokemon.IsEgg && pokemon.Knows(move));

    /// <summary>Whether the player has a badge, by its number; null when it can't be read.</summary>
    public bool? ReadHasBadge(int badge) => ReadBit(PlayerPage, BadgesOffset, badge);

    /// <summary>Whether a flag is set, by its number; null when it can't be read.</summary>
    public bool? ReadFlag(int flag) => ReadBit(FlagsPage, FlagsOffset, flag);

    /// <summary>
    /// The team's Pokémon; null when it can't be read. One whose checksum doesn't add up is left out, as the game takes it
    /// for an egg.
    /// </summary>
    public IReadOnlyList<PokemonBlocks>? ReadTeam()
    {
        if (Page(TeamPage) is not { } page || !_memory.TryReadByte(page + TeamCountOffset, out var count) || count > TeamSize)
        {
            return null;
        }

        var team = new List<PokemonBlocks>();
        for (var slot = 0; slot < count; slot++)
        {
            if (!PartyPokemonBlocks.TryRead(_memory, page, slot, out var pokemon))
            {
                return null;
            }

            if (pokemon is not null)
            {
                team.Add(pokemon);
            }
        }

        return team;
    }

    private bool? ReadBit(uint page, uint offset, int bit) =>
        Page(page) is { } found && _memory.TryReadByte(found + offset + (uint)(bit / BitsPerByte), out var bits)
            ? (bits & (1 << (bit % BitsPerByte))) != 0
            : null;

    // Where the body keeps a page, checked by the id the table gives it.
    private uint? Page(uint page)
    {
        var info = new byte[PageInfoSize];
        if (!_memory.TryReadBytes(_address + PageTableOffset + (PageInfoSize * page), info) || LittleEndian.UInt32(info, 0) != page)
        {
            return null;
        }

        return _address + BodyOffset + LittleEndian.UInt32(info, PageLocationOffset);
    }
}
