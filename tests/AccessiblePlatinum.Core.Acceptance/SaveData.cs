using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's SaveData, the one structure the places and any other screen that reads the saved game
/// (the rival's name, the player's gender) point to, as `FieldSystem` is the field's.
/// Offsets and sizes are plain numbers on purpose, as for the start menu (plan core/st-19, section 1).
/// </summary>
public sealed class SaveData
{
    private const uint Length = 0x20100;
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

    private readonly FakeMemory _memory;

    public SaveData(FakeMemory memory)
    {
        _memory = memory;
        Address = memory.Allocate(Length);
        WritePageInfo(PlayerPageInfoOffset, 1, PlayerPageLocation);
        WritePageInfo(MiscPageInfoOffset, 10, MiscPageLocation);
        SetRivalName("Barry");
        SetPlayerGender(isGirl: false);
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
