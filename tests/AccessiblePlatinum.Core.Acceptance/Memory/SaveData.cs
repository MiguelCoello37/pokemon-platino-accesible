using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's SaveData, the one structure the places and any other screen that reads the saved game
/// (the rival's name, the player's gender) point to, as `FieldSystem` is the field's.
/// Offsets and sizes are plain numbers on purpose, as for the start menu (plan core/st-19, section 1).
/// </summary>
public sealed class SaveData
{
    private const uint Length = 0x20200;
    private const ushort FillerWord = FakeMemory.Filler * 0x0101;
    private const uint FillerDoubleWord = FakeMemory.Filler * 0x01010101u;

    // The body at 0x14, and the table of its pages; where the body keeps the pages of the
    // player (1) and of the rest (10), the rival's name in the latter, the player's gender in the former.
    private const uint BodyOffset = 0x14;
    private const uint PlayerPageInfoOffset = 0x20034;
    private const uint MiscPageInfoOffset = 0x200C4;
    private const uint PlayerPageLocation = 0x1000;
    private const uint MiscPageLocation = 0x8000;
    private const uint RivalNameOffset = 0x724;
    private const uint GenderOffset = 0x1C;

    // The misc page's persisted map features: the id of the map's features (4 bytes) and their buffer (32 bytes).
    private const uint MapFeaturesOffset = 0x700;
    private const uint MapFeaturesBufferOffset = 0x704;
    private const int RivalNameLength = 8;

    // The pages of the team (2) and of the variables and flags (4); the Fen Badge in the player's one, how many Pokémon
    // and each Pokémon in the team's, and the flag of travelling with someone in the flags, after 0x120 variables
    // (docs/implementation/starting-to-surf.md).
    private const uint TeamPageInfoOffset = 0x20044;
    private const uint FlagsPageInfoOffset = 0x20064;
    private const uint TeamPageLocation = 0x2000;
    private const uint FlagsPageLocation = 0x4000;
    private const uint BadgesOffset = 0x1E;
    // The badges the game asks for, by their bit, and one no rule asks for, which every saved game here has.
    internal const int CoalBadge = 0;
    internal const int ForestBadge = 1;
    internal const int FenBadge = 3;
    private const byte OtherBadges = 1 << 2;
    private const uint TeamCountOffset = 4;
    private const uint TeamOffset = 8;
    private const uint TeamMemberLength = 0xEC;
    private const uint PartnerFlagByte = 0x36C;
    private const byte PartnerFlagBit = 1 << 1;
    // The page of the Poffins (16): 100 slots of 8 bytes whose first byte is the kind, 30 in an empty one.
    private const uint PoffinPageInfoOffset = 0x20124;
    private const uint PoffinPageLocation = 0x6000;
    private const uint PoffinLength = 8;
    private const int PoffinSlots = 100;
    private const byte NoPoffin = 30;
    internal const int Cut = 15;
    internal const int RockSmash = 249;
    private const int Surf = 57;
    private const int Tackle = 33;

    private readonly FakeMemory _memory;
    private readonly HashSet<int> _fieldMoves = new();
    private byte _badges = OtherBadges;

    public SaveData(FakeMemory memory)
    {
        _memory = memory;
        Address = memory.Allocate(Length);
        WritePageInfo(PlayerPageInfoOffset, 1, PlayerPageLocation);
        WritePageInfo(MiscPageInfoOffset, 10, MiscPageLocation);
        SetRivalName("Barry");
        SetPlayerGender(isGirl: false);
        WritePageInfo(TeamPageInfoOffset, 2, TeamPageLocation);
        WritePageInfo(FlagsPageInfoOffset, 4, FlagsPageLocation);
        SetFenBadge(false);
        SetTravellingWithSomeone(false);
        SetTeam(Knowing(Tackle));
        WritePageInfo(PoffinPageInfoOffset, 16, PoffinPageLocation);
        SetPoffins(0);
    }

    /// <summary>The player has that many Poffins, in the first slots, of kinds from 0 on.</summary>
    public void SetPoffins(int count)
    {
        for (var slot = 0; slot < PoffinSlots; slot++)
        {
            _memory.Write(Address + BodyOffset + PoffinPageLocation + ((uint)slot * PoffinLength), slot < count ? (byte)(slot % NoPoffin) : NoPoffin);
        }
    }

    public void ForgetThePoffins() => _memory.Forget(Address + BodyOffset + PoffinPageLocation);

    /// <summary>The badge the game asks for to surf.</summary>
    public void SetFenBadge(bool has) => SetBadge(FenBadge, has);

    public void SetBadge(int badge, bool has)
    {
        _badges = (byte)(has ? _badges | (1 << badge) : _badges & ~(1 << badge));
        _memory.Write(Address + BodyOffset + PlayerPageLocation + BadgesOffset, _badges);
    }

    public void SetTravellingWithSomeone(bool travelling) =>
        _memory.Write(Address + BodyOffset + FlagsPageLocation + PartnerFlagByte, travelling ? PartnerFlagBit : (byte)0);

