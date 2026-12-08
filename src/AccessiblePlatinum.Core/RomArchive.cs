namespace AccessiblePlatinum.Core;

/// <summary>
/// Finds a member of a NARC archive among the cartridge's files. The file table
/// is the DS cartridge's own (GBATEK, "DS Cartridge Header"); the archive's
/// blocks follow one another, each starting with its mark and its size
/// (pret/pokeplatinum, commit 79f40c4: tools/narc and src/narc.c).
/// </summary>
internal static class RomArchive
{
    // The header: where the file table is, then its size, 4 bytes each. Each file, and each member of an archive:
    // its start and its end, 4 bytes each.
    private const uint FileTableOffset = 0x48;
    private const int FileTableHeaderLength = 8;
    private const int FileTableAddressOffset = 0;
    private const int FileTableSizeOffset = 4;
    private const uint FileEntryLength = 8;
    private const int StartOffset = 0;
    private const int EndOffset = 4;

    // NARC: its header's size (2 bytes) at 0x0C. Every block: its mark (4 bytes), then its size, header included.
    private const int ArchiveHeaderSizeOffset = 0x0C;
    private const int ArchiveHeaderLength = 0x10;
    private const int BlockHeaderLength = 8;
    private const int BlockSizeOffset = 4;

    // BTAF, the members' table: their count (2 bytes) after the block's header, then the start and end of
    // each member (4 bytes each), counted from GMIF's data.
    private const int MemberTableHeaderLength = 12;
    private const int MemberCountOffset = 8;
    private const uint MemberEntryLength = 8;

    private static readonly byte[] ArchiveMark = { (byte)'N', (byte)'A', (byte)'R', (byte)'C' };
    private static readonly byte[] MemberTableMark = { (byte)'B', (byte)'T', (byte)'A', (byte)'F' };
    private static readonly byte[] NameTableMark = { (byte)'B', (byte)'T', (byte)'N', (byte)'F' };
    private static readonly byte[] DataMark = { (byte)'G', (byte)'M', (byte)'I', (byte)'F' };

    /// <summary>
    /// The offset in the cartridge, and the length, of `member` of the archive that is
    /// file `file`. False when either number is out of range, a block's mark is wrong,
    /// the member lies outside its archive's data, or anything can't be read.
    /// </summary>
    public static bool TryFindMember(IRom rom, int file, int member, out uint offset, out uint length)
    {
        offset = 0;
        length = 0;
        var header = new byte[FileTableHeaderLength];
        if (file < 0 || member < 0 || !rom.TryReadBytes(FileTableOffset, header)
            || (uint)file >= LittleEndian.UInt32(header, FileTableSizeOffset) / FileEntryLength)
        {
            return false;
        }
        var entry = new byte[FileEntryLength];
        if (!TryAdd(LittleEndian.UInt32(header, FileTableAddressOffset), (ulong)file * FileEntryLength, out var entryAddress)
            || !rom.TryReadBytes(entryAddress, entry))
        {
            return false;
        }
        var archive = LittleEndian.UInt32(entry, StartOffset);
        var archiveHeader = new byte[ArchiveHeaderLength];
        if (!rom.TryReadBytes(archive, archiveHeader) || !HasMark(archiveHeader, ArchiveMark)
            || !TryAdd(archive, LittleEndian.UInt16(archiveHeader, ArchiveHeaderSizeOffset), out var memberTable))
        {
            return false;
        }
        var memberTableHeader = new byte[MemberTableHeaderLength];
        if (!rom.TryReadBytes(memberTable, memberTableHeader) || !HasMark(memberTableHeader, MemberTableMark)
            || member >= LittleEndian.UInt16(memberTableHeader, MemberCountOffset))
        {
            return false;
        }
        var memberEntry = new byte[MemberEntryLength];
        if (!TryAdd(memberTable, MemberTableHeaderLength + ((ulong)member * MemberEntryLength), out var memberEntryAddress)
            || !rom.TryReadBytes(memberEntryAddress, memberEntry)
            || !TryNextBlock(rom, memberTable, memberTableHeader, NameTableMark, out var nameTable, out var nameTableHeader)
            || !TryNextBlock(rom, nameTable, nameTableHeader, DataMark, out var data, out var dataHeader))
        {
            return false;
        }
        var start = LittleEndian.UInt32(memberEntry, StartOffset);
        var end = LittleEndian.UInt32(memberEntry, EndOffset);
        var dataLength = LittleEndian.UInt32(dataHeader, BlockSizeOffset);
        if (end < start || dataLength < BlockHeaderLength || end > dataLength - BlockHeaderLength
            || !TryAdd(data, (ulong)BlockHeaderLength + start, out offset))
        {
            return false;
        }
        length = end - start;
        return true;
    }

    /// <summary>`address` + `distance`, false when it goes past the end of what a cartridge offset can say.</summary>
    private static bool TryAdd(uint address, ulong distance, out uint sum)
    {
        var total = address + distance;
        sum = total <= uint.MaxValue ? (uint)total : 0;
        return total <= uint.MaxValue;
    }

    private static bool TryNextBlock(IRom rom, uint block, byte[] blockHeader, byte[] mark, out uint next, out byte[] nextHeader)
    {
        nextHeader = new byte[BlockHeaderLength];
        return TryAdd(block, LittleEndian.UInt32(blockHeader, BlockSizeOffset), out next)
            && rom.TryReadBytes(next, nextHeader) && HasMark(nextHeader, mark);
    }

    private static bool HasMark(byte[] header, byte[] mark) =>
        header[0] == mark[0] && header[1] == mark[1] && header[2] == mark[2] && header[3] == mark[3];
}