    /// <summary>A Pokémon of the team, as its bytes are kept, that knows these moves; an egg or not.</summary>
    public static byte[] Knowing(params int[] moves) => Member(egg: false, moves);

    public static byte[] Egg(params int[] moves) => Member(egg: true, moves);

    public void SetTeam(params byte[][] team)
    {
        var page = Address + BodyOffset + TeamPageLocation;
        _memory.WriteUInt32(page + TeamCountOffset, (uint)team.Length);
        for (var slot = 0; slot < team.Length; slot++)
        {
            for (var i = 0; i < team[slot].Length; i++)
            {
                _memory.Write(page + TeamOffset + ((uint)slot * TeamMemberLength) + (uint)i, team[slot][i]);
            }
        }
    }

    /// <summary>The player can surf: the badge, a Pokémon that knows Surf and nobody travelling with them.</summary>
    public void LetThePlayerSurf()
    {
        SetFenBadge(true);
        SetTravellingWithSomeone(false);
        TeachSurf();
    }

    public void TeachSurf() => Teach(Surf);

    public void ForgetSurf() => Forget(Surf);

    /// <summary>A Pokémon of the team learns a move used outside battle.</summary>
    public void Teach(int move)
    {
        _fieldMoves.Add(move);
        SetTheTeamWithItsFieldMoves();
    }

    public void Forget(int move)
    {
        _fieldMoves.Remove(move);
        SetTheTeamWithItsFieldMoves();
    }

    private void SetTheTeamWithItsFieldMoves()
    {
        if (_fieldMoves.Count == 0)
        {
            SetTeam(Knowing(Tackle));
        }
        else
        {
            SetTeam(Knowing(Tackle), Knowing(_fieldMoves.Prepend(Tackle).ToArray()));
        }
    }

    /// <summary>A Pokémon with no HP left: its 100 bytes after the blocks, where the game keeps them, at 0.</summary>
    public static byte[] Fainted(params int[] moves)
    {
        var member = new byte[TeamMemberLength];
        Knowing(moves).CopyTo(member, 0);
        return member;
    }

    public void ForgetTheBadges() => _memory.Forget(Address + BodyOffset + PlayerPageLocation + BadgesOffset);

    public void ForgetThePartnerFlag() => _memory.Forget(Address + BodyOffset + FlagsPageLocation + PartnerFlagByte);

    public void ForgetTheTeam() => _memory.Forget(Address + BodyOffset + TeamPageLocation + TeamCountOffset);

    private static byte[] Member(bool egg, int[] moves)
    {
        // Block B: the four moves, and the egg in bit 30 of the word of the IVs.
        var blocks = new byte[4 * EncryptedPokemon.BlockLength];
        for (var i = 0; i < moves.Length; i++)
        {
            BitConverter.GetBytes((ushort)moves[i]).CopyTo(blocks, EncryptedPokemon.BlockLength + (2 * i));
        }

        BitConverter.GetBytes(egg ? 1u << 30 : 0).CopyTo(blocks, EncryptedPokemon.BlockLength + 0x10);
        return EncryptedPokemon.Write(0x1234, blocks);
    }

    public uint Address { get; }

    // Up to 8 characters, ended by 0xFFFF; the rest of the room isn't zero.
    public void SetRivalName(string name)
    {
        var address = Address + BodyOffset + MiscPageLocation + RivalNameOffset;
        var characters = TextBoxGame.Page(name).ToList();
        for (var i = 0; i <= RivalNameLength; i++)
        {
            var code = i < characters.Count ? characters[i] : i == characters.Count ? (ushort)0xFFFF : FillerWord;
            _memory.WriteUInt16(address + (2 * (uint)i), code);
        }
    }

    /// <summary>The persisted map features: their id, and the bytes the feature keeps in the buffer after it.</summary>
    public void SetMapFeatures(int id, byte[] buffer)
    {
        var address = Address + BodyOffset + MiscPageLocation;
        _memory.WriteUInt32(address + MapFeaturesOffset, (uint)id);
        for (var i = 0; i < buffer.Length; i++)
        {
            _memory.Write(address + MapFeaturesBufferOffset + (uint)i, buffer[i]);
        }
    }

    public void ForgetTheMapFeatures() => _memory.Forget(Address + BodyOffset + MiscPageLocation + MapFeaturesOffset);

    public bool PlayerIsGirl { get; private set; }

    public void SetPlayerGender(bool isGirl)
    {
        PlayerIsGirl = isGirl;
        _memory.Write(Address + BodyOffset + PlayerPageLocation + GenderOffset, (byte)(isGirl ? 1 : 0));
    }

    // The page table: each page its id, size and where the body keeps it (4 bytes each), then a checksum and its block.
    private void WritePageInfo(uint offset, uint page, uint location)
    {
        _memory.WriteUInt32(Address + offset, page);
        _memory.WriteUInt32(Address + offset + 4, 0x1000);
        _memory.WriteUInt32(Address + offset + 8, location);
        _memory.WriteUInt32(Address + offset + 12, FillerDoubleWord);
    }
}
